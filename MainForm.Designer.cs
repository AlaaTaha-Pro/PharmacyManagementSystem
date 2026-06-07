namespace PharmacyManagementSystem
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnManageMedicines = new System.Windows.Forms.Button();
            this.btnManageCompanies = new System.Windows.Forms.Button();
            this.btnPOS = new System.Windows.Forms.Button();
            this.btnExpiredMedicines = new System.Windows.Forms.Button();
            this.btnInvoices = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnFilterMedicines = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnManageMedicines
            // 
            this.btnManageMedicines.BackColor = System.Drawing.Color.LimeGreen;
            this.btnManageMedicines.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageMedicines.Location = new System.Drawing.Point(256, 163);
            this.btnManageMedicines.Name = "btnManageMedicines";
            this.btnManageMedicines.Size = new System.Drawing.Size(184, 61);
            this.btnManageMedicines.TabIndex = 0;
            this.btnManageMedicines.Text = "إدارة الأدوية";
            this.btnManageMedicines.UseVisualStyleBackColor = false;
            this.btnManageMedicines.Click += new System.EventHandler(this.btnManageMedicines_Click_1);
            // 
            // btnManageCompanies
            // 
            this.btnManageCompanies.BackColor = System.Drawing.Color.LimeGreen;
            this.btnManageCompanies.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageCompanies.Location = new System.Drawing.Point(473, 163);
            this.btnManageCompanies.Name = "btnManageCompanies";
            this.btnManageCompanies.Size = new System.Drawing.Size(184, 61);
            this.btnManageCompanies.TabIndex = 0;
            this.btnManageCompanies.Text = "إدارة الشركات";
            this.btnManageCompanies.UseVisualStyleBackColor = false;
            this.btnManageCompanies.Click += new System.EventHandler(this.btnManageCompanies_Click_1);
            // 
            // btnPOS
            // 
            this.btnPOS.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnPOS.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPOS.Location = new System.Drawing.Point(472, 297);
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Size = new System.Drawing.Size(184, 61);
            this.btnPOS.TabIndex = 0;
            this.btnPOS.Text = "نقطة البيع";
            this.btnPOS.UseVisualStyleBackColor = false;
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click_1);
            // 
            // btnExpiredMedicines
            // 
            this.btnExpiredMedicines.BackColor = System.Drawing.Color.Crimson;
            this.btnExpiredMedicines.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExpiredMedicines.Location = new System.Drawing.Point(329, 364);
            this.btnExpiredMedicines.Name = "btnExpiredMedicines";
            this.btnExpiredMedicines.Size = new System.Drawing.Size(271, 61);
            this.btnExpiredMedicines.TabIndex = 0;
            this.btnExpiredMedicines.Text = "الأدوية منتهية الصلاحية";
            this.btnExpiredMedicines.UseVisualStyleBackColor = false;
            this.btnExpiredMedicines.Click += new System.EventHandler(this.btnExpiredMedicines_Click_1);
            // 
            // btnInvoices
            // 
            this.btnInvoices.BackColor = System.Drawing.Color.Yellow;
            this.btnInvoices.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInvoices.Location = new System.Drawing.Point(256, 230);
            this.btnInvoices.Name = "btnInvoices";
            this.btnInvoices.Size = new System.Drawing.Size(185, 61);
            this.btnInvoices.TabIndex = 0;
            this.btnInvoices.Text = "عرض الفواتير";
            this.btnInvoices.UseVisualStyleBackColor = false;
            this.btnInvoices.Click += new System.EventHandler(this.btnInvoices_Click_1);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.Yellow;
            this.btnReports.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.Location = new System.Drawing.Point(472, 230);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(185, 61);
            this.btnReports.TabIndex = 0;
            this.btnReports.Text = "تقارير المبيعات";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click_1);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Gold;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(263, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(379, 48);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "نظام إدارة الصيدلية";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Wheat;
            this.lblWelcome.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.Location = new System.Drawing.Point(309, 86);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(274, 28);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "مرحباً، [اسم المستخدم]";
            // 
            // btnFilterMedicines
            // 
            this.btnFilterMedicines.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnFilterMedicines.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilterMedicines.Location = new System.Drawing.Point(257, 297);
            this.btnFilterMedicines.Name = "btnFilterMedicines";
            this.btnFilterMedicines.Size = new System.Drawing.Size(184, 61);
            this.btnFilterMedicines.TabIndex = 0;
            this.btnFilterMedicines.Text = "فلترة الأدوية";
            this.btnFilterMedicines.UseVisualStyleBackColor = false;
            this.btnFilterMedicines.Click += new System.EventHandler(this.btnFilterMedicines_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.BackColor = System.Drawing.Color.Red;
            this.logoutButton.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoutButton.Location = new System.Drawing.Point(12, 448);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(153, 44);
            this.logoutButton.TabIndex = 0;
            this.logoutButton.Text = "تسجيل خروج";
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(871, 515);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnInvoices);
            this.Controls.Add(this.btnFilterMedicines);
            this.Controls.Add(this.btnPOS);
            this.Controls.Add(this.logoutButton);
            this.Controls.Add(this.btnExpiredMedicines);
            this.Controls.Add(this.btnManageCompanies);
            this.Controls.Add(this.btnManageMedicines);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnManageMedicines;
        private System.Windows.Forms.Button btnManageCompanies;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnExpiredMedicines;
        private System.Windows.Forms.Button btnInvoices;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnFilterMedicines;
        private System.Windows.Forms.Button logoutButton;
    }
}

