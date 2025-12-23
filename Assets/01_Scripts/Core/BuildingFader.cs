using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingFader : MonoBehaviour
{
    [Header("Cài đặt")]
    public Tilemap tilemapToFade;
    [Range(0f, 1f)] public float fadeAlpha = 0.5f;
    public float fadeSpeed = 5f;

    private Collider2D myCollider;
    private float currentAlpha = 1f;
    private float targetAlpha = 1f;
    private BoundsInt areaBounds;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        if (tilemapToFade == null)
        {
            return;
        }

        // Tính vùng bao phủ
        Vector3Int min = tilemapToFade.WorldToCell(myCollider.bounds.min);
        Vector3Int max = tilemapToFade.WorldToCell(myCollider.bounds.max);
        areaBounds = new BoundsInt(min, max - min + new Vector3Int(1, 1, 1));

        // Mở khóa màu ngay khi bắt đầu
        UnlockTilesColor();
    }

    void Update()
    {
        if (Mathf.Abs(currentAlpha - targetAlpha) > 0.01f)
        {
            currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);
            SetAlphaForTiles(currentAlpha);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Vehicle"))
        {
            targetAlpha = fadeAlpha;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Vehicle"))
        {
            targetAlpha = 1f;
        }
    }

    void UnlockTilesColor()
    {
        int count = 0;
        foreach (var pos in areaBounds.allPositionsWithin)
        {
            // Quét từ Z = -10 đến 10 để tìm gạch
            for (int z = -10; z <= 10; z++)
            {
                Vector3Int scanPos = new Vector3Int(pos.x, pos.y, z);
                if (tilemapToFade.HasTile(scanPos))
                {
                    tilemapToFade.SetTileFlags(scanPos, TileFlags.None);
                    count++;
                }
            }
        }
    }

    void SetAlphaForTiles(float alpha)
    {
        Color newColor = new Color(1, 1, 1, alpha);
        foreach (var pos in areaBounds.allPositionsWithin)
        {
            for (int z = -10; z <= 10; z++)
            {
                Vector3Int scanPos = new Vector3Int(pos.x, pos.y, z);
                if (tilemapToFade.HasTile(scanPos))
                {
                    tilemapToFade.SetColor(scanPos, newColor);
                }
            }
        }
    }
}