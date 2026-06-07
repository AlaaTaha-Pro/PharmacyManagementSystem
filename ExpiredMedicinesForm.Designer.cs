namespace PharmacyManagementSystem
{
    partial class ExpiredMedicinesForm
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
            this.dgvExpiredMedicines = new System.Windows.Forms.DataGridView();
            this.btnDestroy = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpiredMedicines)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvExpiredMedicines
            // 
            this.dgvExpiredMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpiredMedicines.Location = new System.Drawing.Point(12, 70);
            this.dgvExpiredMedicines.Name = "dgvExpiredMedicines";
            this.dgvExpiredMedicines.RowHeadersWidth = 51;
            this.dgvExpiredMedicines.RowTemplate.Height = 26;
            this.dgvExpiredMedicines.Size = new System.Drawing.Size(776, 234);
            this.dgvExpiredMedicines.TabIndex = 0;
            // 
            // btnDestroy
            // 
            this.btnDestroy.Location = new System.Drawing.Point(315, 337);
            this.btnDestroy.Name = "btnDestroy";
            this.btnDestroy.Size = new System.Drawing.Size(176, 42);
            this.btnDestroy.TabIndex = 1;
            this.btnDestroy.Text = "إتلاف الأدوية";
            this.btnDestroy.UseVisualStyleBackColor = true;
            this.btnDestroy.Click += new System.EventHandler(this.btnDestroy_Click_1);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(515, 337);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(176, 42);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click_1);
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.AutoSize = true;
            this.chkSelectAll.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSelectAll.Location = new System.Drawing.Point(103, 347);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(136, 32);
            this.chkSelectAll.TabIndex = 2;
            this.chkSelectAll.Text = "تحديد الكل";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Gold;
            this.label8.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(214, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(353, 40);
            this.label8.TabIndex = 24;
            this.label8.Text = "أدوية منتهية الصلاحية";
            // 
            // ExpiredMedicinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.chkSelectAll);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDestroy);
            this.Controls.Add(this.dgvExpiredMedicines);
            this.Name = "ExpiredMedicinesForm";
            this.Text = "ExpiredMedicinesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpiredMedicines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvExpiredMedicines;
        private System.Windows.Forms.Button btnDestroy;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.Label label8;
    }
}