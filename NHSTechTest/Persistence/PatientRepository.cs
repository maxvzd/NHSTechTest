using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class PatientRepository(DatabaseContext context) : IPatientRepository
{
    public async Task<Patient?> GetPatientById(int id)
    {
        return await context.Patients.Include(p => p.GpPractice)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}

public interface IPatientRepository
{
    Task<Patient?> GetPatientById(int id);
}