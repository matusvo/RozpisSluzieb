using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace RozpisSluzieb
{
    internal static class Program
    {
        // Sem program vstúpi ako prvé, keď ho spustíme.
        [STAThread]
        static void Main()
        {
            // Slovenské formátovanie dátumov ("21. 12. 2026") bez ohľadu na nastavenie Windows.
            var slovencina = new CultureInfo("sk-SK");
            CultureInfo.DefaultThreadCurrentCulture = slovencina;
            CultureInfo.DefaultThreadCurrentUICulture = slovencina;
            Thread.CurrentThread.CurrentCulture = slovencina;
            Thread.CurrentThread.CurrentUICulture = slovencina;

            // Moderný vzhľad tlačidiel a ostatných komponentov.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Otvorí hlavné okno. Program beží, kým okno nezavrieme.
            Application.Run(new HlavneOkno());
        }
    }
}
