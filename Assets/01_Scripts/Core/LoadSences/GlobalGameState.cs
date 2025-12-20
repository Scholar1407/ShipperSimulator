using UnityEngine;

// Class này dùng để lưu dữ liệu tạm thời khi chuyển cảnh
public static class GlobalGameState
{
    public static Vector3 LastWorldPosition; // Vị trí đứng trước khi vào nhà
    public static bool IsReturningFromInterior = false; // Cờ đánh dấu đang quay lại
}