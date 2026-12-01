namespace BuisnessModel.model;

public record TeacherIdentifier
{
    private string _identifier { get; set; }
    public string Identifier
    {
        get => _identifier;
        set
        {
            if (value.Length > 3 && value.Length < 10)
                _identifier = value;
            else
                throw new InvalidDataException();
        }
    }

    public TeacherIdentifier()
    {
    }
    public TeacherIdentifier(string identifier)
    {
        Identifier = identifier;
    }
}
