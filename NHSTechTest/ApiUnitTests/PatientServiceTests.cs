using API.Services;
using Domain;
using Microsoft.Data.Sqlite;
using Moq;
using Persistence;

namespace ApiUnitTests;

public class PatientServiceTests
{
    private readonly Mock<IPatientRepository> _mockPatientRepository = new();
    private readonly PatientService _serviceUnderTest;
    private const int EXPECTED_PATIENT_ID = 1;
    private readonly Patient? _expectedPatient = new Patient(EXPECTED_PATIENT_ID, "1234", "Tony Rice", new DateTime(1956, 5, 3), new GpPractice(1, "gp practice"));

    public PatientServiceTests()
    {
        _serviceUnderTest = new PatientService(_mockPatientRepository.Object);
    }
    
    [Fact]
    public async Task GivenAPatientInADatabase_WhenThePatientIsRetrieved_ThenTheServiceReturnsThePatient()
    {
        //Given
        _mockPatientRepository
            .Setup(x => x.GetPatientById(EXPECTED_PATIENT_ID))
            .ReturnsAsync(_expectedPatient);

        //When
        var result = await _serviceUnderTest.GetPatientAsync(EXPECTED_PATIENT_ID);

        //Then
        Assert.True(result.Success);
        Assert.Equal(ResultError.None, result.Error);
        AssertPatientsAreEqual(_expectedPatient, result.Data);
    }
    
    [Fact]
    public async Task GivenNoMatchingPatientInDatabase_WhenThePatientIsRetrieved_ThenAFailureResultIsReturned()
    {
        //Given
        _mockPatientRepository
            .Setup(x => x.GetPatientById(EXPECTED_PATIENT_ID))
            .ReturnsAsync(null as Patient);

        //When
        var result = await _serviceUnderTest.GetPatientAsync(EXPECTED_PATIENT_ID);

        //Then
        Assert.False(result.Success);
        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Equal("Patient not found", result.ErrorMessage);
    }
    
    [Fact]
    public async Task GivenAFaultyConnectionToTheDatabase_WhenThePatientIsRetrieved_ThenAnErrorResultIsReturned()
    {
        //Given
        const string expectedErrorMessage = "ka boom";
        _mockPatientRepository
            .Setup(x => x.GetPatientById(EXPECTED_PATIENT_ID))
            .Throws(new SqliteException(expectedErrorMessage, -1));
        
        //When
        var result = await _serviceUnderTest.GetPatientAsync(EXPECTED_PATIENT_ID);
        
        //Then
        Assert.False(result.Success);
        Assert.Equal(ResultError.ConnectionFailure, result.Error);
        Assert.Equal(expectedErrorMessage, result.ErrorMessage);
    }

    private static void AssertPatientsAreEqual(Patient? expected, Patient? actual)
    {
        Assert.Equal(expected?.Id, actual?.Id);
        Assert.Equal(expected?.Name, actual?.Name);
        Assert.Equal(expected?.DateOfBirth, actual?.DateOfBirth);
        Assert.Equal(expected?.GpPractice, actual?.GpPractice);
        Assert.Equal(expected?.NhsNumber, actual?.NhsNumber);
    }
}