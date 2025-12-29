using System.ComponentModel.DataAnnotations;

namespace Shoppers.Models
{
    public class Products: BaseModel
    {
        [Required]
        public string Image { get; set; }
        [Required] 
        public string Title { get; set; }
        [Required]
        [MaxLength(30)]
        public string CollectionName { get; set; }

        [Required]
        public double newPrice { get; set; }
    }
}
