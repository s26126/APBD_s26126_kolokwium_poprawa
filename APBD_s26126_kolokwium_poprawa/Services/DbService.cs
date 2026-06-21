using APBD_s26126_kolokwium_poprawa.Data;
using APBD_s26126_kolokwium_poprawa.DTOs;

namespace APBD_s26126_kolokwium_poprawa.Services;

public class DbService  : IDbService
{
    private readonly AppDbContext _dbcontext;
    
    public DbService(AppDbContext context)
    {
        _dbcontext = context;
    }


    public async Task<IEnumerable<DeliveryDto>> GetDeliveriesById(int id)
    {
        // var res = await _dbcontext.Deliveries
        //     .Where(x => x.Id == id)
        //     .Select(x => new DeliveryDto
        //     {
        //     }
        

    return null;
}
}