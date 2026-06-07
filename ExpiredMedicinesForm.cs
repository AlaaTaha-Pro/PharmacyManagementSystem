using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class ExpiredMedicinesForm : Form
    {
        private PharmacyDB db;

        public ExpiredMedicinesForm(PharmacyDB database)
        {
            InitializeComponent();
            db = database;
            LoadExpiredMedicines();
        }

        private void LoadExpiredMedicines()
        {
            Medicine[] expired = db.GetExpiredMedicines();
            dgvExpiredMedicines.DataSource = null;
            dgvExpiredMedicines.DataSource = expired;

            if (dgvExpiredMedicines.Columns.Count > 0)
            {
                dgvExpiredMedicines.Columns["Id"].HeaderText = "الرقم";
                dgvExpiredMedicines.Columns["TradeName"].HeaderText = "الاسم التجاري";
                dgvExpiredMedicines.Columns["ScientificName"].HeaderText = "الاسم العلمي";
                dgvExpiredMedicines.Columns["Company"].HeaderText = "الشركة";
                dgvExpiredMedicines.Columns["Price"].HeaderText = "السعر";
                dgvExpiredMedicines.Columns["Quantity"].HeaderText = "الكمية";
                dgvExpiredMedicines.Columns["ExpiryDate"].HeaderText = "تاريخ الانتهاء";
            }
        }

        private void btnDestroy_Click_1(object sender, EventArgs e)
        {
            if (dgvExpiredMedicines.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد أدوية منتهية الصلاحية للإتلاف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("هل أنت متأكد من إتلاف جميع الأدوية منتهية الصلاحية؟", "تأكيد الإتلاف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                db.DestroyExpiredMedicines();
                MessageBox.Show("تم إتلاف الأدوية منتهية الصلاحية", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadExpiredMedicines();
            }
        }


        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadExpiredMedicines();
        }


    }
}