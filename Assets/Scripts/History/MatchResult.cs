using System;

[System.Serializable]
public class MatchResult
{
    public string timestamp;
    public string mode;
    public string winner;
    public int blackScore;
    public int whiteScore;
    public int aiDifficulty = -1;

    public MatchResult(string mode, string winner, int black, int white, int aiDiff = -1)
    {
        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        this.mode = mode;
        this.winner = winner;
        blackScore = black;
        whiteScore = white;
        aiDifficulty = aiDiff;
    }
}
