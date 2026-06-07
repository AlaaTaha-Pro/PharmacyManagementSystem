using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class InvoicesForm : Form
    {
        private PharmacyDB db;

        public InvoicesForm(PharmacyDB database)
        {
            InitializeComponent();
            db = database;
            LoadInvoicesToGrid();
        }

        private void LoadInvoicesToGrid()
        {
            Invoice[] invoices = db.GetAllInvoices();
            dgvInvoices.DataSource = null;
            dgvInvoices.DataSource = invoices;
        }



        private void btnViewDetails_Click_1(object sender, EventArgs e)
        {
            if (dgvInvoices.CurrentRow == null)
            {
                MessageBox.Show("الرجاء اختيار فاتورة أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int invoiceId = Convert.ToInt32(dgvInvoices.CurrentRow.Cells["Id"].Value);
            Invoice selectedInvoice = null;

            Invoice[] invoices = db.GetAllInvoices();
            for (int i = 0; i < invoices.Length; i++)
            {
                if (invoices[i] != null && invoices[i].Id == invoiceId)
                {
                    selectedInvoice = invoices[i];
                    break;
                }
            }

            if (selectedInvoice != null)
            {
                string details = "فاتورة رقم: " + selectedInvoice.Id + "\n";
                details += "التاريخ: " + selectedInvoice.Date.ToShortDateString() + "\n";
                details += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                details += "البيان\t\tالكمية\tالسعر\tالإجمالي\n";
                details += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";

                for (int i = 0; i < selectedInvoice.ItemCount; i++)
                {
                    InvoiceItem item = selectedInvoice.Items[i];
                    if (item != null)
                    {
                        details += item.MedicineName + "\t\t" + item.Quantity + "\t" + item.UnitPrice + "\t" + item.Total + "\n";
                    }
                }

                details += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                details += "الإجمالي الكلي: " + selectedInvoice.TotalAmount + " ل.س";

                MessageBox.Show(details, "تفاصيل الفاتورة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadInvoicesToGrid();

        }
    }
}