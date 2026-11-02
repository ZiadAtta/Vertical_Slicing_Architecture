using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vertical_Slicing_Architecture.Models
{
    public class BaseEntity<TKey>
    {
        [Key]
        public TKey Id { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
