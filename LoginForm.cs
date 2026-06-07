using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // زر الدخول


        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            // اسم المستخدم وكلمة المرور (مستخدم واحد فقط)
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // التحقق من صحة البيانات
            if (username == "admin" && password == "123")
            {
                // تعيين النتيجة إلى OK
                this.DialogResult = DialogResult.OK;
                this.Close();  // إغلاق نافذة تسجيل الدخول
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ في تسجيل الدخول",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // تفريغ الحقول وإعادة التركيز
                txtUsername.Text = "";
                txtPassword.Text = "";
                txtUsername.Focus();
            }
        }
        // زر الإلغاء


        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}