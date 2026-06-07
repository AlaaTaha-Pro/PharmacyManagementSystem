using System;

namespace PharmacyManagementSystem
{
    public class Company
    {
        // صفات
        private int id;
        private string name;
        private string address;

        // خصائص
        public int Id
        {
            set { id = value; }
            get { return id; }
        }

        public string Name
        {
            set { name = value; }
            get { return name; }
        }

        public string Address
        {
            set { address = value; }
            get { return address; }
        }

        // باني افتراضي
        public Company()
        {
            id = 0;
            name = "";
            address = "";
        }

        // باني ببارامترات
        public Company(int id, string name, string address)
        {
            this.id = id;
            this.name = name;
            this.address = address;
        }

        // دالة عرض
        public string GetCompanyInfo()
        {
            return id + " - " + name + " - " + address;
        }
    }
}