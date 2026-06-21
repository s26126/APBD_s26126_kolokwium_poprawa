namespace APBD_s26126_kolokwium_poprawa.DTOs;

public class DeliveryDto
{
    public DateTime date { get; set; }
    public IEnumerable<DriverDto> drivers { get; set; } = [];
    public IEnumerable<ProductDto> Products { get; set; } = [];
}