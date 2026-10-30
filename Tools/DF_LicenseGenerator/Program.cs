using System;
using System.Windows.Forms;

namespace DF_LicenseGenerator
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmKeyGen());
        }
    }
}
