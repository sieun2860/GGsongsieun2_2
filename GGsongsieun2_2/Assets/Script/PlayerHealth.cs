
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int life = 3;
    public float safeTime = 1f;
    public TMP_Text lifeText;
    public GameObject gameOverPanel;

    private float safeTimer = 0f;
    private bool isDead = false;

    void Update()
    {
        if (isDead) return;

        safeTimer -= Time.deltaTime;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;

        bool isEnemy = collision.gameObject.CompareTag("Enemy");

        if (isEnemy && safeTimer <= 0f)
        {
            life -= 1;
            safeTimer = safeTime;

            if (lifeText != null)
            {
                lifeText.text = "목숨 " + life;
            }

            if (life <= 0)
            {
                isDead = true;
                Time.timeScale = 0f;

                if (gameOverPanel != null)
                {
                    gameOverPanel.SetActive(true);
                }
            }
        }
    }
}
