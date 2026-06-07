using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class ManageCompaniesForm : Form
    {
        private PharmacyDB db;

        public ManageCompaniesForm(PharmacyDB database)
        {
            InitializeComponent();
            db = database;
            LoadCompaniesToGrid();
        }

        private void LoadCompaniesToGrid()
        {
            Company[] companies = db.GetAllCompanies();
            dgvCompanies.DataSource = null;
            dgvCompanies.DataSource = companies;

            if (dgvCompanies.Columns.Count > 0)
            {
                dgvCompanies.Columns["Id"].HeaderText = "الرقم";
                dgvCompanies.Columns["Name"].HeaderText = "اسم الشركة";
                dgvCompanies.Columns["Address"].HeaderText = "العنوان";
            }
        }

        private void ClearFields()
        {
            txtCompanyId.Text = "";
            txtCompanyName.Text = "";
            txtAddress.Text = "";
            txtCompanyId.Focus();
        }
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "")
            {
                MessageBox.Show("الرجاء إدخال اسم الشركة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newId;
            Company[] allCompanies = db.GetAllCompanies();
            if (allCompanies.Length == 0)
                newId = 1;
            else
                newId = allCompanies[allCompanies.Length - 1].Id + 1;

            Company newCompany = new Company(newId, txtCompanyName.Text, txtAddress.Text);

            if (db.AddCompany(newCompany))
            {
                MessageBox.Show("تمت الإضافة بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCompaniesToGrid();
            }
            else
            {
                MessageBox.Show("حدث خطأ في الإضافة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (txtCompanyId.Text == "")
            {
                MessageBox.Show("الرجاء اختيار شركة من الجدول للتعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCompanyId.Text);
            Company existingCompany = null;

            Company[] companies = db.GetAllCompanies();
            for (int i = 0; i < companies.Length; i++)
            {
                if (companies[i].Id == id)
                {
                    existingCompany = companies[i];
                    break;
                }
            }

            if (existingCompany == null)
            {
                MessageBox.Show("الشركة غير موجودة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            existingCompany.Name = txtCompanyName.Text;
            existingCompany.Address = txtAddress.Text;

            if (db.UpdateCompany(existingCompany))
            {
                MessageBox.Show("تم التعديل بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCompaniesToGrid();
            }
            else
            {
                MessageBox.Show("حدث خطأ في التعديل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (txtCompanyId.Text == "")
            {
                MessageBox.Show("الرجاء اختيار شركة من الجدول للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCompanyId.Text);

            DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذه الشركة؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (db.DeleteCompany(id))
                {
                    MessageBox.Show("تم الحذف بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadCompaniesToGrid();
                }
                else
                {
                    MessageBox.Show("حدث خطأ في الحذف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();

        }

        private void dgvCompanies_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtCompanyId.Text = dgvCompanies.Rows[e.RowIndex].Cells["Id"].Value.ToString();
            txtCompanyName.Text = dgvCompanies.Rows[e.RowIndex].Cells["Name"].Value.ToString();
            txtAddress.Text = dgvCompanies.Rows[e.RowIndex].Cells["Address"].Value.ToString();
        }

        private void Refreshbtn_Click(object sender, EventArgs e)
        {
            LoadCompaniesToGrid();
        }


    }
}