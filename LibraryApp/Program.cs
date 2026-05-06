using System;
using System.Windows.Forms;

namespace LibraryApp
{
    static class Program
    {
        public static ListaKnjiga lista = new ListaKnjiga();

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
