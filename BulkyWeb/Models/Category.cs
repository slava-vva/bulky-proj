using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BulkyWeb.Models
{
    public class Category
    {
        public int Id { get; set; }
        [DisplayName("Category Name")]
        [Required]
        public string Name { get; set; }
        [DisplayName("Display Order")]
        [Range(1,100, ErrorMessage = "Display Order must be between 1 and 100")]
        [Required]
        public int DisplayOrder { get; set; }
        [DisplayName("Created Date")]
        public DateTime CreatedDateTime { get; set; } = DateTime.Now;
    }
}
