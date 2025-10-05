using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HistoryUI : MonoBehaviour
{
    public GameObject itemPrefab;
    public Transform contentParent;
    public Button clearButton;

    private void OnEnable()
    {
        // Lắng nghe khi UI chuyển state
        UIManager.OnUIStateChanged += HandleUIStateChanged;

        // Lắng nghe khi dữ liệu thay đổi
        HistoryManager.OnHistoryUpdated += HandleHistoryUpdated;
    }

    private void OnDisable()
    {
        UIManager.OnUIStateChanged -= HandleUIStateChanged;
        HistoryManager.OnHistoryUpdated -= HandleHistoryUpdated;
    }

    private void Start()
    {
        if (clearButton != null)
        {
            clearButton.onClick.AddListener(() =>
            {
                HistoryManager.Instance.ClearHistory();
            });
        }
    }

    private void HandleUIStateChanged(UIState state)
    {
        if (state == UIState.History)
        {
            ShowHistory();
        }
    }

    private void HandleHistoryUpdated(System.Collections.Generic.List<MatchResult> matches)
    {
        // Nếu đang ở panel History thì update luôn
        if (gameObject.activeInHierarchy)
        {
            ShowHistory();
        }
    }

    public void ShowHistory()
    {
        ClearOldItems();

        string playerName = PlayerPrefs.GetString("player_name", "Người chơi");

        foreach (var match in HistoryManager.Instance.history)
        {
            GameObject item = Instantiate(itemPrefab, contentParent);
            TMP_Text[] texts = item.GetComponentsInChildren<TMP_Text>();
            if (texts.Length >= 3)
            {
                texts[0].text = match.timestamp;
                texts[1].text = $"Kết quả: {match.winner}";

                string blackName = "Người 1";
                string whiteName = "Người 2";

                if (match.mode == "VS_AI")
                {
                    blackName = playerName;
                    whiteName = "AI";
                }
                else if (match.mode == "VS_HUMAN")
                {
                    blackName = playerName;
                    whiteName = "Người 2";
                }
                else if (match.mode == "VS_ONLINE")
                {
                    blackName = "Bạn";
                    whiteName = "Đối thủ";
                }
                texts[2].text = $"{blackName} (Đen): {match.blackScore} - {whiteName} (Trắng): {match.whiteScore}";
            }
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(contentParent.GetComponent<RectTransform>());
    }

    private void ClearOldItems()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
    }
}
