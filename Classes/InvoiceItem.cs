using System;

namespace PharmacyManagementSystem
{
    public class InvoiceItem
    {
        private int medicineId;
        private string medicineName;
        private int quantity;
        private decimal unitPrice;
        private decimal total;

        // خصائص
        public int MedicineId
        {
            set { medicineId = value; }
            get { return medicineId; }
        }

        public string MedicineName
        {
            set { medicineName = value; }
            get { return medicineName; }
        }

        public int Quantity
        {
            set { quantity = value; }
            get { return quantity; }
        }

        public decimal UnitPrice
        {
            set { unitPrice = value; }
            get { return unitPrice; }
        }

        public decimal Total
        {
            set { total = value; }
            get { return total; }
        }

        // باني افتراضي
        public InvoiceItem()
        {
            medicineId = 0;
            medicineName = "";
            quantity = 0;
            unitPrice = 0;
            total = 0;
        }

        // باني ببارامترات
        public InvoiceItem(int medicineId, string medicineName, int quantity, decimal unitPrice)
        {
            this.medicineId = medicineId;
            this.medicineName = medicineName;
            this.quantity = quantity;
            this.unitPrice = unitPrice;
            this.total = quantity * unitPrice;
        }
    }
}