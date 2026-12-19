using System;
using System.Threading;
using System.Windows;

namespace MilkFrog
{
    internal static class Program
    {
        [STAThread]
        public static int Main()
        {
            bool first;
            using (var mutex = new Mutex(true, @"Local\MilkFrogPet", out first))
            {
                if (!first) return 0;
                try
                {
                    var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                    return app.Run(new PetWindow());
                }
                catch (Exception error)
                {
                    Storage.Log(error);
                    MessageBox.Show(error.Message, "奶蛙无法启动");
                    return 1;
                }
            }
        }
    }
}
