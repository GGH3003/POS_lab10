namespace BuisnessModel.model;

public class Student : PersonRole
{
    public Student() { }

    public Student(string roleName, StudentIdentifier studentIdentifier)
        : base(roleName)
    {
        StudentIdentifier = studentIdentifier;
    }

    public StudentIdentifier StudentIdentifier { get; set; }
}
