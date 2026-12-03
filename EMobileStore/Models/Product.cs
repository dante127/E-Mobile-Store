using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EMobileStore.Models
{
    public class Product
    {
        public Product()
        {
            this.Orders = new List<Order>();
        }

        public int ProductId { get; set; }
        public string Name { get; set; }
        [Range(typeof(decimal), "0", "9999999999999999.99")]
        [Column(TypeName = "decimal")]
        public decimal? price { get; set; }
        public Nullable<int> quatity { get; set; }
        public string Photo { get; set; }
        public string description { get; set; }
        public Nullable<int> IdCat { get; set; }
        public string color { get; set; }
        public Nullable<double> storage { get; set; }
        public Nullable<int> score { get; set; }

        public virtual Category Category { get; set; }

        public virtual List<Order> Orders { get; set; }
    }
}