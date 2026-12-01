namespace BuisnessModel.model;

public class Person
{
    protected bool Equals(Person other)
    {
        return Firstname == other.Firstname && _lastname == other._lastname && DateOfBirth.Equals(other.DateOfBirth);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Person)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Firstname, _lastname, DateOfBirth);
    }

    public int Id { get; set; }
    public string Firstname { get; set; }
    private string _lastname { get; set; }
    public string Lastname
    {
        get => _lastname; 
        set => _lastname = value.ToLower();
    }
    public DateOnly DateOfBirth { get; set; }
    public PersonRole Role { get; set; }
    
    public Person()
    {}

    public Person(string firstname, string lastname, DateOnly dateOfBirth)
    {
        Firstname = firstname;
        Lastname = lastname;
        DateOfBirth = dateOfBirth;
    }
}
