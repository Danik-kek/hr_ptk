using System;
using System.Windows.Forms;

namespace RaiptkHRApp
{
    internal static class Program
    {
        // Глобальная сессия текущего пользователя (доступна из любой формы)
        public static UserSession? CurrentUser { get; set; }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}