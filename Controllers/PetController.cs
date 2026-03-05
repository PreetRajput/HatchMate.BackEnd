using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Driver;
using WebApplication1.services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetController : ControllerBase
    {
        public PetService _petService { get; set; }
        
        public PetController(PetService petService)
        {
            _petService = petService;
        }

        [HttpPost]
        [Authorize]
        public async Task<bool> postPetInfo([FromBody] PetInfoDto dto)
        {
            var response;

        }
    }
}
