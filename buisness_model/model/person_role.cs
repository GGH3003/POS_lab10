namespace BuisnessModel.model;

public abstract class PersonRole
{
    public int Id { get; set; }
    public string RoleName { get; set; }
    public Person Person { get; set; }
    public int PersonId { get; set; }

    public PersonRole() { }

    public PersonRole(string roleName)
    {
        RoleName = roleName;
    }
}
