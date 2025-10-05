using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameUI : MonoBehaviour
{
    [Header("Turn & Score")]
    public TMP_Text turnText;
    public TMP_Text scoreText;

    [Header("Notice")]
    public TMP_Text noticeText;
    public float noticeDuration = 2f;

    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverText;
    public Button buttonRestart;
    public Button buttonChooseDifficulty;
    public Button buttonMainMenu;

    private void Start()
    {
        gameOverPanel.SetActive(false);
        noticeText.gameObject.SetActive(false);

        buttonRestart.onClick.AddListener(() =>
        {
            gameOverPanel.SetActive(false);
            GameManager.Instance.RestartGame();
        });

        buttonChooseDifficulty.onClick.AddListener(() =>
        {
            PlayerPrefs.SetInt("auto_show_difficulty", 1);
            SceneManager.LoadScene("MainMenu");
        });

        buttonMainMenu.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("MainMenu");
        });
    }

    public void UpdateTurn(Player player)
    {
        turnText.text = $"Lượt: {(player == Player.Black ? "Đen" : "Trắng")}";
    }

    public void UpdateScore(int black, int white)
    {
        scoreText.text = $"Đen: {black} | Trắng: {white}";
    }

    public void ShowGameOver(string message)
    {
        gameOverText.text = $"KẾT THÚC TRÒ CHƠI\n{message}";
        gameOverPanel.SetActive(true);
    }

    public void HideGameOver()
    {
        gameOverPanel.SetActive(false);
    }

    public void ShowNotice(string message)
    {
        StopAllCoroutines();
        StartCoroutine(NoticeRoutine(message));
    }

    private IEnumerator NoticeRoutine(string msg)
    {
        noticeText.text = msg;
        noticeText.gameObject.SetActive(true);
        yield return new WaitForSeconds(noticeDuration);
        noticeText.gameObject.SetActive(false);
    }
}
