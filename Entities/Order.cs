public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Completed, Cancelled
    public int UserId { get; set; }

    public User? User { get; set; }
    public ICollection<OrderItem>? Items { get; set; }
}
