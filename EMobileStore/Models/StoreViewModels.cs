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

    public static class CartPriceSnapshot
    {
        public static Dictionary<int, decimal> Capture(CartViewModel cart)
        {
            return cart.Items.ToDictionary(item => item.ProductId, item => item.UnitPrice);
        }

        public static bool Matches(
            IDictionary<int, decimal> snapshot,
            CartViewModel currentCart)
        {
            return snapshot != null
                && snapshot.Count == currentCart.Items.Count
                && currentCart.Items.All(item => snapshot.ContainsKey(item.ProductId)
                    && snapshot[item.ProductId] == item.UnitPrice);
        }
    }

    public class ResendConfirmationViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class CheckoutViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full name")]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Street address")]
        public string ShippingAddress { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "City or locality")]
        public string ShippingCity { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "State, province, or region")]
        public string ShippingRegion { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Postal code")]
        public string ShippingPostalCode { get; set; }

        [Required]
        [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "Enter a two-letter ISO country code.")]
        [Display(Name = "Country code (ISO alpha-2)")]
        public string ShippingCountryCode { get; set; }
    }
}
