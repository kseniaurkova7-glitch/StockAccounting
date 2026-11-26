using StockAccounting.Forms;

namespace StockAccounting
{
    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
