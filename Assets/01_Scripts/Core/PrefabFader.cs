using UnityEngine;

public class PrefabFader : MonoBehaviour
{
    [Range(0f, 1f)] public float fadeAlpha = 0.5f;
    public float fadeSpeed = 10f;

    private SpriteRenderer spriteRenderer;
    private float targetAlpha = 1f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Chuyển màu mượt mà
        if (Mathf.Abs(spriteRenderer.color.a - targetAlpha) > 0.01f)
        {
            float newAlpha = Mathf.MoveTowards(spriteRenderer.color.a, targetAlpha, fadeSpeed * Time.deltaTime);
            Color tmp = spriteRenderer.color;
            tmp.a = newAlpha;
            spriteRenderer.color = tmp;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Vehicle")) targetAlpha = fadeAlpha;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Vehicle")) targetAlpha = 1f;
    }
}