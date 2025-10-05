using System.Collections.Generic;
using UnityEngine;

public class GameLogic
{
    public TileState[,] board = new TileState[8, 8];

    // Lưu lại thông tin của 1 nước đi để có thể Undo
    public class MoveRecord
    {
        public int x, y;                // Vị trí đặt quân
        public Player player;           // Người chơi đã đi
        public List<Vector2Int> flippedTiles = new(); // Các quân bị lật
    }

    private static readonly Vector2Int[] directions =
    {
        new(1,0), new(-1,0), new(0,1), new(0,-1),
        new(1,1), new(-1,-1), new(1,-1), new(-1,1)
    };

    // Khởi tạo bàn cờ
    public void InitBoard()
    {
        for (int x = 0; x < 8; x++)
            for (int y = 0; y < 8; y++)
                board[x, y] = TileState.Empty;

        board[3, 3] = TileState.White;
        board[4, 4] = TileState.White;
        board[3, 4] = TileState.Black;
        board[4, 3] = TileState.Black;
    }

    // Kiểm tra nước đi hợp lệ
    public bool IsValidMove(int x, int y, Player player)
    {
        if (!IsInBounds(x, y) || board[x, y] != TileState.Empty) return false;

        TileState myState = GetState(player);
        TileState oppState = GetState(GetOpponent(player));

        foreach (var dir in directions)
        {
            int nx = x + dir.x, ny = y + dir.y;
            bool hasOpponent = false;

            while (IsInBounds(nx, ny) && board[nx, ny] == oppState)
            {
                hasOpponent = true;
                nx += dir.x;
                ny += dir.y;
            }

            if (hasOpponent && IsInBounds(nx, ny) && board[nx, ny] == myState)
                return true;
        }

        return false;
    }

    // Lấy danh sách quân sẽ bị lật
    public List<Vector2Int> GetFlippableTiles(int x, int y, Player player)
    {
        List<Vector2Int> result = new();
        TileState myState = GetState(player);
        TileState oppState = GetState(GetOpponent(player));

        foreach (var dir in directions)
        {
            List<Vector2Int> temp = new();
            int nx = x + dir.x, ny = y + dir.y;

            while (IsInBounds(nx, ny) && board[nx, ny] == oppState)
            {
                temp.Add(new Vector2Int(nx, ny));
                nx += dir.x;
                ny += dir.y;
            }

            if (temp.Count > 0 && IsInBounds(nx, ny) && board[nx, ny] == myState)
                result.AddRange(temp);
        }

        return result;
    }

    // Áp dụng 1 nước đi và trả về MoveRecord để Undo
    public MoveRecord ApplyMove(int x, int y, Player player)
    {
        MoveRecord record = new() { x = x, y = y, player = player };

        board[x, y] = GetState(player);

        var flipped = GetFlippableTiles(x, y, player);
        foreach (var pos in flipped)
        {
            board[pos.x, pos.y] = GetState(player);
            record.flippedTiles.Add(pos);
        }

        return record;
    }

    // Hoàn tác 1 nước đi
    public void UndoMove(MoveRecord record)
    {
        // Xóa quân vừa đặt
        board[record.x, record.y] = TileState.Empty;

        // Lật lại quân cờ bị đổi
        TileState opponentState = GetState(GetOpponent(record.player));
        foreach (var pos in record.flippedTiles)
        {
            board[pos.x, pos.y] = opponentState;
        }
    }

    // ======= Helpers =======
    private bool IsInBounds(int x, int y) => x >= 0 && y >= 0 && x < 8 && y < 8;

    public TileState GetState(Player p) => (p == Player.Black) ? TileState.Black : TileState.White;

    public Player GetOpponent(Player p) => (p == Player.Black) ? Player.White : Player.Black;
}
