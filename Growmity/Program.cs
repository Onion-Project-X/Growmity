using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Growmity
{
    // Contains the Windows Forms application's startup entry point.
    internal static class Program
    {
        /// <summary>
        /// Configures WinForms and starts the application with the sign-in form.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Apply the Windows visual style settings to the application's controls.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
