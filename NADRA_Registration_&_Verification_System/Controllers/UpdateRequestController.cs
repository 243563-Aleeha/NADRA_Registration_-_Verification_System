using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NADRA.Api.DTOs;
using NADRA.Api.Services;

namespace NADRA.Api.Controllers
{
    [ApiController]
    [Route("api/update-requests")]
    public class UpdateRequestsController : ControllerBase
    {
        private readonly UpdateRequestService _service;

        public UpdateRequestsController(UpdateRequestService service)
        {
            _service = service;
        }

        // Department Officer: Request Update
        [Authorize(Roles = "DepartmentOfficer")]
        [HttpPost]
        public IActionResult SubmitRequest(UpdateRequestDto dto)
        {
            _service.SubmitUpdateRequest(dto);
            return Ok("Update request submitted");
        }

        // Admin: Approve Request
        [Authorize(Roles = "Admin")]
        [HttpPost("approve/{id}")]
        public IActionResult Approve(int id)
        {
            _service.ApproveRequest(id);
            return Ok("Request approved");
        }
    }
}
