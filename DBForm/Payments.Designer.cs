namespace DBForm
{
    partial class Payments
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payments));
            this.textBoxFinder = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonChangeRow = new System.Windows.Forms.Button();
            this.buttonDeleteRow = new System.Windows.Forms.Button();
            this.buttonAddRow = new System.Windows.Forms.Button();
            this.buttonUpgdate = new System.Windows.Forms.Button();
            this.textBoxAmount = new System.Windows.Forms.TextBox();
            this.textBoxID = new System.Windows.Forms.TextBox();
            this.dataGridView_Payments = new System.Windows.Forms.DataGridView();
            this.comboBoxRentalID = new System.Windows.Forms.ComboBox();
            this.dateTimePickerPayment = new System.Windows.Forms.DateTimePicker();
            this.comboBoxMethod = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Payments)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxFinder
            // 
            this.textBoxFinder.Location = new System.Drawing.Point(789, 81);
            this.textBoxFinder.Name = "textBoxFinder";
            this.textBoxFinder.Size = new System.Drawing.Size(167, 22);
            this.textBoxFinder.TabIndex = 25;
            this.textBoxFinder.TextChanged += new System.EventHandler(this.textBoxFinder_TextChanged);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(610, 482);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(173, 23);
            this.buttonSave.TabIndex = 24;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonChangeRow
            // 
            this.buttonChangeRow.Location = new System.Drawing.Point(610, 453);
            this.buttonChangeRow.Name = "buttonChangeRow";
            this.buttonChangeRow.Size = new System.Drawing.Size(173, 23);
            this.buttonChangeRow.TabIndex = 23;
            this.buttonChangeRow.Text = "Изменить";
            this.buttonChangeRow.UseVisualStyleBackColor = true;
            this.buttonChangeRow.Click += new System.EventHandler(this.buttonChangeRow_Click);
            // 
            // buttonDeleteRow
            // 
            this.buttonDeleteRow.Location = new System.Drawing.Point(610, 424);
            this.buttonDeleteRow.Name = "buttonDeleteRow";
            this.buttonDeleteRow.Size = new System.Drawing.Size(173, 23);
            this.buttonDeleteRow.TabIndex = 22;
            this.buttonDeleteRow.Text = "Удалить Запись";
            this.buttonDeleteRow.UseVisualStyleBackColor = true;
            this.buttonDeleteRow.Click += new System.EventHandler(this.buttonDeleteRow_Click);
            // 
            // buttonAddRow
            // 
            this.buttonAddRow.Location = new System.Drawing.Point(610, 395);
            this.buttonAddRow.Name = "buttonAddRow";
            this.buttonAddRow.Size = new System.Drawing.Size(173, 23);
            this.buttonAddRow.TabIndex = 21;
            this.buttonAddRow.Text = "Добавить Запись";
            this.buttonAddRow.UseVisualStyleBackColor = true;
            this.buttonAddRow.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonUpgdate
            // 
            this.buttonUpgdate.BackColor = System.Drawing.Color.DimGray;
            this.buttonUpgdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.buttonUpgdate.Image = ((System.Drawing.Image)(resources.GetObject("buttonUpgdate.Image")));
            this.buttonUpgdate.Location = new System.Drawing.Point(789, 32);
            this.buttonUpgdate.Name = "buttonUpgdate";
            this.buttonUpgdate.Size = new System.Drawing.Size(64, 42);
            this.buttonUpgdate.TabIndex = 20;
            this.buttonUpgdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.buttonUpgdate.UseVisualStyleBackColor = false;
            this.buttonUpgdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // textBoxAmount
            // 
            this.textBoxAmount.Location = new System.Drawing.Point(321, 401);
            this.textBoxAmount.Name = "textBoxAmount";
            this.textBoxAmount.Size = new System.Drawing.Size(262, 22);
            this.textBoxAmount.TabIndex = 17;
            // 
            // textBoxID
            // 
            this.textBoxID.Location = new System.Drawing.Point(35, 401);
            this.textBoxID.Name = "textBoxID";
            this.textBoxID.Size = new System.Drawing.Size(262, 22);
            this.textBoxID.TabIndex = 14;
            // 
            // dataGridView_Payments
            // 
            this.dataGridView_Payments.AllowUserToAddRows = false;
            this.dataGridView_Payments.AllowUserToDeleteRows = false;
            this.dataGridView_Payments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Payments.Location = new System.Drawing.Point(17, 32);
            this.dataGridView_Payments.Name = "dataGridView_Payments";
            this.dataGridView_Payments.ReadOnly = true;
            this.dataGridView_Payments.RowHeadersWidth = 51;
            this.dataGridView_Payments.RowTemplate.Height = 24;
            this.dataGridView_Payments.Size = new System.Drawing.Size(766, 337);
            this.dataGridView_Payments.TabIndex = 13;
            this.dataGridView_Payments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Payments_CellClick);
            // 
            // comboBoxRentalID
            // 
            this.comboBoxRentalID.FormattingEnabled = true;
            this.comboBoxRentalID.Location = new System.Drawing.Point(35, 437);
            this.comboBoxRentalID.Name = "comboBoxRentalID";
            this.comboBoxRentalID.Size = new System.Drawing.Size(262, 24);
            this.comboBoxRentalID.TabIndex = 26;
            // 
            // dateTimePickerPayment
            // 
            this.dateTimePickerPayment.Location = new System.Drawing.Point(35, 475);
            this.dateTimePickerPayment.Name = "dateTimePickerPayment";
            this.dateTimePickerPayment.Size = new System.Drawing.Size(262, 22);
            this.dateTimePickerPayment.TabIndex = 27;
            // 
            // comboBoxMethod
            // 
            this.comboBoxMethod.FormattingEnabled = true;
            this.comboBoxMethod.Location = new System.Drawing.Point(321, 436);
            this.comboBoxMethod.Name = "comboBoxMethod";
            this.comboBoxMethod.Size = new System.Drawing.Size(262, 24);
            this.comboBoxMethod.TabIndex = 28;
            // 
            // Payments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(973, 537);
            this.Controls.Add(this.comboBoxMethod);
            this.Controls.Add(this.dateTimePickerPayment);
            this.Controls.Add(this.comboBoxRentalID);
            this.Controls.Add(this.textBoxFinder);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonChangeRow);
            this.Controls.Add(this.buttonDeleteRow);
            this.Controls.Add(this.buttonAddRow);
            this.Controls.Add(this.buttonUpgdate);
            this.Controls.Add(this.textBoxAmount);
            this.Controls.Add(this.textBoxID);
            this.Controls.Add(this.dataGridView_Payments);
            this.Name = "Payments";
            this.Text = "Payments";
            this.Load += new System.EventHandler(this.Payments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Payments)).EndInit();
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
        private System.Windows.Forms.TextBox textBoxAmount;
        private System.Windows.Forms.TextBox textBoxID;
        private System.Windows.Forms.DataGridView dataGridView_Payments;
        private System.Windows.Forms.ComboBox comboBoxRentalID;
        private System.Windows.Forms.DateTimePicker dateTimePickerPayment;
        private System.Windows.Forms.ComboBox comboBoxMethod;
    }
}