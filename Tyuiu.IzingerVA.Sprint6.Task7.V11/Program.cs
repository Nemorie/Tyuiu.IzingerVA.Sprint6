namespace Tyuiu.IzingerVA.Sprint6.Task7.V11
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
