using UnityEngine;

public class Bubble : MonoBehaviour
{
    public GameObject particleEffect;
    public int points = 1;

    void Update()
    {
        DetectTouch();
    }

    void DetectTouch()
    {
        // --- TOQUE EN MÓVIL ---
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(touch.position);
                Vector2 touchPos = new Vector2(worldPos.x, worldPos.y);

                RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero);

                if (hit.collider != null && hit.collider.gameObject == this.gameObject)
                {
                    PopBubble();
                    return;
                }
            }
        }

        // --- CLICK DE RATÓN (Editor / PC) ---
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 mousePos = new Vector2(worldPos.x, worldPos.y);

            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == this.gameObject)
            {
                PopBubble();
                return;
            }
        }
    }

    void PopBubble()
    {
        if (particleEffect != null)
            Instantiate(particleEffect, transform.position, Quaternion.identity);

        ScoreManager.instance.AddPoints(points);

        Destroy(gameObject);
    }
}
