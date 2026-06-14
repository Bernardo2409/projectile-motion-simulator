using System;
using System.Windows.Forms;

namespace Projeto_1
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Console.WriteLine("Current Directory: " + Environment.CurrentDirectory);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Create an instance of your MainForm
            MainForm mainForm = new MainForm();   
            
            // Initialize WinForm
            Application.Run(mainForm);
        }
    }
}