using NADRA.Api.Data;
using NADRA.Api.DTOs;
using NADRA.Api.Models;

namespace NADRA.Api.Services
{
    public class CitizenService
    {
        private readonly AppDbContext _context;

        public CitizenService(AppDbContext context)
        {
            _context = context;
        }

        public Citizen CreateCitizen(CitizenCreateDto dto)
        {
            var citizen = new Citizen
            {
                FullName = dto.FullName,
                CNIC = dto.CNIC,
                FatherName = dto.FatherName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Address = dto.Address,
                MaritalStatus = dto.MaritalStatus
            };

            _context.Citizens.Add(citizen);
            _context.SaveChanges();

            return citizen;
        }

        public Citizen? GetCitizenByCNIC(string cnic)
        {
            return _context.Citizens.FirstOrDefault(c => c.CNIC == cnic);
        }
    }
}
