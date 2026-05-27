using Cwiczenia12.DTOs;
using Cwiczenia12.DTOs.POST;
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
        public async Task<IActionResult> Get([FromQuery] string? search) {
            try {
                var response = await _dbService.Get(search);
                return Ok(response);
            }
            catch (NotFoundException e) {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("{pesel}/bedassignments")]
        public async Task<IActionResult> Post([FromRoute] string pesel, [FromBody] PostBedAssignmentDTO bedAssignment) {
            try {
                var response = await _dbService.Post(pesel, bedAssignment);
                return Created("Created", response);
            } catch (NotFoundException e) {
                return NotFound(e.Message);
            }
        }
    }
}