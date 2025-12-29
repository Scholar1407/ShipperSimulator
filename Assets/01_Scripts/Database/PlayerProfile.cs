public class PlayerProfile
{
    public int Id { get; set; }
    public string PlayerName { get; set; }
    public float CurrentMoney { get; set; }
    
    public int TotalOrdersReceived { get; set; }
    public int TotalOrdersCompleted { get; set; }

    public float TotalTuition { get; set; }     
    public float CurrentTuitionPaid { get; set; }
}   