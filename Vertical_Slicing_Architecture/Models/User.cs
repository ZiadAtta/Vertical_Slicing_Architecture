namespace Vertical_Slicing_Architecture.Models
{
    public class User : BaseEntity<Guid>
    {
       public string FirstName { get; set; }
       public string SecondName { get; set; }
    }
}
