using Cwiczenia12.DTOs;
using Cwiczenia12.Exceptions;
using Cwiczenia12.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cwiczenia12.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase {
        private readonly IDbService _dbService;

        public PatientsController(IDbService dbService) {
            _dbService = dbService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? element) {
            try {
                var response = await _dbService.Get(element);
                return Ok(response);
            }
            catch (NotFoundException e) {
                return NotFound();
            }
        }
    }
}