using APBD_s26126_kolokwium_poprawa.Entities;
using APBD_s26126_kolokwium_poprawa.Exceptions;
using APBD_s26126_kolokwium_poprawa.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_s26126_kolokwium_poprawa.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DeliveriesController : ControllerBase
{
    private readonly IDbService _dbService;
    
    public DeliveriesController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [Route("deliveries/{id}")]
    [HttpGet]
    public async Task<ActionResult<Delivery>> GetDelivery(int id)
    {
        try
        {
            var deliveries = await _dbService.GetDeliveriesById(id);
            
            return Ok(deliveries);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    
    
    
}