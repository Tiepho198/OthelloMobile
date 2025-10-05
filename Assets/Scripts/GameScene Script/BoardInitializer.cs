using UnityEngine;
using UnityEngine.UI;

public class BoardInitializer : MonoBehaviour
{
    public GameObject tilePrefab;
    public Transform boardParent;
    public Tile[,] tiles = new Tile[8, 8];

    public void CreateBoard()
    {
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                GameObject go = Instantiate(tilePrefab, boardParent);
                Tile tile = go.GetComponent<Tile>();
                tile.Init(x, y);
                go.GetComponent<Button>().onClick.AddListener(tile.OnTileClicked);
                tiles[x, y] = tile;
            }
        }
    }
}
