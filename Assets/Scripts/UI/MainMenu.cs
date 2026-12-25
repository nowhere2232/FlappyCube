using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TMP_Text recordText;

    void Start()
    {
        int record = PlayerPrefs.GetInt("Record", 0);
        recordText.text = "Рекорд: " + record;
    }

    public void StartGame() => SceneManager.LoadScene("GameScene");
}
