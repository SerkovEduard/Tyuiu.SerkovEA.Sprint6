
using Tyuiu.SerkovEA.Sprint6.Task0.V1.Lib;

namespace Tyuiu.SerkovEA.Sprint6.Task0.V1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {

            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain());
        }


    }
}
