namespace PharmacyManagementSystem
{
    partial class FilterMedicinesForm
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
            this.cmbCompany = new System.Windows.Forms.ComboBox();
            this.numPriceFrom = new System.Windows.Forms.NumericUpDown();
            this.numPriceTo = new System.Windows.Forms.NumericUpDown();
            this.dtpExpiryFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpExpiryTo = new System.Windows.Forms.DateTimePicker();
            this.btnFilter = new System.Windows.Forms.Button();
            this.dgvFilterResults = new System.Windows.Forms.DataGridView();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilterResults)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbCompany
            // 
            this.cmbCompany.FormattingEnabled = true;
            this.cmbCompany.Location = new System.Drawing.Point(464, 120);
            this.cmbCompany.Name = "cmbCompany";
            this.cmbCompany.Size = new System.Drawing.Size(168, 24);
            this.cmbCompany.TabIndex = 0;
            // 
            // numPriceFrom
            // 
            this.numPriceFrom.Location = new System.Drawing.Point(81, 126);
            this.numPriceFrom.Name = "numPriceFrom";
            this.numPriceFrom.Size = new System.Drawing.Size(120, 24);
            this.numPriceFrom.TabIndex = 1;
            // 
            // numPriceTo
            // 
            this.numPriceTo.Location = new System.Drawing.Point(81, 166);
            this.numPriceTo.Name = "numPriceTo";
            this.numPriceTo.Size = new System.Drawing.Size(120, 24);
            this.numPriceTo.TabIndex = 1;
            // 
            // dtpExpiryFrom
            // 
            this.dtpExpiryFrom.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpExpiryFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiryFrom.Location = new System.Drawing.Point(331, 211);
            this.dtpExpiryFrom.Name = "dtpExpiryFrom";
            this.dtpExpiryFrom.Size = new System.Drawing.Size(162, 32);
            this.dtpExpiryFrom.TabIndex = 2;
            // 
            // dtpExpiryTo
            // 
            this.dtpExpiryTo.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpExpiryTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiryTo.Location = new System.Drawing.Point(331, 248);
            this.dtpExpiryTo.Name = "dtpExpiryTo";
            this.dtpExpiryTo.Size = new System.Drawing.Size(162, 32);
            this.dtpExpiryTo.TabIndex = 2;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(529, 248);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(133, 34);
            this.btnFilter.TabIndex = 3;
            this.btnFilter.Text = "فلترة ";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click_1);
            // 
            // dgvFilterResults
            // 
            this.dgvFilterResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFilterResults.Location = new System.Drawing.Point(62, 288);
            this.dgvFilterResults.Name = "dgvFilterResults";
            this.dgvFilterResults.RowHeadersWidth = 51;
            this.dgvFilterResults.RowTemplate.Height = 26;
            this.dgvFilterResults.Size = new System.Drawing.Size(620, 150);
            this.dgvFilterResults.TabIndex = 4;
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.FormattingEnabled = true;
            this.cmbFilterType.Location = new System.Drawing.Point(331, 76);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(168, 24);
            this.cmbFilterType.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Gold;
            this.label8.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(286, 18);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(207, 40);
            this.label8.TabIndex = 25;
            this.label8.Text = "فلترة الأدوية";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(144, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 24);
            this.label1.TabIndex = 26;
            this.label1.Text = "تاريخ الصلاحية من";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(209, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 24);
            this.label2.TabIndex = 26;
            this.label2.Text = "نوع الفلترة:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(280, 254);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 24);
            this.label3.TabIndex = 26;
            this.label3.Text = "إلى";
            this.label3.Click += new System.EventHandler(this.label2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(327, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(165, 24);
            this.label4.TabIndex = 26;
            this.label4.Text = "الشركة المصنعة";
            this.label4.Click += new System.EventHandler(this.label2_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(58, 85);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 24);
            this.label5.TabIndex = 26;
            this.label5.Text = "السعر";
            this.label5.Click += new System.EventHandler(this.label2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(30, 166);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 24);
            this.label6.TabIndex = 26;
            this.label6.Text = "إلى";
            this.label6.Click += new System.EventHandler(this.label2_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(30, 126);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 24);
            this.label7.TabIndex = 26;
            this.label7.Text = "من";
            this.label7.Click += new System.EventHandler(this.label2_Click);
            // 
            // FilterMedicinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dgvFilterResults);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.dtpExpiryTo);
            this.Controls.Add(this.dtpExpiryFrom);
            this.Controls.Add(this.numPriceTo);
            this.Controls.Add(this.numPriceFrom);
            this.Controls.Add(this.cmbFilterType);
            this.Controls.Add(this.cmbCompany);
            this.Name = "FilterMedicinesForm";
            this.Text = "FilterMedicinesForm";
            ((System.ComponentModel.ISupportInitialize)(this.numPriceFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilterResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbCompany;
        private System.Windows.Forms.NumericUpDown numPriceFrom;
        private System.Windows.Forms.NumericUpDown numPriceTo;
        private System.Windows.Forms.DateTimePicker dtpExpiryFrom;
        private System.Windows.Forms.DateTimePicker dtpExpiryTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.DataGridView dgvFilterResults;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}