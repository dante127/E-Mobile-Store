using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMobileStore.Models
{
    public class ProductRating
    {
        public int ProductRatingId { get; set; }

        [Range(1, 5)]
        public int Score { get; set; }

        [Index("IX_ProductRating_Product_User", 1, IsUnique = true)]
        public int ProductId { get; set; }

        [Index("IX_ProductRating_Product_User", 2, IsUnique = true)]
        [StringLength(128)]
        public string UserId { get; set; }

        public virtual Product Product { get; set; }
    }
}