using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x, y;

    public void Init(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public void OnTileClicked()
    {
        GameManager.Instance.OnTileClicked(x, y);
    }
}
