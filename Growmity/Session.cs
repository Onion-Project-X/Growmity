using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Growmity
{
    // Stores the identity and role of the currently signed-in account.
    internal class Session
    {
        // Database identifier for the signed-in user.
        public static int UserId { get; set; }
        // Display name for the signed-in user.
        public static string FullName { get; set; }
        // Email address for the signed-in user.
        public static string Email { get; set; }
        // Application role used to select authorized dashboard workflows.
        public static string Role { get; set; }

        // Clears all signed-in account details when the user logs out.
        public static void Clear()
        {
            UserId = 0;
            FullName = null;
            Email = null;
            Role = null;
        }
    }
}
