using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;

public enum UIState
{
    MainMenu,
    ModeSelect,
    Difficulty,
    Rules,
    Settings,
    History,
    ProfileSetup
}

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }   // Singleton

    [Header("Khai báo tất cả panel ở đây (map theo enum UIState)")]
    public List<UIPanelEntry> panels; // List panel kéo thả trong Inspector

    private Dictionary<UIState, GameObject> panelDict;
    private UIState currentState;

    // Event khi UI state thay đổi
    public static event Action<UIState> OnUIStateChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Build dictionary từ list
        panelDict = new Dictionary<UIState, GameObject>();
        foreach (var entry in panels)
        {
            if (!panelDict.ContainsKey(entry.state))
                panelDict.Add(entry.state, entry.panel);
        }
    }

    private void Start()
    {
        // Khởi động với MainMenu (hoặc Difficulty nếu có flag)
        bool openDifficulty = PlayerPrefs.GetInt("auto_show_difficulty", 0) == 1;
        if (openDifficulty) PlayerPrefs.DeleteKey("auto_show_difficulty");

        ChangeState(openDifficulty ? UIState.Difficulty : UIState.MainMenu);
    }

    public void ChangeState(UIState newState)
    {
        // Tắt hết panel
        foreach (var kvp in panelDict)
            kvp.Value.SetActive(false);

        // Bật panel theo state
        if (panelDict.ContainsKey(newState))
            panelDict[newState].SetActive(true);

        currentState = newState;

        // Gửi event ra ngoài
        OnUIStateChanged?.Invoke(newState);

        Debug.Log($"[UIManager] Changed to {newState}");
    }

    public UIState GetCurrentState() => currentState;

    // ====== Hàm public để gắn vào button trong Inspector ======
    public void GoToMainMenu() => ChangeState(UIState.MainMenu);
    public void GoToModeSelect() => ChangeState(UIState.ModeSelect);
    public void GoToDifficulty() => ChangeState(UIState.Difficulty);
    public void GoToRules() => ChangeState(UIState.Rules);
    public void GoToSettings() => ChangeState(UIState.Settings);
    public void GoToHistory() => ChangeState(UIState.History);
    public void GoToProfileSetup() => ChangeState(UIState.ProfileSetup);

    // Bắt đầu game với AI
    public void StartGameWithAI(int difficulty)
    {
        PlayerPrefs.SetInt("mode", (int)GameMode.VS_AI);
        PlayerPrefs.SetInt("ai_difficulty", difficulty);
        SceneManager.LoadScene("GameScene");
    }
}

[Serializable]
public class UIPanelEntry
{
    public UIState state;
    public GameObject panel;
}
