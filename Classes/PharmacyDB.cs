using System;

namespace PharmacyManagementSystem
{
    public  class PharmacyDB
    {
        // مصفوفات التخزين (حجم ثابت 100 لكل منها)
        private Medicine[] medicines;
        private Company[] companies;
        private Invoice[] invoices;

        // عدادات لتتبع عدد العناصر الموجودة فعلياً
        private int medicineCount;
        private int companyCount;
        private int invoiceCount;

        private const int MAX_SIZE = 100;

        // ========== الباني (Constructor) ==========
        public PharmacyDB()
        {
            medicines = new Medicine[MAX_SIZE];
            companies = new Company[MAX_SIZE];
            invoices = new Invoice[MAX_SIZE];

            medicineCount = 0;
            companyCount = 0;
            invoiceCount = 0;

            LoadInitialData();  // إدخال البيانات الابتدائية
        }

        // ========== البيانات الابتدائية (Initial Data) ==========
        private void LoadInitialData()
        {
            // إضافة شركات ابتدائية
            companies[companyCount] = new Company(1, "شركة الحكمة", "دمشق");
            companyCount++;
            companies[companyCount] = new Company(2, "شركة جلوبال فارما", "حلب");
            companyCount++;
            companies[companyCount] = new Company(3, "شركة يوني فارما", "اللاذقية");
            companyCount++;

            // إضافة أدوية ابتدائية
            medicines[medicineCount] = new Medicine(1, "بانادول", "Paracetamol", "شركة الحكمة", 500, 100, DateTime.Now.AddMonths(6));
            medicineCount++;
            medicines[medicineCount] = new Medicine(2, "بروفين", "Ibuprofen", "شركة جلوبال فارما", 800, 50, DateTime.Now.AddMonths(3));
            medicineCount++;
            medicines[medicineCount] = new Medicine(3, "أموكسيسيلين", "Amoxicillin", "شركة الحكمة", 1500, 30, DateTime.Now.AddMonths(12));
            medicineCount++;
            medicines[medicineCount] = new Medicine(4, "فولتارين", "Diclofenac", "شركة يوني فارما", 1200, 75, DateTime.Now.AddMonths(-1));  // منتهي الصلاحية
            medicineCount++;
            medicines[medicineCount] = new Medicine(5, "زيناك", "Cefixime", "شركة جلوبال فارما", 2000, 20, DateTime.Now.AddMonths(8));
            medicineCount++;
        }

        // ========== 1. إدارة الأدوية (CRUD) ==========

        // الحصول على جميع الأدوية (كمصفوفة جديدة)
        public Medicine[] GetAllMedicines()
        {
            Medicine[] result = new Medicine[medicineCount];
            for (int i = 0; i < medicineCount; i++)
            {
                result[i] = medicines[i];
            }
            return result;
        }

        // الحصول على عدد الأدوية
        public int GetMedicineCount()
        {
            return medicineCount;
        }

        // البحث عن دواء بالرقم المميز
        public Medicine GetMedicineById(int id)
        {
            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].Id == id)
                {
                    return medicines[i];
                }
            }
            return null;
        }

        // إضافة دواء جديد
        public bool AddMedicine(Medicine m)
        {
            if (medicineCount >= MAX_SIZE)
            {
                return false;  // المصفوفة ممتلئة
            }

            medicines[medicineCount] = m;
            medicineCount++;
            return true;
        }

        // تعديل دواء
        public bool UpdateMedicine(Medicine m)
        {
            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].Id == m.Id)
                {
                    medicines[i] = m;
                    return true;
                }
            }
            return false;
        }

        // حذف دواء
        public bool DeleteMedicine(int id)
        {
            int indexToDelete = -1;

            // البحث عن الدواء المطلوب حذفه
            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].Id == id)
                {
                    indexToDelete = i;
                    break;
                }
            }

            if (indexToDelete == -1)
            {
                return false;  // لم يتم العثور عليه
            }

            // إزاحة العناصر لليمين (للحفاظ على الترتيب)
            for (int i = indexToDelete; i < medicineCount - 1; i++)
            {
                medicines[i] = medicines[i + 1];
            }

            medicineCount--;
            return true;
        }

        // ========== 2. الأدوية منتهية الصلاحية ==========

        // الحصول على الأدوية منتهية الصلاحية
        public Medicine[] GetExpiredMedicines()
        {
            Medicine[] expired = new Medicine[MAX_SIZE];
            int count = 0;

            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].ExpiryDate < DateTime.Now)
                {
                    expired[count] = medicines[i];
                    count++;
                }
            }

            // نسخ النتائج الفعلية فقط
            Medicine[] result = new Medicine[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = expired[i];
            }

            return result;
        }

        // إتلاف الأدوية منتهية الصلاحية
        public void DestroyExpiredMedicines()
        {
            Medicine[] newMedicines = new Medicine[MAX_SIZE];
            int newCount = 0;

            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].ExpiryDate >= DateTime.Now)
                {
                    newMedicines[newCount] = medicines[i];
                    newCount++;
                }
            }

            medicines = newMedicines;
            medicineCount = newCount;
        }

        // ========== 3. الفلترة (Filtering) ==========

        // فلترة حسب اسم الشركة
        public Medicine[] GetMedicinesByCompany(string company)
        {
            Medicine[] result = new Medicine[MAX_SIZE];
            int count = 0;

            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].Company == company)
                {
                    result[count] = medicines[i];
                    count++;
                }
            }

            Medicine[] final = new Medicine[count];
            for (int i = 0; i < count; i++)
            {
                final[i] = result[i];
            }

            return final;
        }

        // فلترة حسب السعر (من - إلى)
        public Medicine[] GetMedicinesByPriceRange(decimal from, decimal to)
        {
            Medicine[] result = new Medicine[MAX_SIZE];
            int count = 0;

            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].Price >= from && medicines[i].Price <= to)
                {
                    result[count] = medicines[i];
                    count++;
                }
            }

            Medicine[] final = new Medicine[count];
            for (int i = 0; i < count; i++)
            {
                final[i] = result[i];
            }

            return final;
        }

        // فلترة حسب تاريخ الصلاحية (من - إلى)
        public Medicine[] GetMedicinesByExpiryDateRange(DateTime from, DateTime to)
        {
            Medicine[] result = new Medicine[MAX_SIZE];
            int count = 0;

            for (int i = 0; i < medicineCount; i++)
            {
                if (medicines[i].ExpiryDate >= from && medicines[i].ExpiryDate <= to)
                {
                    result[count] = medicines[i];
                    count++;
                }
            }

            Medicine[] final = new Medicine[count];
            for (int i = 0; i < count; i++)
            {
                final[i] = result[i];
            }

            return final;
        }

        // ========== 4. إدارة الشركات (للمتطلبات الإضافية) ==========

        public Company[] GetAllCompanies()
        {
            Company[] result = new Company[companyCount];
            for (int i = 0; i < companyCount; i++)
            {
                result[i] = companies[i];
            }
            return result;
        }

        public int GetCompanyCount()
        {
            return companyCount;
        }

        public bool AddCompany(Company c)
        {
            if (companyCount >= MAX_SIZE)
            {
                return false;
            }

            companies[companyCount] = c;
            companyCount++;
            return true;
        }

        public bool UpdateCompany(Company c)
        {
            for (int i = 0; i < companyCount; i++)
            {
                if (companies[i].Id == c.Id)
                {
                    companies[i] = c;
                    return true;
                }
            }
            return false;
        }

        public bool DeleteCompany(int id)
        {
            int indexToDelete = -1;

            for (int i = 0; i < companyCount; i++)
            {
                if (companies[i].Id == id)
                {
                    indexToDelete = i;
                    break;
                }
            }

            if (indexToDelete == -1)
            {
                return false;
            }

            for (int i = indexToDelete; i < companyCount - 1; i++)
            {
                companies[i] = companies[i + 1];
            }

            companyCount--;
            return true;
        }

        // ========== 5. الفواتير والمبيعات ==========

        // بيع دواء واحد (للـ POS)
        public Invoice SellMedicine(int medicineId, int quantitySold)
        {
            Medicine medicine = GetMedicineById(medicineId);

            if (medicine == null)
            {
                return null;  // الدواء غير موجود
            }

            if (medicine.Quantity < quantitySold)
            {
                return null;  // الكمية غير متوفرة
            }

            // إنقاص الكمية من المخزون
            medicine.Quantity -= quantitySold;

            // إنشاء فاتورة جديدة
            Invoice invoice = new Invoice();
            InvoiceItem item = new InvoiceItem(medicineId, medicine.TradeName, quantitySold, medicine.Price);
            invoice.AddItem(item);

            // حفظ الفاتورة
            if (invoiceCount < MAX_SIZE)
            {
                invoices[invoiceCount] = invoice;
                invoiceCount++;
            }

            return invoice;
        }
        // إضافة فاتورة
        public void AddInvoice(Invoice invoice)
        {
            if (invoiceCount < MAX_SIZE)
            {
                invoices[invoiceCount] = invoice;
                invoiceCount++;
            }
        }
        // الحصول على جميع الفواتير
        public Invoice[] GetAllInvoices()
        {
            Invoice[] result = new Invoice[invoiceCount];
            for (int i = 0; i < invoiceCount; i++)
            {
                result[i] = invoices[i];
            }
            return result;
        }

        public int GetInvoiceCount()
        {
            return invoiceCount;
        }

        // بيع عدة أدوية في فاتورة واحدة (لـ POS)
        public Invoice SellMultipleMedicines(int[] medicineIds, int[] quantities, int itemCountToSell)
        {
            Invoice invoice = new Invoice();

            for (int i = 0; i < itemCountToSell; i++)
            {
                int medicineId = medicineIds[i];
                int quantitySold = quantities[i];

                Medicine medicine = GetMedicineById(medicineId);

                if (medicine != null && medicine.Quantity >= quantitySold)
                {
                    medicine.Quantity -= quantitySold;
                    InvoiceItem item = new InvoiceItem(medicineId, medicine.TradeName, quantitySold, medicine.Price);
                    invoice.AddItem(item);
                }
            }

            if (invoice.ItemCount > 0)
            {
                if (invoiceCount < MAX_SIZE)
                {
                    invoices[invoiceCount] = invoice;
                    invoiceCount++;
                }
            }

            return invoice;
        }

        // ========== 6. التقارير (للمتطلبات الإضافية) ==========

        // الحصول على الفواتير حسب مجال زمني
        public Invoice[] GetInvoicesByDateRange(DateTime start, DateTime end)
        {
            Invoice[] result = new Invoice[MAX_SIZE];
            int count = 0;

            for (int i = 0; i < invoiceCount; i++)
            {
                if (invoices[i].Date >= start && invoices[i].Date <= end)
                {
                    result[count] = invoices[i];
                    count++;
                }
            }

            Invoice[] final = new Invoice[count];
            for (int i = 0; i < count; i++)
            {
                final[i] = result[i];
            }

            return final;
        }

        // حساب صافي الأرباح في مجال زمني
        public decimal GetNetProfit(DateTime start, DateTime end)
        {
            Invoice[] filtered = GetInvoicesByDateRange(start, end);
            decimal total = 0;

            for (int i = 0; i < filtered.Length; i++)
            {
                if (filtered[i] != null)
                {
                    total += filtered[i].TotalAmount;
                }
            }

            return total;
        }

        // الحصول على جميع أسماء الشركات (للمصفوفات)
        public string[] GetAllCompanyNames()
        {
            string[] names = new string[companyCount];
            for (int i = 0; i < companyCount; i++)
            {
                names[i] = companies[i].Name;
            }
            return names;
        }
    }
}