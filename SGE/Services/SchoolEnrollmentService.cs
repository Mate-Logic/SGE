using Mapster;
using MapsterMapper;
using SGE.Data;
using Microsoft.EntityFrameworkCore;
using SGE.Data.DTOs;
using SGE.Data.Models;

namespace SGE.Services
{
    public interface ISchoolEnrollmentService
    {
        Task<SchoolEnrollmentDto?> GetCurrentEnrollmentAsync();
        Task<bool> HasActiveEnrollmentAsync();
        Task CreateEnrollmentAsync(SchoolEnrollmentDto enrollment);
        Task UpdateEnrollmentAsync(SchoolEnrollmentDto enrollment);
    }

    public class SchoolEnrollmentService : ISchoolEnrollmentService
    {
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;

        public SchoolEnrollmentService(SGEDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SchoolEnrollmentDto?> GetCurrentEnrollmentAsync()
        {
            // Fechas y enlace coinciden por nombre con la entidad
            return await _context.Set<SchoolEnrollment>().AsNoTracking()
                .ProjectToType<SchoolEnrollmentDto>(_mapper.Config)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> HasActiveEnrollmentAsync()
        {
            return await _context.Set<SchoolEnrollment>().AnyAsync();
        }

        public async Task CreateEnrollmentAsync(SchoolEnrollmentDto enrollment)
        {
            if (await HasActiveEnrollmentAsync())
            {
                throw new InvalidOperationException("There is already an active enrollment.");
            }

            _context.Set<SchoolEnrollment>().Add(_mapper.Map<SchoolEnrollment>(enrollment));
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEnrollmentAsync(SchoolEnrollmentDto enrollment)
        {
            var existingEnrollment = await _context.Set<SchoolEnrollment>().FirstOrDefaultAsync();
            if (existingEnrollment == null)
            {
                throw new KeyNotFoundException("No enrollment found to update.");
            }

            // Copia fechas y enlace (el Id no está en el DTO)
            _mapper.Map(enrollment, existingEnrollment);
            await _context.SaveChangesAsync();
        }
    }
}
