using System;

namespace PharmacyManagementSystem
{
    public class Invoice
    {
        private static int nextId = 1;  // عداد تلقائي للأرقام
        private int id;
        private DateTime date;
        private InvoiceItem[] items;
        private int itemCount;
        private decimal totalAmount;
        private const int MAX_ITEMS = 20;  // حد أقصى 20 عنصر في الفاتورة

        // خصائص
        public int Id
        {
            get { return id; }
        }

        public DateTime Date
        {
            get { return date; }
        }

        public InvoiceItem[] Items
        {
            get { return items; }
        }

        public int ItemCount
        {
            get { return itemCount; }
        }

        public decimal TotalAmount
        {
            get { return totalAmount; }
        }

        // باني
        public Invoice()
        {
            id = nextId;
            nextId++;
            date = DateTime.Now;
            items = new InvoiceItem[MAX_ITEMS];
            itemCount = 0;
            totalAmount = 0;
        }

        // دالة إضافة عنصر إلى الفاتورة
        public bool AddItem(InvoiceItem item)
        {
            if (itemCount >= MAX_ITEMS)
            {
                return false;
            }

            items[itemCount] = item;
            itemCount++;
            totalAmount += item.Total;
            return true;
        }

        // دالة لعرض الفاتورة
        public string GetInvoiceInfo()
        {
            return "فاتورة رقم: " + id + " - التاريخ: " + date.ToShortDateString() + " - المجموع: " + totalAmount + " ل.س";
        }
    }
}