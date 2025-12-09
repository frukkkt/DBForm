namespace DBForm
{
    partial class Cars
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Cars));
            this.textBoxFinder = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonChangeRow = new System.Windows.Forms.Button();
            this.buttonDeleteRow = new System.Windows.Forms.Button();
            this.buttonAddRow = new System.Windows.Forms.Button();
            this.buttonUpgdate = new System.Windows.Forms.Button();
            this.textBoxLicense = new System.Windows.Forms.TextBox();
            this.textBoxVIN = new System.Windows.Forms.TextBox();
            this.textBoxYear = new System.Windows.Forms.TextBox();
            this.textBoxModel = new System.Windows.Forms.TextBox();
            this.textBoxBrand = new System.Windows.Forms.TextBox();
            this.textBoxID = new System.Windows.Forms.TextBox();
            this.dataGridView_Cars = new System.Windows.Forms.DataGridView();
            this.textBoxStatus = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Cars)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxFinder
            // 
            this.textBoxFinder.Location = new System.Drawing.Point(816, 78);
            this.textBoxFinder.Name = "textBoxFinder";
            this.textBoxFinder.Size = new System.Drawing.Size(167, 22);
            this.textBoxFinder.TabIndex = 25;
            this.textBoxFinder.TextChanged += new System.EventHandler(this.textBoxFinder_TextChanged);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(637, 479);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(173, 23);
            this.buttonSave.TabIndex = 24;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonChangeRow
            // 
            this.buttonChangeRow.Location = new System.Drawing.Point(637, 450);
            this.buttonChangeRow.Name = "buttonChangeRow";
            this.buttonChangeRow.Size = new System.Drawing.Size(173, 23);
            this.buttonChangeRow.TabIndex = 23;
            this.buttonChangeRow.Text = "Изменить";
            this.buttonChangeRow.UseVisualStyleBackColor = true;
            this.buttonChangeRow.Click += new System.EventHandler(this.buttonChangeRow_Click);
            // 
            // buttonDeleteRow
            // 
            this.buttonDeleteRow.Location = new System.Drawing.Point(637, 421);
            this.buttonDeleteRow.Name = "buttonDeleteRow";
            this.buttonDeleteRow.Size = new System.Drawing.Size(173, 23);
            this.buttonDeleteRow.TabIndex = 22;
            this.buttonDeleteRow.Text = "Удалить Запись";
            this.buttonDeleteRow.UseVisualStyleBackColor = true;
            this.buttonDeleteRow.Click += new System.EventHandler(this.buttonDeleteRow_Click);
            // 
            // buttonAddRow
            // 
            this.buttonAddRow.Location = new System.Drawing.Point(637, 392);
            this.buttonAddRow.Name = "buttonAddRow";
            this.buttonAddRow.Size = new System.Drawing.Size(173, 23);
            this.buttonAddRow.TabIndex = 21;
            this.buttonAddRow.Text = "Добавить Запись";
            this.buttonAddRow.UseVisualStyleBackColor = true;
            this.buttonAddRow.Click += new System.EventHandler(this.buttonAddRow_Click);
            // 
            // buttonUpgdate
            // 
            this.buttonUpgdate.BackColor = System.Drawing.Color.DimGray;
            this.buttonUpgdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.buttonUpgdate.Image = ((System.Drawing.Image)(resources.GetObject("buttonUpgdate.Image")));
            this.buttonUpgdate.Location = new System.Drawing.Point(816, 29);
            this.buttonUpgdate.Name = "buttonUpgdate";
            this.buttonUpgdate.Size = new System.Drawing.Size(64, 42);
            this.buttonUpgdate.TabIndex = 20;
            this.buttonUpgdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.buttonUpgdate.UseVisualStyleBackColor = false;
            this.buttonUpgdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // textBoxLicense
            // 
            this.textBoxLicense.Location = new System.Drawing.Point(348, 473);
            this.textBoxLicense.Name = "textBoxLicense";
            this.textBoxLicense.Size = new System.Drawing.Size(262, 22);
            this.textBoxLicense.TabIndex = 19;
            // 
            // textBoxVIN
            // 
            this.textBoxVIN.Location = new System.Drawing.Point(348, 436);
            this.textBoxVIN.Name = "textBoxVIN";
            this.textBoxVIN.Size = new System.Drawing.Size(262, 22);
            this.textBoxVIN.TabIndex = 18;
            // 
            // textBoxYear
            // 
            this.textBoxYear.Location = new System.Drawing.Point(348, 398);
            this.textBoxYear.Name = "textBoxYear";
            this.textBoxYear.Size = new System.Drawing.Size(262, 22);
            this.textBoxYear.TabIndex = 17;
            // 
            // textBoxModel
            // 
            this.textBoxModel.Location = new System.Drawing.Point(62, 473);
            this.textBoxModel.Name = "textBoxModel";
            this.textBoxModel.Size = new System.Drawing.Size(262, 22);
            this.textBoxModel.TabIndex = 16;
            // 
            // textBoxBrand
            // 
            this.textBoxBrand.Location = new System.Drawing.Point(62, 436);
            this.textBoxBrand.Name = "textBoxBrand";
            this.textBoxBrand.Size = new System.Drawing.Size(262, 22);
            this.textBoxBrand.TabIndex = 15;
            // 
            // textBoxID
            // 
            this.textBoxID.Location = new System.Drawing.Point(62, 398);
            this.textBoxID.Name = "textBoxID";
            this.textBoxID.Size = new System.Drawing.Size(262, 22);
            this.textBoxID.TabIndex = 14;
            // 
            // dataGridView_Cars
            // 
            this.dataGridView_Cars.AllowUserToAddRows = false;
            this.dataGridView_Cars.AllowUserToDeleteRows = false;
            this.dataGridView_Cars.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Cars.Location = new System.Drawing.Point(44, 29);
            this.dataGridView_Cars.Name = "dataGridView_Cars";
            this.dataGridView_Cars.ReadOnly = true;
            this.dataGridView_Cars.RowHeadersWidth = 51;
            this.dataGridView_Cars.RowTemplate.Height = 24;
            this.dataGridView_Cars.Size = new System.Drawing.Size(766, 337);
            this.dataGridView_Cars.TabIndex = 13;
            this.dataGridView_Cars.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Cars_CellClick);
            // 
            // textBoxStatus
            // 
            this.textBoxStatus.Location = new System.Drawing.Point(207, 503);
            this.textBoxStatus.Name = "textBoxStatus";
            this.textBoxStatus.Size = new System.Drawing.Size(262, 22);
            this.textBoxStatus.TabIndex = 26;
            // 
            // Cars
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(973, 537);
            this.Controls.Add(this.textBoxStatus);
            this.Controls.Add(this.textBoxFinder);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonChangeRow);
            this.Controls.Add(this.buttonDeleteRow);
            this.Controls.Add(this.buttonAddRow);
            this.Controls.Add(this.buttonUpgdate);
            this.Controls.Add(this.textBoxLicense);
            this.Controls.Add(this.textBoxVIN);
            this.Controls.Add(this.textBoxYear);
            this.Controls.Add(this.textBoxModel);
            this.Controls.Add(this.textBoxBrand);
            this.Controls.Add(this.textBoxID);
            this.Controls.Add(this.dataGridView_Cars);
            this.Name = "Cars";
            this.Text = "Cars";
            this.Load += new System.EventHandler(this.Cars_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Cars)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxFinder;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonChangeRow;
        private System.Windows.Forms.Button buttonDeleteRow;
        private System.Windows.Forms.Button buttonAddRow;
        private System.Windows.Forms.Button buttonUpgdate;
        private System.Windows.Forms.TextBox textBoxLicense;
        private System.Windows.Forms.TextBox textBoxVIN;
        private System.Windows.Forms.TextBox textBoxYear;
        private System.Windows.Forms.TextBox textBoxModel;
        private System.Windows.Forms.TextBox textBoxBrand;
        private System.Windows.Forms.TextBox textBoxID;
        private System.Windows.Forms.DataGridView dataGridView_Cars;
        private System.Windows.Forms.TextBox textBoxStatus;
    }
}