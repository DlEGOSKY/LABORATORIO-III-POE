using System;
using System.Windows.Forms;
using InventarioPOE.Formularios;

namespace InventarioPOE
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
