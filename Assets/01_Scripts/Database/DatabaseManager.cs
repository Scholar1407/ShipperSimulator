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
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    private void Start()
    {
        InitializeDatabase();
    }
    
    private void InitializeDatabase()
    {
        // string dbPath = System.IO.Path.Combine(Application.persistentDataPath, "game.db");
        // Debug.Log("📂 ĐANG KIỂM TRA DATABASE TẠI: " + dbPath);

        // --- ĐOẠN CODE "HẠT NHÂN": XÓA CŨ TẠO MỚI ---
        // Chỉ bật đoạn này khi cấu trúc DB thay đổi hoặc bị lỗi "no such table"
        // try 
        // {
        //     if (System.IO.File.Exists(dbPath))
        //     {
        //         System.IO.File.Delete(dbPath);
        //         Debug.Log("⚠️ Đã xóa Database cũ để tạo mới cấu trúc (Hard Reset).");
        //     }
        // }
        // catch (System.Exception e)
        // {
        //     Debug.LogError("Không thể xóa file DB cũ: " + e.Message);
        // }

        using (var db = new GameDbContext())
        {
            // Lệnh này sẽ tạo lại file game.db và toàn bộ bảng (Tables) dựa trên code C#
            db.Database.EnsureCreated();
            
            // Tạo dữ liệu mặc định nếu bảng rỗng
            if (!db.PlayerProfiles.Any())
            {
                var newProfile = new PlayerProfile
                {
                    PlayerName = "Adam", 
                    CurrentMoney = 0,
                    TotalOrdersReceived = 0,
                    TotalOrdersCompleted = 0,
                    TotalTuition = 7500000, 
                    CurrentTuitionPaid = 0
                };
                db.PlayerProfiles.Add(newProfile);
                db.SaveChanges();
                Debug.Log("✅ Đã tạo Profile mặc định mới.");
            }

            // Load Profile lên bộ nhớ
            CurrentProfile = db.PlayerProfiles.First();
            Debug.Log($"✅ Database Loaded Success! Money: {CurrentProfile.CurrentMoney}");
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

    public void PayTuitionToDB(float amount)
    {
        using (var db = new GameDbContext())
        {
            var profile = db.PlayerProfiles.First();
            profile.CurrentTuitionPaid += amount;
            
            // Đảm bảo không đóng lố
            if (profile.CurrentTuitionPaid > profile.TotalTuition)
                profile.CurrentTuitionPaid = profile.TotalTuition;

            db.SaveChanges();
            
            // Cập nhật Cache
            CurrentProfile = profile;
            Debug.Log($"💸 Đã đóng thêm: {amount}. Tổng đã đóng: {CurrentProfile.CurrentTuitionPaid}/{CurrentProfile.TotalTuition}");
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