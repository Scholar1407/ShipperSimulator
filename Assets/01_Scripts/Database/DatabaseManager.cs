using UnityEngine;
using System.Linq;
using System;
using System.Collections.Generic;

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance { get; private set; }
    public PlayerProfile CurrentProfile { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // <--- THÊM DÒNG NÀY: Giúp nó sống qua mọi Scene
            InitializeDatabase(); // Chỉ load DB một lần duy nhất lúc đầu game
        }
        else Destroy(gameObject);
    }

    private void InitializeDatabase()
    {
        using (var db = new GameDbContext())
        {
            // 1. Tự động tạo file game.db nếu chưa có
            db.Database.EnsureCreated();
            
            // 2. Nếu chưa có Profile nào (Game mới), tạo Profile mặc định
            if (!db.PlayerProfiles.Any())
            {
                var newProfile = new PlayerProfile
                {
                    PlayerName = "Player One",
                    CurrentMoney = 0,
                    TotalOrdersReceived = 0,
                    TotalOrdersCompleted = 0
                };
                db.PlayerProfiles.Add(newProfile);
                db.SaveChanges();
            }

            // 3. Load Profile lên bộ nhớ tạm
            CurrentProfile = db.PlayerProfiles.First();
            Debug.Log($"✅ Database Loaded! Money: {CurrentProfile.CurrentMoney}");
            Debug.Log("📂 ĐƯỜNG DẪN DATABASE: " + Application.persistentDataPath);
        }
    }

    // --- CÁC HÀM GỌI TỪ GAMEPLAY ---

    // 1. GỌI KHI NHẬN ĐƠN
    public void LogAcceptedOrder(string pickup, string delivery, float price)
    {
        using (var db = new GameDbContext())
        {
            // Tạo log mới
            var log = new DeliveryLog
            {
                PickupLocation = pickup,
                DeliveryLocation = delivery,
                Price = price,
                IsSuccess = false,
                Status = DeliveryStatus.Received,
                CreatedTime = DateTime.Now
            };

            // Cập nhật thống kê Player
            var profile = db.PlayerProfiles.First();
            profile.TotalOrdersReceived++;

            db.DeliveryLogs.Add(log);
            db.SaveChanges();
            
            // Cập nhật lại cache
            CurrentProfile = profile;
        }
    }

    // 2. GỌI KHI HOÀN THÀNH ĐƠN
    public void CompleteOrder(string pickup, string delivery, float price)
    {
        using (var db = new GameDbContext())
        {
            // Tìm đơn hàng đang chạy (Received) khớp với thông tin vừa giao
            // Lấy cái mới nhất (OrderByDescending) đề phòng trùng lặp
            var log = db.DeliveryLogs
                        .OrderByDescending(x => x.CreatedTime)
                        .FirstOrDefault(x => 
                            x.PickupLocation == pickup && 
                            x.DeliveryLocation == delivery && 
                            x.Status == DeliveryStatus.Received);

            if (log != null)
            {
                // Cập nhật Log
                log.Status = DeliveryStatus.Completed;
                log.IsSuccess = true;
                log.CompletedTime = DateTime.Now;

                // Cập nhật Tiền và Thống kê Player
                var profile = db.PlayerProfiles.First();
                profile.CurrentMoney += price;
                profile.TotalOrdersCompleted++;

                db.SaveChanges();
                
                // Cập nhật lại cache để UI hiển thị đúng
                CurrentProfile = profile;
                Debug.Log($"💰 Đã lưu tiền! Tổng: {profile.CurrentMoney}");
            }
        }
    }

    // 3. GỌI KHI TỪ CHỐI (Decline)
    // Lưu ngay 1 log thất bại để tính tỷ lệ hoạt động sau này
    public void LogDeclinedOrder(string pickup, string delivery, float price)
    {
        using (var db = new GameDbContext())
        {
            var log = new DeliveryLog
            {
                PickupLocation = pickup,
                DeliveryLocation = delivery,
                Price = price,
                IsSuccess = false,
                Status = DeliveryStatus.Declined,
                CreatedTime = DateTime.Now,
                CompletedTime = DateTime.Now
            };

            // Vẫn tính vào tổng số đơn đã được hệ thống phát
            // TotalOrdersReceived = Tổng đơn hệ thống phát
            var profile = db.PlayerProfiles.First();
            profile.TotalOrdersReceived++;

            db.DeliveryLogs.Add(log);
            db.SaveChanges();
            CurrentProfile = profile;
        }
    }

    public List<DeliveryLog> GetRecentHistory(int limit = 20)
    {
        using (var db = new GameDbContext())
        {
            return db.DeliveryLogs
                     .OrderByDescending(x => x.CreatedTime) // Mới nhất lên đầu
                     .Take(limit)
                     .ToList();
        }
    }

    public void UpdateMoneyInDB(float newMoneyBalance)
    {
        using (var db = new GameDbContext())
        {
            var profile = db.PlayerProfiles.First();
            profile.CurrentMoney = newMoneyBalance;
            db.SaveChanges();
            
            // Cập nhật lại cache trong bộ nhớ
            CurrentProfile = profile; 
            Debug.Log($"💾 Database Updated! New Balance: {CurrentProfile.CurrentMoney}");
        }
    }

    public void ResetDatabase()
    {
        using (var db = new GameDbContext())
        {
            var profile = db.PlayerProfiles.FirstOrDefault();
            if (profile != null)
            {
                profile.CurrentMoney = 0; 
                profile.TotalOrdersReceived = 0;
                profile.TotalOrdersCompleted = 0;
                // Xóa lịch sử đơn hàng cũ nếu cần
                var logs = db.DeliveryLogs.ToList();
                db.DeliveryLogs.RemoveRange(logs);
                
                db.SaveChanges();
                CurrentProfile = profile; // Cập nhật lại cache
                Debug.Log("🧹 Database đã được đưa về trạng thái mới (New Game).");
            }
        }
    }
}