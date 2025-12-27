using UnityEngine;

// Class này dùng để lưu dữ liệu tạm thời khi chuyển cảnh
public static class GlobalGameState
{
    public static Vector3 LastPlayerPosition; // Vị trí đứng trước khi vào nhà
    public static Vector3 LastVehiclePosition; // Vị trí xe trước khi vào nhà
    public static bool IsReturningFromInterior = false; // Cờ đánh dấu đang quay lại

    // Chỉ số Player
    public static float SavedHealth; // Mặc định 100
    public static float SavedHunger;
    public static bool IsStatsSaved = false; // Cờ kiểm tra xem đã từng lưu chưa

     // Chỉ số Xe
    public static float SavedFuel;
    public static bool IsFuelSaved = false;
}