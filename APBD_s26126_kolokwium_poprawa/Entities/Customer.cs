using System.Data;

namespace APBD_s26126_kolokwium_poprawa.Entities;

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    
    public ICollection<Delivery> Deliveries { get; set; } = [];
}