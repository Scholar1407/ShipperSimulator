using UnityEngine;

// Class này dùng để lưu dữ liệu tạm thời khi chuyển cảnh
public static class GlobalGameState
{
    public static Vector3 LastPlayerPosition; // Vị trí đứng trước khi vào nhà
    public static Vector3 LastVehiclePosition; // Vị trí xe trước khi vào nhà
    public static bool IsReturningFromInterior = false; // Cờ đánh dấu đang quay lại

    // --- CHỈ SỐ PLAYER (STATS) ---
    public static float SavedHealth = 100f; // Mặc định 100
    public static float SavedHunger = 100f;
    public static bool IsStatsSaved = false; // Cờ kiểm tra xem đã từng lưu chưa
}