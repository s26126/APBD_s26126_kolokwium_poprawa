using APBD_s26126_kolokwium_poprawa.DTOs;

namespace APBD_s26126_kolokwium_poprawa.Services;

public interface IDbService
{
    Task<IEnumerable<DeliveryDto>> GetDeliveriesById(int id);
    
    
}