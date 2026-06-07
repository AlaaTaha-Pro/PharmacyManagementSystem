using System;

namespace PharmacyManagementSystem
{
    public class Medicine
    {
        // صفات (Attributes)
        private int id;
        private string tradeName;
        private string scientificName;
        private string company;
        private decimal price;
        private int quantity;
        private DateTime expiryDate;

        // خصائص (Properties)
        public int Id
        {
            set { id = value; }
            get { return id; }
        }

        public string TradeName
        {
            set { tradeName = value; }
            get { return tradeName; }
        }

        public string ScientificName
        {
            set { scientificName = value; }
            get { return scientificName; }
        }

        public string Company
        {
            set { company = value; }
            get { return company; }
        }

        public decimal Price
        {
            set { price = value; }
            get { return price; }
        }

        public int Quantity
        {
            set { quantity = value; }
            get { return quantity; }
        }

        public DateTime ExpiryDate
        {
            set { expiryDate = value; }
            get { return expiryDate; }
        }

        // الباني الافتراضي (Default Constructor)
        public Medicine()
        {
            id = 0;
            tradeName = "";
            scientificName = "";
            company = "";
            price = 0;
            quantity = 0;
            expiryDate = DateTime.Now;
        }

        // الباني ببارامترات (Parameterized Constructor)
        public Medicine(int id, string tradeName, string scientificName, string company,
                        decimal price, int quantity, DateTime expiryDate)
        {
            this.id = id;
            this.tradeName = tradeName;
            this.scientificName = scientificName;
            this.company = company;
            this.price = price;
            this.quantity = quantity;
            this.expiryDate = expiryDate;
        }

        // دالة لعرض الدواء (اختياري)
        public string GetMedicineInfo()
        {
            return id + " - " + tradeName + " - " + company + " - " + price + " ل.س - الكمية: " + quantity;
        }
    }
}