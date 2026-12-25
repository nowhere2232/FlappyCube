using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    public TMP_Text finalScoreText;
    public TMP_Text recordText;

    void OnEnable()
    {
        int score = GameManager.instance.score;
        finalScoreText.text = "Счёт: " + score;

        int record = PlayerPrefs.GetInt("Record", 0);
        if (score > record)
        {
            record = score;
            PlayerPrefs.SetInt("Record", record);
            PlayerPrefs.Save();
        }
        recordText.text = "Рекорд: " + record;
    }

    public void Restart() => SceneManager.LoadScene("GameScene");

    public void GoToMenu() => SceneManager.LoadScene("MainScene");
}
