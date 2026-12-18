using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Growmity
{
    internal class Session
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string Email { get; set; }
        public static string Role { get; set; }

        public static void Clear()
        {
            UserId = 0;
            FullName = null;
            Email = null;
            Role = null;
        }
    }
}
