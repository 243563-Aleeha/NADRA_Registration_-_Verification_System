using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NADRA.Api.DTOs;
using NADRA.Api.Models;
using NADRA.Api.Services;

namespace NADRA.Api.Controllers
{
    [ApiController]
    [Route("api/citizens")]
    public class CitizensController : ControllerBase
    {
        private readonly CitizenService _citizenService;

        public CitizensController(CitizenService citizenService)
        {
            _citizenService = citizenService;
        }

        // ADMIN: Create Citizen
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CreateCitizen(CitizenCreateDto dto)
        {
            var result = _citizenService.CreateCitizen(dto);
            return Ok(result);
        }

        // ADMIN / OFFICER: Verify Citizen
        [Authorize]
        [HttpGet("verify/{cnic}")]
        public IActionResult VerifyCitizen(string cnic)
        {
            var citizen = _citizenService.GetCitizenByCNIC(cnic);
            if (citizen == null)
                return NotFound("Citizen not found");

            return Ok(citizen);
        }
    }
}
