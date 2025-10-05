using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerProfileUI : MonoBehaviour
{
    [Header("Tên người chơi")]
    public TMP_InputField inputName;

    [Header("Avatar")]
    public Button btnAvatar;
    public Image currentAvatarImage;
    public GameObject panelAvatarSelector;
    public Sprite[] avatarSprites;
    public Button[] avatarButtons;
    public Button btnCancelAvatar;

    [Header("Xác nhận hồ sơ")]
    public Button btnConfirmProfile;

    private int selectedAvatarIndex = 0;
    private int previewAvatarIndex = 0;

    private void Start()
    {
        panelAvatarSelector.SetActive(false);

        // Load từ ProfileManager
        LoadProfileFromManager();

        btnAvatar.onClick.AddListener(() =>
        {
            previewAvatarIndex = selectedAvatarIndex;
            currentAvatarImage.sprite = avatarSprites[previewAvatarIndex];
            panelAvatarSelector.SetActive(true);
        });

        // Lắng nghe chọn avatar
        for (int i = 0; i < avatarButtons.Length; i++)
        {
            int index = i;
            avatarButtons[i].onClick.AddListener(() =>
            {
                previewAvatarIndex = index;
                currentAvatarImage.sprite = avatarSprites[previewAvatarIndex];
            });
        }

        // Hủy chọn avatar (reset lại avatar cũ)
        btnCancelAvatar.onClick.AddListener(() =>
        {
            previewAvatarIndex = selectedAvatarIndex;
            currentAvatarImage.sprite = avatarSprites[selectedAvatarIndex];
            panelAvatarSelector.SetActive(false);
        });

        // Xác nhận lưu hồ sơ
        btnConfirmProfile.onClick.AddListener(() =>
        {
            string playerName = inputName.text.Trim();
            if (string.IsNullOrEmpty(playerName)) playerName = "Người chơi";

            selectedAvatarIndex = previewAvatarIndex;

            // Lưu vào ProfileManager
            ProfileManager.Instance.SaveProfile(playerName, selectedAvatarIndex);

            panelAvatarSelector.SetActive(false);

            // Quay về MainMenu bằng UIManager
            UIManager.Instance.ChangeState(UIState.MainMenu);

            Debug.Log($"✅ Đã lưu hồ sơ: {playerName}, avatar {selectedAvatarIndex}");
        });
    }

    private void LoadProfileFromManager()
    {
        if (ProfileManager.Instance == null) return;

        string savedName = ProfileManager.Instance.PlayerName;
        int savedAvatar = ProfileManager.Instance.AvatarIndex;

        inputName.text = savedName;
        selectedAvatarIndex = savedAvatar;
        previewAvatarIndex = savedAvatar;
        if (savedAvatar >= 0 && savedAvatar < avatarSprites.Length)
            currentAvatarImage.sprite = avatarSprites[savedAvatar];
    }

    // Cho phép UIManager gọi khi mở panel ProfileSetup
    public void RefreshUI()
    {
        LoadProfileFromManager();
    }
}
