using Domain;

namespace API.Services.Interfaces;

public interface IPatientService
{
    Task<Result<Patient>> GetPatientAsync(int id);
}