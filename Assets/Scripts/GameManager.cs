using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public TMP_Text scoreText;
    public int score = 0;
    public float maxTimeScale = 2f;
    public float timeScaleIncreaseRate = 0.05f;


    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        scoreText.text = "0";
    }

    void Update()
    {
        if (Time.timeScale < maxTimeScale)
        {
            Time.timeScale += timeScaleIncreaseRate * Time.deltaTime;
            if (Time.timeScale > maxTimeScale) Time.timeScale = maxTimeScale;
        }
    }

    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
}
