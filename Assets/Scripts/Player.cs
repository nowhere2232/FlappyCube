using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float jumpForce = 5f;
    public GameObject gameOverPanel;
    private Rigidbody2D _rigidbody;
    private bool _isDead = false;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        gameOverPanel.SetActive(false);
        _rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        bool jumpPressed = false;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            jumpPressed = true;
        }

        if (_isDead)
        {
            if (jumpPressed)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        if (jumpPressed)
        {
            _rigidbody.linearVelocity = Vector2.up * jumpForce;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isDead) return;
        _isDead = true;
        _rigidbody.linearVelocity = Vector2.zero;
        gameOverPanel.SetActive(true);
    }
}
