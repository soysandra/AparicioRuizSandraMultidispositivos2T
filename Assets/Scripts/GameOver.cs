using UnityEngine;

public class GameOver : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameTimer timer; // referencia al contador

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            timer.StopTimer(); // Detiene el contador

            gameOverPanel.SetActive(true);
            Time.timeScale = 0f; // Pausa el juego
        }
    }
}
