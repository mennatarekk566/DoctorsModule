using DoctorsModule.Entities;

namespace DoctorsModule.Repositories.Interfaces;

public interface IDoctorRepository : IGenericRepository<Doctor, int>
{
    Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
    Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
}
