using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RVM_CMS
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form currentForm = new frm_LandPage();

            while (currentForm != null)
            {
                Application.Run(currentForm);

                // Older C# syntax for interface check
                IFormNavigation nav = currentForm as IFormNavigation;

                if (nav != null)
                    currentForm = nav.NextForm;
                else
                    currentForm = null;
            }
        }
    }
}