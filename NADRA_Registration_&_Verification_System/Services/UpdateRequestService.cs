using NADRA.Api.Data;
using NADRA.Api.DTOs;
using NADRA.Api.Models;

namespace NADRA.Api.Services
{
    public class UpdateRequestService
    {
        private readonly AppDbContext _context;

        public UpdateRequestService(AppDbContext context)
        {
            _context = context;
        }

        public void SubmitUpdateRequest(UpdateRequestDto dto)
        {
            var citizen = _context.Citizens.Find(dto.CitizenId);

            if (citizen == null)
                throw new Exception("Citizen not found");

            var request = new CitizenUpdateRequest
            {
                CitizenId = dto.CitizenId,
                RequestedField = dto.RequestedField,
                OldValue = citizen.Address!,
                NewValue = dto.NewValue
            };

            _context.CitizenUpdateRequests.Add(request);
            _context.SaveChanges();
        }

        public void ApproveRequest(int requestId)
        {
            var request = _context.CitizenUpdateRequests.Find(requestId);

            if (request == null)
                throw new Exception("Request not found");

            var citizen = _context.Citizens.Find(request.CitizenId);

            if (request.RequestedField == "Address")
                citizen!.Address = request.NewValue;

            request.Status = "Approved";
            _context.SaveChanges();
        }
    }
}
