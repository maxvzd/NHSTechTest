using API.Services.Interfaces;
using Domain;
using Persistence;

namespace API.Services;

public class PatientService(IPatientRepository patientRepository) : IPatientService
{
    public async Task<Result<Patient>> GetPatientAsync(int id)
    {
        Patient? patient;
        
        try
        {
            patient = await patientRepository.GetPatientById(id);
        }
        catch (Exception e)
        {
            return new Result<Patient>(ResultError.ConnectionFailure, e.Message);
        }
        
        return  patient is not null ? 
            new Result<Patient>(patient) : 
            new Result<Patient>(ResultError.NotFound, "Patient not found");
    }
}