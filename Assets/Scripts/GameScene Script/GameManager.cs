using UnityEngine;

public enum TileState { Empty, Black, White }
public enum Player { Black, White }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameUI ui;
    public BoardInitializer boardInit;
    public GameLogic logic = new();

    private Player currentPlayer;
    private bool gameEnded = false;

    private void Awake() => Instance = this;

    private void Start()
    {
        boardInit.CreateBoard();
        logic.InitBoard();

        currentPlayer = (Random.value < 0.5f) ? Player.Black : Player.White;

        UpdateUI();

        if (PlayerPrefs.GetInt("mode", 0) == (int)GameMode.VS_AI && currentPlayer == Player.White)
        {
            SimpleAI.Instance.PlayAs(currentPlayer);
        }
    }

    public void OnTileClicked(int x, int y)
    {
        if (PlayerPrefs.GetInt("mode", 0) == (int)GameMode.VS_AI && currentPlayer != Player.Black)
            return;

        PlayMove(x, y);
    }

    public void PlayMove(int x, int y)
    {
        if (!logic.IsValidMove(x, y, currentPlayer)) return;

        var record = logic.ApplyMove(x, y, currentPlayer);
        AudioController.Instance?.PlayPlace(currentPlayer);

        EndTurn();
    }

    private void EndTurn()
    {
        SwitchPlayer();
        UpdateUI();

        if (PlayerPrefs.GetInt("mode", 0) == (int)GameMode.VS_AI && currentPlayer == Player.White)
        {
            SimpleAI.Instance.PlayAs(currentPlayer);
        }
    }

    private void SwitchPlayer()
    {
        Player next = GetOpponent(currentPlayer);

        if (HasAnyMove(next))
        {
            currentPlayer = next;
        }
        else if (HasAnyMove(currentPlayer))
        {
            ui.ShowNotice($"Người chơi {(next == Player.Black ? "Đen" : "Trắng")} không có nước đi! Bỏ lượt.");
        }
        else
        {
            EndGame();
        }
    }

    private void UpdateUI()
    {
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                var tile = boardInit.tiles[x, y];
                tile.GetComponent<TileDisplay>().SetDisk(logic.board[x, y]);

                bool canMove = logic.IsValidMove(x, y, currentPlayer);
                tile.GetComponent<TileHighlighter>().SetHighlight(canMove);
            }

        ui.UpdateTurn(currentPlayer);
        int black = Count(TileState.Black);
        int white = Count(TileState.White);
        ui.UpdateScore(black, white);
    }

    public void RestartGame()
    {
        logic.InitBoard();
        currentPlayer = (Random.value < 0.5f) ? Player.Black : Player.White;
        gameEnded = false;
        ui.HideGameOver();
        UpdateUI();

        if (PlayerPrefs.GetInt("mode", 0) == (int)GameMode.VS_AI && currentPlayer == Player.White)
        {
            SimpleAI.Instance.PlayAs(currentPlayer);
        }
    }

    private void EndGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        int black = Count(TileState.Black);
        int white = Count(TileState.White);

        string playerName = PlayerPrefs.GetString("player_name", "Người chơi");
        GameMode mode = (GameMode)PlayerPrefs.GetInt("mode", 0);
        int difficulty = (mode == GameMode.VS_AI) ? PlayerPrefs.GetInt("ai_difficulty", -1) : -1;

        string result;
        if (black > white)
            result = GetWinnerName(Player.Black, playerName, mode) + " thắng!";
        else if (white > black)
            result = GetWinnerName(Player.White, playerName, mode) + " thắng!";
        else
            result = "Hòa!";

        ui.ShowGameOver(result);
        HistoryManager.Instance?.AddMatch(mode.ToString(), result, black, white, difficulty);
    }

    private string GetWinnerName(Player winner, string playerName, GameMode mode)
    {
        if (mode == GameMode.VS_AI)
            return winner == Player.Black ? playerName : "AI";
        return playerName;
    }

    private int Count(TileState state)
    {
        int count = 0;
        foreach (var s in logic.board)
            if (s == state) count++;
        return count;
    }

    public bool HasAnyMove(Player p)
    {
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                if (logic.IsValidMove(x, y, p)) return true;
        return false;
    }

    public TileState GetState(Player p) => p == Player.Black ? TileState.Black : TileState.White;
    public Player GetOpponent(Player p) => p == Player.Black ? Player.White : Player.Black;

    public Player GetOpponentFromState(TileState state)
    {
        Player current = (state == TileState.Black) ? Player.Black : Player.White;
        return GetOpponent(current);
    }
}
