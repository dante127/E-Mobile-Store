using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EMobileStore.Models
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Photo { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }

        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }
    }

    public class CartViewModel
    {
        public CartViewModel()
        {
            Items = new List<CartItemViewModel>();
        }

        public IList<CartItemViewModel> Items { get; set; }

        public int ItemCount
        {
            get { return Items.Sum(i => i.Quantity); }
        }

        public decimal Subtotal
        {
            get { return Items.Sum(i => i.LineTotal); }
        }

        public bool HasSufficientStock
        {
            get { return Items.All(i => i.Quantity > 0 && i.Quantity <= i.AvailableQuantity); }
        }
    }

    public class CheckoutViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full name")]
        public string Name { get; set; }
    }
}
