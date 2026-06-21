namespace APBD_s26126_kolokwium_poprawa.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double price { get; set; }
    
    public ICollection<ProductDelivery> ProductDeliveries { get; set; } = [];
}