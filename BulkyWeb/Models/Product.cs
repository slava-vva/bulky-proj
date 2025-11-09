using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BulkyWeb.Models
{
    public class Product
    {
        public int Id { get; set; }
        [DisplayName("Title")]
        [Required]
        public string Title { get; set; }
        [Required]

        public string Description { get; set; }

        [Required]
        public string ISBN { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public double Price { get; set; }


    }


}
