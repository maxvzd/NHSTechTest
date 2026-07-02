namespace Domain;

public class GpPractice
{
    
    public string Name { get; init; }

    public int Id { get; init; }
    
    public GpPractice() { }
    
    public GpPractice(int id, string name)
    {
        Id = id;
        Name = name;
    }
}