using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class DatabaseContext(DbContextOptions options) : DbContext(options)
{
    public required DbSet<Patient> Patients { get; set; }
    public required DbSet<GpPractice> GpPractices { get; set; }
}