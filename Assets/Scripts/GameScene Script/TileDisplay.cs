using UnityEngine;
using UnityEngine.UI;

public class TileDisplay : MonoBehaviour
{
    [SerializeField] private Image diskImage;
    [SerializeField] private Sprite blackSprite;
    [SerializeField] private Sprite whiteSprite;

    public void SetDisk(TileState state)
    {
        Sprite sprite = state switch
        {
            TileState.Black => blackSprite,
            TileState.White => whiteSprite,
            _ => null
        };

        diskImage.sprite = sprite;
        diskImage.enabled = sprite != null;
    }
}
