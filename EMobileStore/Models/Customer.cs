using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EMobileStore.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }

        public string Email { get; set; }

        // Legacy column retained so existing databases remain readable.
        // Authentication now uses ASP.NET Identity; do not read or write this.
        [Obsolete("Legacy plaintext credential. Use ASP.NET Identity instead.")]
        public string Password { get; set; }
    }
}