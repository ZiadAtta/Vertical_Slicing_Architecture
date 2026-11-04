using System.ComponentModel.DataAnnotations;

namespace Vertical_Slicing_Architecture.Models
{
    public class BaseEntity<TKey>
    {
        [Key]
        public TKey Id { get; set; } = default!;
        public bool Deleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
