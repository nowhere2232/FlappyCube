using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private bool scoreGiven = false;

    void Collider(Collider2D other)
    {
        if (scoreGiven) return;
        if (other.CompareTag("Player"))
        {
            scoreGiven = true;
            GameManager.instance.AddScore();
        }
    }
}
