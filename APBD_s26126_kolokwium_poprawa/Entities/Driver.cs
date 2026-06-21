namespace APBD_s26126_kolokwium_poprawa.Entities;

public class Driver
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string LicenseNumber { get; set; }
    
    public ICollection<Delivery> Deliveries { get; set; } = [];
}