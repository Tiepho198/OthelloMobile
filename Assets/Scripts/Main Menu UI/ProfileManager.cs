using System;
using UnityEngine;

public class ProfileManager : MonoBehaviour
{
    public static ProfileManager Instance { get; private set; }

    public string PlayerName { get; private set; }
    public int AvatarIndex { get; private set; }

    public static event Action<string, int> OnProfileUpdated;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LoadProfile();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveProfile(string name, int avatarIndex)
    {
        if (string.IsNullOrEmpty(name))
            name = "Người chơi";

        PlayerName = name;
        AvatarIndex = avatarIndex;

        PlayerPrefs.SetString("player_name", PlayerName);
        PlayerPrefs.SetInt("player_avatar", AvatarIndex);
        PlayerPrefs.Save();

        Debug.Log($"✅ Đã lưu hồ sơ: {PlayerName}, avatar {AvatarIndex}");

        OnProfileUpdated?.Invoke(PlayerName, AvatarIndex);
    }

    private void LoadProfile()
    {
        PlayerName = PlayerPrefs.GetString("player_name", "Người chơi");
        AvatarIndex = PlayerPrefs.GetInt("player_avatar", 0);
    }
}
