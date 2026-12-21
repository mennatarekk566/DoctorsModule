using DoctorsModule.Contexts;
using DoctorsModule.Entities;
using DoctorsModule.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoctorsModule.Repositories.Classes;

public class DoctorRepository : GenericRepository<Doctor, int>, IDoctorRepository
{
    private readonly AppDbContext _dbContext;

    public DoctorRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
    {
        return await _dbContext.Doctors
            .AsNoTracking()
            .Include(d => d.Clinic)
            .ToListAsync(ct);
    }

    public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
    {
        return await _dbContext.Doctors
            .Include(d => d.Clinic)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }
}
