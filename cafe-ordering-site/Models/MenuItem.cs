using System.ComponentModel.DataAnnotations;

namespace cafe_ordering_site.Models
{
    public class MenuItem
    {

        public int Id { get; set; }
        [StringLength(50)]
        public string Name {get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        [MaxLength(100)]
        public string Description { get; set; }



    }
}
