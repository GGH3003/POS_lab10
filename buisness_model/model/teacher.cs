namespace BuisnessModel.model;

public class Teacher : PersonRole
{
    public Teacher() { }

    public Teacher(string roleName, TeacherIdentifier teacherIdentifier)
        : base(roleName)
    {
        TeacherIdentifier = teacherIdentifier;
    }

    public TeacherIdentifier TeacherIdentifier { get; set; }
}