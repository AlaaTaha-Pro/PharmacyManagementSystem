using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class FilterMedicinesForm : Form
    {
        private PharmacyDB db;

        public FilterMedicinesForm(PharmacyDB database)
        {
            InitializeComponent();
            db = database;
            LoadFilterComboBox();
            HideAllFilters();
        }

        private void LoadFilterComboBox()
        {
            cmbFilterType.Items.Clear();
            cmbFilterType.Items.Add("الشركة المصنعة");
            cmbFilterType.Items.Add("السعر");
            cmbFilterType.Items.Add("تاريخ الصلاحية");
            cmbFilterType.SelectedIndex = 0;
        }

        private void HideAllFilters()
        {
            cmbCompany.Visible = false;
            numPriceFrom.Visible = false;
            numPriceTo.Visible = false;
            dtpExpiryFrom.Visible = false;
            dtpExpiryTo.Visible = false;
            btnFilter.Visible = false;
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideAllFilters();

            string selected = cmbFilterType.SelectedItem.ToString();

            if (selected == "الشركة المصنعة")
            {
                cmbCompany.Visible = true;
                LoadCompaniesToComboBox();
            }
            else if (selected == "السعر")
            {
                numPriceFrom.Visible = true;
                numPriceTo.Visible = true;
            }
            else if (selected == "تاريخ الصلاحية")
            {
                dtpExpiryFrom.Visible = true;
                dtpExpiryTo.Visible = true;
            }

            btnFilter.Visible = true;
        }

        private void LoadCompaniesToComboBox()
        {
            cmbCompany.Items.Clear();
            string[] companies = db.GetAllCompanyNames();

            for (int i = 0; i < companies.Length; i++)
            {
                cmbCompany.Items.Add(companies[i]);
            }

            if (cmbCompany.Items.Count > 0)
                cmbCompany.SelectedIndex = 0;
        }

        private void btnFilter_Click_1(object sender, EventArgs e)
        {
            string selected = cmbFilterType.SelectedItem.ToString();
            Medicine[] results = new Medicine[100];
            int resultCount = 0;

            if (selected == "الشركة المصنعة")
            {
                if (cmbCompany.SelectedIndex != -1)
                {
                    string company = cmbCompany.SelectedItem.ToString();
                    results = db.GetMedicinesByCompany(company);
                    resultCount = results.Length;
                }
            }
            else if (selected == "السعر")
            {
                decimal from = numPriceFrom.Value;
                decimal to = numPriceTo.Value;
                results = db.GetMedicinesByPriceRange(from, to);
                resultCount = results.Length;
            }
            else if (selected == "تاريخ الصلاحية")
            {
                DateTime from = dtpExpiryFrom.Value;
                DateTime to = dtpExpiryTo.Value;
                results = db.GetMedicinesByExpiryDateRange(from, to);
                resultCount = results.Length;
            }

            dgvFilterResults.DataSource = null;
            dgvFilterResults.DataSource = results;

            if (dgvFilterResults.Columns.Count > 0)
            {
                dgvFilterResults.Columns["Id"].HeaderText = "الرقم";
                dgvFilterResults.Columns["TradeName"].HeaderText = "الاسم التجاري";
                dgvFilterResults.Columns["ScientificName"].HeaderText = "الاسم العلمي";
                dgvFilterResults.Columns["Company"].HeaderText = "الشركة";
                dgvFilterResults.Columns["Price"].HeaderText = "السعر";
                dgvFilterResults.Columns["Quantity"].HeaderText = "الكمية";
                dgvFilterResults.Columns["ExpiryDate"].HeaderText = "تاريخ الانتهاء";
            }

            MessageBox.Show("تم العثور على " + resultCount + " أدوية", "نتيجة الفلترة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

      
    }
}