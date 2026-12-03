using System;
using EMobileStore.Models;

namespace EMobileStore
{
    /// <summary>
    /// Copies legacy profile fields only after the person confirms ownership of
    /// the matching email address. Legacy passwords are never read or reused.
    /// </summary>
    public static class LegacyCustomerProfileMigration
    {
        public static void Apply(ApplicationUser user, Customer legacyCustomer)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user");
            }
            if (legacyCustomer == null)
            {
                throw new ArgumentNullException("legacyCustomer");
            }

            if (string.IsNullOrWhiteSpace(user.DisplayName))
            {
                user.DisplayName = legacyCustomer.Name;
            }
            if (string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                user.PhoneNumber = legacyCustomer.Phone;
            }

            // The password is not a valid Identity hash and is never accepted
            // for authentication. Clear it after the account holder verifies
            // control of the matching address.
            legacyCustomer.Password = null;
        }
    }
}
