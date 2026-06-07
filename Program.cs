using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    internal static class Program
    {
        // الذاكرة العامة للتطبيق (مصفوفات الأدوية والشركات والفواتير)
        public static PharmacyDB DB = new PharmacyDB();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // حلقة لا نهائية لإعادة فتح LoginForm بعد كل تسجيل خروج
            while (true)
            {
                LoginForm login = new LoginForm();

                if (login.ShowDialog() == DialogResult.OK)
                {
                    // تسجيل الدخول ناجح، افتح النافذة الرئيسية
                    Application.Run(new MainForm());
                    // بعد إغلاق MainForm (تسجيل خروج)، نعود لفتح LoginForm مرة أخرى
                }
                else
                {
                    // المستخدم ألغى تسجيل الدخول أو أغلق النافذة
                    return;  // أنهِ البرنامج
                }
            }
        }
    }
}