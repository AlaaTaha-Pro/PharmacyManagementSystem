using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class ReportsForm : Form
    {
        private PharmacyDB db;

        public ReportsForm(PharmacyDB database)
        {
            InitializeComponent();
            db = database;
            //
            cmbReportType.Items.Clear();
            cmbReportType.Items.Add("الكميات المباعة لكل دواء");
            cmbReportType.Items.Add("عدد الأدوية المباعة لكل شركة");
            cmbReportType.SelectedIndex = 0;  // اختر العنصر الأول افتراضياً
        }
        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = dtpEndDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أصغر من تاريخ النهاية", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // تأكد من اختيار نوع تقرير
            if (cmbReportType.SelectedItem == null)
            {
                MessageBox.Show("الرجاء اختيار نوع التقرير", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedType = cmbReportType.SelectedItem.ToString();

            if (selectedType == "الكميات المباعة لكل دواء")
            {
                GenerateSalesByMedicineReport(startDate, endDate);
            }
            else if (selectedType == "عدد الأدوية المباعة لكل شركة")
            {
                GenerateSalesByCompanyReport(startDate, endDate);
            }
        }

        private void GenerateSalesByMedicineReport(DateTime startDate, DateTime endDate)
        {
            Invoice[] invoices = db.GetInvoicesByDateRange(startDate, endDate);

            string[] medicineNames = new string[100];
            int[] quantities = new int[100];
            int itemCount = 0;

            for (int i = 0; i < invoices.Length; i++)
            {
                if (invoices[i] != null)
                {
                    InvoiceItem[] items = invoices[i].Items;
                    for (int j = 0; j < invoices[i].ItemCount; j++)
                    {
                        if (items[j] != null)
                        {
                            bool found = false;
                            for (int k = 0; k < itemCount; k++)
                            {
                                if (medicineNames[k] == items[j].MedicineName)
                                {
                                    quantities[k] += items[j].Quantity;
                                    found = true;
                                    break;
                                }
                            }
                            if (!found)
                            {
                                medicineNames[itemCount] = items[j].MedicineName;
                                quantities[itemCount] = items[j].Quantity;
                                itemCount++;
                            }
                        }
                    }
                }
            }

            dgvReport.DataSource = null;
            dgvReport.Rows.Clear();

            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("MedicineName", "اسم الدواء");
            dgvReport.Columns.Add("Quantity", "الكمية المباعة");

            for (int i = 0; i < itemCount; i++)
            {
                dgvReport.Rows.Add(medicineNames[i], quantities[i]);
            }

            decimal netProfit = db.GetNetProfit(startDate, endDate);
            lblNetProfit.Text = netProfit.ToString();

            SortResults();
        }

        private void GenerateSalesByCompanyReport(DateTime startDate, DateTime endDate)
        {
            Invoice[] invoices = db.GetInvoicesByDateRange(startDate, endDate);
            string[] companies = db.GetAllCompanyNames();
            int[] quantities = new int[companies.Length];

            for (int i = 0; i < invoices.Length; i++)
            {
                if (invoices[i] != null)
                {
                    InvoiceItem[] items = invoices[i].Items;
                    for (int j = 0; j < invoices[i].ItemCount; j++)
                    {
                        if (items[j] != null)
                        {
                            Medicine medicine = db.GetMedicineById(items[j].MedicineId);
                            if (medicine != null)
                            {
                                for (int k = 0; k < companies.Length; k++)
                                {
                                    if (companies[k] == medicine.Company)
                                    {
                                        quantities[k] += items[j].Quantity;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            dgvReport.DataSource = null;
            dgvReport.Rows.Clear();

            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("CompanyName", "اسم الشركة");
            dgvReport.Columns.Add("Quantity", "عدد الأدوية المباعة");

            for (int i = 0; i < companies.Length; i++)
            {
                dgvReport.Rows.Add(companies[i], quantities[i]);
            }

            decimal netProfit = db.GetNetProfit(startDate, endDate);
            lblNetProfit.Text = netProfit.ToString();

            SortResults();
        }

        private void SortResults()
        {
            if (dgvReport.Rows.Count == 0) return;

            int rowCount = dgvReport.Rows.Count;
            object[] values1 = new object[rowCount];
            object[] values2 = new object[rowCount];

            for (int i = 0; i < rowCount; i++)
            {
                values1[i] = dgvReport.Rows[i].Cells[0].Value;
                values2[i] = dgvReport.Rows[i].Cells[1].Value;
            }

            for (int i = 0; i < rowCount - 1; i++)
            {
                for (int j = i + 1; j < rowCount; j++)
                {
                    bool swap = false;

                    if (rbAscending.Checked)
                    {
                        if (Convert.ToInt32(values2[i]) > Convert.ToInt32(values2[j]))
                            swap = true;
                    }
                    else if (rbDescending.Checked)
                    {
                        if (Convert.ToInt32(values2[i]) < Convert.ToInt32(values2[j]))
                            swap = true;
                    }

                    if (swap)
                    {
                        object temp1 = values1[i];
                        object temp2 = values2[i];
                        values1[i] = values1[j];
                        values2[i] = values2[j];
                        values1[j] = temp1;
                        values2[j] = temp2;
                    }
                }
            }

            dgvReport.Rows.Clear();
            for (int i = 0; i < rowCount; i++)
            {
                dgvReport.Rows.Add(values1[i], values2[i]);
            }
        }

        private void rbAscending_CheckedChanged(object sender, EventArgs e)
        {
            SortResults();
        }

        private void rbDescending_CheckedChanged(object sender, EventArgs e)
        {
            SortResults();
        }

 
    }
}