using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            lblWelcome.Text = "مرحباً، admin";
        }

        // فتح إدارة الأدوية
        private void btnManageMedicines_Click_1(object sender, EventArgs e)
        {
            ManageMedicinesForm form = new ManageMedicinesForm(Program.DB);
            form.ShowDialog();
        }

        // فتح إدارة الشركات (للمتطلبات الإضافية)
        private void btnManageCompanies_Click_1(object sender, EventArgs e)
        {
            ManageCompaniesForm form = new ManageCompaniesForm(Program.DB);
            form.ShowDialog();
        }

        // فتح نقطة البيع (POS)
        private void btnPOS_Click_1(object sender, EventArgs e)
        {
            POSForm form = new POSForm(Program.DB);
            form.ShowDialog();
        }

        // فتح عرض الفواتير

        private void btnInvoices_Click_1(object sender, EventArgs e)
        {
            InvoicesForm form = new InvoicesForm(Program.DB);
            form.ShowDialog();
        }

        // فتح الأدوية منتهية الصلاحية
        private void btnExpiredMedicines_Click_1(object sender, EventArgs e)
        {
            ExpiredMedicinesForm form = new ExpiredMedicinesForm(Program.DB);
            form.ShowDialog();
        }

        // فتح فلترة الأدوية
        private void btnFilterMedicines_Click(object sender, EventArgs e)
        {
            FilterMedicinesForm form = new FilterMedicinesForm(Program.DB);
            form.ShowDialog();
        }

        // فتح تقارير المبيعات
        private void btnReports_Click_1(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm(Program.DB);
            form.ShowDialog();
        }

        // تسجيل خروج


        private void logoutButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل أنت متأكد من تسجيل الخروج؟", "تأكيد الخروج",
     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }


    }
}