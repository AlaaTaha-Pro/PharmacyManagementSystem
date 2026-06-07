using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class POSForm : Form
    {
        private PharmacyDB db;

        public POSForm(PharmacyDB database)
        {
            InitializeComponent();
            db = database;
            LoadMedicinesToComboBox();

            // تعيين القيم الافتراضية
            numQuantity.Minimum = 1;
            numQuantity.Value = 1;
            lblTotal.Text = "0";
        }

        // تحميل الأدوية إلى ComboBox
        private void LoadMedicinesToComboBox()
        {
            Medicine[] medicines = db.GetAllMedicines();
            cmbMedicine.Items.Clear();

            for (int i = 0; i < medicines.Length; i++)
            {
                if (medicines[i].Quantity > 0)  // فقط الأدوية المتوفرة
                {
                    cmbMedicine.Items.Add(medicines[i].TradeName + " - " + medicines[i].Price + " ل.س");
                }
            }

            if (cmbMedicine.Items.Count > 0)
            {
                cmbMedicine.SelectedIndex = 0;
                CalculateTotal();  // حساب السعر تلقائياً
            }
        }

        // حساب السعر الإجمالي
        private void CalculateTotal()
        {
            if (cmbMedicine.SelectedIndex == -1)
            {
                lblTotal.Text = "0";
                return;
            }

            string selected = cmbMedicine.SelectedItem.ToString();
            string medicineName = selected.Split('-')[0].Trim();
            int quantity = (int)numQuantity.Value;

            Medicine[] medicines = db.GetAllMedicines();
            for (int i = 0; i < medicines.Length; i++)
            {
                if (medicines[i].TradeName == medicineName)
                {
                    decimal total = medicines[i].Price * quantity;
                    lblTotal.Text = total.ToString();
                    break;
                }
            }
        }

        // عند تغيير الدواء
        private void cmbMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // عند تغيير الكمية
        private void numQuantity_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // زر حساب
        private void btnCalculate_Click_1(object sender, EventArgs e)
        {
            CalculateTotal();
            MessageBox.Show("تم حساب السعر الإجمالي", "حساب", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // زر شراء
        private void btnSell_Click_1(object sender, EventArgs e)
        {
            if (cmbMedicine.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار دواء", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = cmbMedicine.SelectedItem.ToString();
            string medicineName = selected.Split('-')[0].Trim();
            int quantity = (int)numQuantity.Value;

            // البحث عن الدواء
            Medicine[] medicines = db.GetAllMedicines();
            Medicine selectedMedicine = null;
            int medicineIndex = -1;

            for (int i = 0; i < medicines.Length; i++)
            {
                if (medicines[i].TradeName == medicineName)
                {
                    selectedMedicine = medicines[i];
                    medicineIndex = i;
                    break;
                }
            }

            if (selectedMedicine == null)
            {
                MessageBox.Show("الدواء غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectedMedicine.Quantity < quantity)
            {
                MessageBox.Show("الكمية غير متوفرة\nالمتوفر: " + selectedMedicine.Quantity, "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // تأكيد عملية الشراء
            DialogResult result = MessageBox.Show("تأكيد شراء " + quantity + " من " + selectedMedicine.TradeName +
                "\nالسعر الإجمالي: " + (selectedMedicine.Price * quantity) + " ل.س",
                "تأكيد الشراء", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // إنقاص الكمية من المخزون
                selectedMedicine.Quantity -= quantity;

                // إنشاء فاتورة
                Invoice invoice = new Invoice();
                InvoiceItem item = new InvoiceItem(selectedMedicine.Id, selectedMedicine.TradeName, quantity, selectedMedicine.Price);
                invoice.AddItem(item);
                db.AddInvoice(invoice);

                MessageBox.Show("تمت عملية الشراء بنجاح\n\nرقم الفاتورة: " + invoice.Id +
                    "\nالتاريخ: " + invoice.Date.ToShortDateString() +
                    "\nالإجمالي: " + invoice.TotalAmount + " ل.س",
                    "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // تحديث الواجهة
                LoadMedicinesToComboBox();
                numQuantity.Value = 1;
                lblTotal.Text = "0";
            }
        }
      




    }
}