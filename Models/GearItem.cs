using System.ComponentModel.DataAnnotations;

namespace Gear4U.Models
{
    public class GearItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Gear Name")]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Required]
        [Display(Name = "Price ($)")]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(100)]
        [Display(Name = "Brand")]
        public string Brand { get; set; }

        [StringLength(100)]
        [Display(Name = "Seller Name")]
        public string SellerName { get; set; }

        [Display(Name = "Condition")]
        [StringLength(50)]
        public string Condition { get; set; }

        [Display(Name = "Image URL / Path")]
        [StringLength(500)]
        public string ImageUrl { get; set; }

        public bool IsStoreListing { get; set; }
    }
}