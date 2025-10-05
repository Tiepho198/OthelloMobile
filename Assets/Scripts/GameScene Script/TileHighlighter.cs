using UnityEngine;
using UnityEngine.UI;

public class TileHighlighter : MonoBehaviour
{
    [SerializeField] private Image highlightImage;

    public void SetHighlight(bool active)
    {
        if (highlightImage != null)
            highlightImage.enabled = active;
    }
}
