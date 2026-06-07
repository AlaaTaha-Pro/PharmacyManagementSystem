using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class ManageMedicinesForm : Form
    {
        private PharmacyDB db;

        public ManageMedicinesForm(PharmacyDB database)
        {
            InitializeComponent();
            db = database;
            LoadMedicinesToGrid();
        }

        private void LoadMedicinesToGrid()
        {
            Medicine[] medicines = db.GetAllMedicines();
            dgvMedicines.DataSource = null;
            dgvMedicines.DataSource = medicines;

            if (dgvMedicines.Columns.Count > 0)
            {
                dgvMedicines.Columns["Id"].HeaderText = "الرقم";
                dgvMedicines.Columns["TradeName"].HeaderText = "الاسم التجاري";
                dgvMedicines.Columns["ScientificName"].HeaderText = "الاسم العلمي";
                dgvMedicines.Columns["Company"].HeaderText = "الشركة المصنعة";
                dgvMedicines.Columns["Price"].HeaderText = "السعر";
                dgvMedicines.Columns["Quantity"].HeaderText = "الكمية";
                dgvMedicines.Columns["ExpiryDate"].HeaderText = "تاريخ الانتهاء";
            }
        }

        private void ClearFields()
        {
            txtId.Text = "";
            txtTradeName.Text = "";
            txtScientificName.Text = "";
            txtCompany.Text = "";
            numPrice.Value = 0;
            txtQuantity.Text = "0";
            dtpExpiryDate.Value = DateTime.Now;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (txtTradeName.Text == "" || txtScientificName.Text == "" || txtCompany.Text == "")
            {
                MessageBox.Show("الرجاء إدخال جميع البيانات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity))
            {
                MessageBox.Show("الرجاء إدخال كمية صحيحة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Medicine[] allMedicines = db.GetAllMedicines();
            int newId = allMedicines.Length == 0 ? 1 : allMedicines[allMedicines.Length - 1].Id + 1;

            Medicine newMedicine = new Medicine(newId, txtTradeName.Text, txtScientificName.Text, txtCompany.Text,
                numPrice.Value, quantity, dtpExpiryDate.Value);

            if (db.AddMedicine(newMedicine))
            {
                MessageBox.Show("تمت الإضافة بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadMedicinesToGrid();
            }
            else
            {
                MessageBox.Show("حدث خطأ في الإضافة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("الرجاء اختيار دواء من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity))
            {
                MessageBox.Show("الرجاء إدخال كمية صحيحة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            Medicine medicine = db.GetMedicineById(id);

            if (medicine != null)
            {
                medicine.TradeName = txtTradeName.Text;
                medicine.ScientificName = txtScientificName.Text;
                medicine.Company = txtCompany.Text;
                medicine.Price = numPrice.Value;
                medicine.Quantity = quantity;
                medicine.ExpiryDate = dtpExpiryDate.Value;

                db.UpdateMedicine(medicine);
                MessageBox.Show("تم التعديل بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadMedicinesToGrid();
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("الرجاء اختيار دواء من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذا الدواء؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteMedicine(int.Parse(txtId.Text));
                MessageBox.Show("تم الحذف بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadMedicinesToGrid();
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadMedicinesToGrid();
        }

        private void btnLoadSelected_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null)
            {
                MessageBox.Show("الرجاء تحديد صف من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvMedicines.CurrentRow;

            txtId.Text = row.Cells["Id"].Value.ToString();
            txtTradeName.Text = row.Cells["TradeName"].Value.ToString();
            txtScientificName.Text = row.Cells["ScientificName"].Value.ToString();
            txtCompany.Text = row.Cells["Company"].Value.ToString();
            numPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
            dtpExpiryDate.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
        }
    }
}