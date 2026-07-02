namespace Domain;

public class Patient
{
    public Patient() { }

    public Patient(int id, string nhsNumber, string name, DateTime dateOfBirth, GpPractice gpPractice)
    {
        Id = id;
        NhsNumber = nhsNumber;
        Name = name;
        DateOfBirth = dateOfBirth;
        GpPractice = gpPractice;
        GpPracticeId = gpPractice.Id;
    }

    public int  Id { get; init; }
    public string NhsNumber { get; init; }
    public string Name { get; init; }
    public DateTime DateOfBirth { get; init; }
    public int GpPracticeId { get; init; }
    public GpPractice GpPractice { get; init; }
}