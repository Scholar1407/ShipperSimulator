using UnityEngine;
using UnityEditor.Tilemaps;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Tạo menu để bấm chuột phải là thấy ngay
[CreateAssetMenu(fileName = "New Random Brush", menuName = "Brushes/Random Prefab Brush")]
[CustomGridBrush(false, true, false, "Random Prefab Brush")]
public class RandomPrefabBrush : GridBrush
{
    // Danh sách các căn nhà để random
    public GameObject[] prefabs;

    // Tùy chọn: Random xoay hoặc lật (nếu thích)
    public bool randomRotation = false;

    public override void Paint(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
    {
        if (prefabs == null || prefabs.Length == 0) return;

        // 1. Xóa vật cũ ở ô đó đi (tránh vẽ đè nhiều nhà lên nhau)
        Erase(gridLayout, brushTarget, position);

        // 2. Chọn ngẫu nhiên 1 cái nhà
        GameObject prefabToPaint = prefabs[Random.Range(0, prefabs.Length)];

        // 3. Tạo ra map (Dùng PrefabUtility để nó vẫn là Prefab xịn)
        GameObject instance = null;
#if UNITY_EDITOR
        instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabToPaint);
#else
        instance = Instantiate(prefabToPaint);
#endif

        if (instance != null)
        {
            // 4. Đặt vị trí chính giữa ô lưới
            instance.transform.position = gridLayout.LocalToWorld(gridLayout.CellToLocalInterpolated(position + new Vector3(.5f, .5f, 0f)));
            instance.transform.SetParent(brushTarget.transform);

            // 5. Xoay ngẫu nhiên (nếu bật) - Chỉ xoay quanh trục Z
            if (randomRotation)
            {
                instance.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
            }

            // Đảm bảo Undo được (Ctrl+Z)
#if UNITY_EDITOR
            Undo.RegisterCreatedObjectUndo(instance, "Paint Prefab");
#endif
        }
    }

    public override void Erase(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
    {
        // Tìm xem ở ô đó có cái nhà nào không để xóa
        Transform targetTransform = brushTarget.transform;
        // Quét ngược từ dưới lên để xóa an toàn
        for (int i = targetTransform.childCount - 1; i >= 0; i--)
        {
            Transform child = targetTransform.GetChild(i);
            // Nếu vị trí của con trùng với ô đang tẩy
            if (gridLayout.WorldToCell(child.position) == position)
            {
#if UNITY_EDITOR
                Undo.DestroyObjectImmediate(child.gameObject);
#else
                DestroyImmediate(child.gameObject);
#endif
            }
        }
    }
}