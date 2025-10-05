using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

public class SimpleAI : MonoBehaviour
{
    public static SimpleAI Instance;

    private AIDifficulty difficulty;
    private Dictionary<string, int> cache = new();

    private static readonly int[,] weightMap = new int[8, 8]
    {
        {100, -20, 10,  5,  5, 10, -20, 100},
        {-20, -50, -2, -2, -2, -2, -50, -20},
        { 10,  -2,  0,  0,  0,  0,  -2,  10},
        {  5,  -2,  0,  0,  0,  0,  -2,   5},
        {  5,  -2,  0,  0,  0,  0,  -2,   5},
        { 10,  -2,  0,  0,  0,  0,  -2,  10},
        {-20, -50, -2, -2, -2, -2, -50, -20},
        {100, -20, 10,  5,  5, 10, -20, 100}
    };

    private void Awake()
    {
        Instance = this;
        difficulty = (AIDifficulty)PlayerPrefs.GetInt("ai_difficulty", 0);
    }

    public void PlayAs(Player aiPlayer)
    {
        StartCoroutine(PlayRoutine(aiPlayer));
    }

    private IEnumerator PlayRoutine(Player aiPlayer)
    {
        yield return new WaitForSeconds(0.5f);
        cache.Clear();

        List<Vector2Int> moves = new();
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                if (GameManager.Instance.logic.IsValidMove(x, y, aiPlayer))
                    moves.Add(new Vector2Int(x, y));

        if (moves.Count == 0) yield break;

        Vector2Int chosen = difficulty switch
        {
            AIDifficulty.Easy => moves[Random.Range(0, moves.Count)],
            AIDifficulty.Medium => GetGreedyMove(moves, aiPlayer),
            AIDifficulty.Hard => GetStrategicMove(moves),
            AIDifficulty.Minimax => GetMinimaxDeepMove(aiPlayer, 1),
            AIDifficulty.Minimax_Deep => GetMinimaxDeepMove(aiPlayer, 5),
            _ => moves[0]
        };

        GameManager.Instance.PlayMove(chosen.x, chosen.y);
    }

    private Vector2Int GetGreedyMove(List<Vector2Int> moves, Player aiPlayer)
    {
        int maxFlips = -1;
        Vector2Int best = moves[0];
        foreach (var move in moves)
        {
            int flips = GameManager.Instance.logic.GetFlippableTiles(move.x, move.y, aiPlayer).Count;
            if (flips > maxFlips)
            {
                maxFlips = flips;
                best = move;
            }
        }
        return best;
    }

    private Vector2Int GetStrategicMove(List<Vector2Int> moves)
    {
        int bestScore = int.MinValue;
        Vector2Int best = moves[0];
        foreach (var move in moves)
        {
            int score = weightMap[move.y, move.x];
            if (score > bestScore)
            {
                bestScore = score;
                best = move;
            }
        }
        return best;
    }

    private Vector2Int GetMinimaxDeepMove(Player aiPlayer, int depth)
    {
        List<Vector2Int> moves = new();
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                if (GameManager.Instance.logic.IsValidMove(x, y, aiPlayer))
                    moves.Add(new Vector2Int(x, y));

        float startTime = Time.realtimeSinceStartup;
        int bestScore = int.MinValue;
        Vector2Int bestMove = moves[0];
        cache.Clear();

        foreach (var move in moves)
        {
            var record = GameManager.Instance.logic.ApplyMove(move.x, move.y, aiPlayer);

            int score = Minimax(depth - 1, false, aiPlayer, int.MinValue, int.MaxValue);

            GameManager.Instance.logic.UndoMove(record);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }

    private int Minimax(int depth, bool maximizing, Player ai, int alpha, int beta)
    {
        string hash = BoardHash(GameManager.Instance.logic.board);
        if (cache.ContainsKey(hash)) return cache[hash];

        if (depth == 0)
        {
            int eval = EvaluateBoard(GameManager.Instance.logic.board, ai);
            cache[hash] = eval;
            return eval;
        }

        Player current = maximizing ? ai : GameManager.Instance.GetOpponent(ai);
        List<Vector2Int> moves = new();
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                if (GameManager.Instance.logic.IsValidMove(x, y, current))
                    moves.Add(new Vector2Int(x, y));

        if (moves.Count == 0)
        {
            int eval = EvaluateBoard(GameManager.Instance.logic.board, ai);
            cache[hash] = eval;
            return eval;
        }

        int best = maximizing ? int.MinValue : int.MaxValue;

        foreach (var move in moves)
        {
            var record = GameManager.Instance.logic.ApplyMove(move.x, move.y, current);

            int score = Minimax(depth - 1, !maximizing, ai, alpha, beta);

            GameManager.Instance.logic.UndoMove(record);

            if (maximizing)
            {
                best = Mathf.Max(best, score);
                alpha = Mathf.Max(alpha, best);
            }
            else
            {
                best = Mathf.Min(best, score);
                beta = Mathf.Min(beta, best);
            }

            if (beta <= alpha) break;
        }

        cache[hash] = best;
        return best;
    }

    private int EvaluateBoard(TileState[,] board, Player ai)
    {
        int score = 0;
        TileState aiState = GameManager.Instance.GetState(ai);
        TileState opponent = GameManager.Instance.GetState(GameManager.Instance.GetOpponent(ai));

        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                if (board[x, y] == aiState) score += weightMap[y, x];
                else if (board[x, y] == opponent) score -= weightMap[y, x];
            }

        return score;
    }

    private string BoardHash(TileState[,] board)
    {
        StringBuilder sb = new();
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                sb.Append((int)board[x, y]);
        return sb.ToString();
    }
}
