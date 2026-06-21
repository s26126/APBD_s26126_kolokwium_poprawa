namespace APBD_s26126_kolokwium_poprawa.Entities;

public class Delivery
{
    public int Id { get; set; }
    public int DriverId { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public Driver Driver { get; set; }
    public DateTime Date { get; set; }
    
    public ICollection<ProductDelivery> ProductDeliveries { get; set; } = [];
}