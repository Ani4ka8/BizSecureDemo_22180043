namespace BizSecureDemo_22180043.Models;
public class Orders
{
    public int Id { get; set; }
    public int UserId { get; set; }          // собственик
    public string Title { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
