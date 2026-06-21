namespace APBD_s26126_kolokwium_poprawa.Entities;

public class ProductDelivery
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int DeliveryId { get; set; }
    public Product Product { get; set; }
    public Delivery Delivery { get; set; }
    public int amount { get; set; }
}