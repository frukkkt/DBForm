namespace DBForm
{
    partial class Rentals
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rentals));
            this.textBoxFinder = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonChangeRow = new System.Windows.Forms.Button();
            this.buttonDeleteRow = new System.Windows.Forms.Button();
            this.buttonAddRow = new System.Windows.Forms.Button();
            this.buttonUpgdate = new System.Windows.Forms.Button();
            this.textBoxID = new System.Windows.Forms.TextBox();
            this.dataGridView_Rentals = new System.Windows.Forms.DataGridView();
            this.comboBoxClient = new System.Windows.Forms.ComboBox();
            this.comboBoxCar = new System.Windows.Forms.ComboBox();
            this.comboBoxRate = new System.Windows.Forms.ComboBox();
            this.comboBoxEmployee = new System.Windows.Forms.ComboBox();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.textBoxTotalCost = new System.Windows.Forms.TextBox();
            this.textBoxStatus = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Rentals)).BeginInit();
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
            this.buttonAddRow.Click += new System.EventHandler(this.buttonAddRow_Click);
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
            // textBoxID
            // 
            this.textBoxID.Location = new System.Drawing.Point(35, 401);
            this.textBoxID.Name = "textBoxID";
            this.textBoxID.Size = new System.Drawing.Size(262, 22);
            this.textBoxID.TabIndex = 14;
            // 
            // dataGridView_Rentals
            // 
            this.dataGridView_Rentals.AllowUserToAddRows = false;
            this.dataGridView_Rentals.AllowUserToDeleteRows = false;
            this.dataGridView_Rentals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Rentals.Location = new System.Drawing.Point(17, 32);
            this.dataGridView_Rentals.Name = "dataGridView_Rentals";
            this.dataGridView_Rentals.ReadOnly = true;
            this.dataGridView_Rentals.RowHeadersWidth = 51;
            this.dataGridView_Rentals.RowTemplate.Height = 24;
            this.dataGridView_Rentals.Size = new System.Drawing.Size(766, 337);
            this.dataGridView_Rentals.TabIndex = 13;
            this.dataGridView_Rentals.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Rentals_CellClick);
            // 
            // comboBoxClient
            // 
            this.comboBoxClient.FormattingEnabled = true;
            this.comboBoxClient.Location = new System.Drawing.Point(35, 429);
            this.comboBoxClient.Name = "comboBoxClient";
            this.comboBoxClient.Size = new System.Drawing.Size(262, 24);
            this.comboBoxClient.TabIndex = 26;
            // 
            // comboBoxCar
            // 
            this.comboBoxCar.FormattingEnabled = true;
            this.comboBoxCar.Location = new System.Drawing.Point(35, 459);
            this.comboBoxCar.Name = "comboBoxCar";
            this.comboBoxCar.Size = new System.Drawing.Size(262, 24);
            this.comboBoxCar.TabIndex = 27;
            // 
            // comboBoxRate
            // 
            this.comboBoxRate.FormattingEnabled = true;
            this.comboBoxRate.Location = new System.Drawing.Point(35, 489);
            this.comboBoxRate.Name = "comboBoxRate";
            this.comboBoxRate.Size = new System.Drawing.Size(262, 24);
            this.comboBoxRate.TabIndex = 28;
            // 
            // comboBoxEmployee
            // 
            this.comboBoxEmployee.FormattingEnabled = true;
            this.comboBoxEmployee.Location = new System.Drawing.Point(321, 401);
            this.comboBoxEmployee.Name = "comboBoxEmployee";
            this.comboBoxEmployee.Size = new System.Drawing.Size(262, 24);
            this.comboBoxEmployee.TabIndex = 29;
            // 
            // dateTimePickerStart
            // 
            this.dateTimePickerStart.Location = new System.Drawing.Point(321, 431);
            this.dateTimePickerStart.Name = "dateTimePickerStart";
            this.dateTimePickerStart.Size = new System.Drawing.Size(262, 22);
            this.dateTimePickerStart.TabIndex = 30;
            // 
            // dateTimePickerEnd
            // 
            this.dateTimePickerEnd.Location = new System.Drawing.Point(321, 461);
            this.dateTimePickerEnd.Name = "dateTimePickerEnd";
            this.dateTimePickerEnd.Size = new System.Drawing.Size(262, 22);
            this.dateTimePickerEnd.TabIndex = 31;
            // 
            // textBoxTotalCost
            // 
            this.textBoxTotalCost.Location = new System.Drawing.Point(321, 491);
            this.textBoxTotalCost.Name = "textBoxTotalCost";
            this.textBoxTotalCost.Size = new System.Drawing.Size(262, 22);
            this.textBoxTotalCost.TabIndex = 32;
            // 
            // textBoxStatus
            // 
            this.textBoxStatus.Location = new System.Drawing.Point(321, 519);
            this.textBoxStatus.Name = "textBoxStatus";
            this.textBoxStatus.Size = new System.Drawing.Size(262, 22);
            this.textBoxStatus.TabIndex = 33;
            // 
            // Rentals
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(973, 549);
            this.Controls.Add(this.textBoxStatus);
            this.Controls.Add(this.textBoxTotalCost);
            this.Controls.Add(this.dateTimePickerEnd);
            this.Controls.Add(this.dateTimePickerStart);
            this.Controls.Add(this.comboBoxEmployee);
            this.Controls.Add(this.comboBoxRate);
            this.Controls.Add(this.comboBoxCar);
            this.Controls.Add(this.comboBoxClient);
            this.Controls.Add(this.textBoxFinder);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonChangeRow);
            this.Controls.Add(this.buttonDeleteRow);
            this.Controls.Add(this.buttonAddRow);
            this.Controls.Add(this.buttonUpgdate);
            this.Controls.Add(this.textBoxID);
            this.Controls.Add(this.dataGridView_Rentals);
            this.Name = "Rentals";
            this.Text = "Rentals";
            this.Load += new System.EventHandler(this.Rentals_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Rentals)).EndInit();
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
        private System.Windows.Forms.TextBox textBoxID;
        private System.Windows.Forms.DataGridView dataGridView_Rentals;
        private System.Windows.Forms.ComboBox comboBoxClient;
        private System.Windows.Forms.ComboBox comboBoxCar;
        private System.Windows.Forms.ComboBox comboBoxRate;
        private System.Windows.Forms.ComboBox comboBoxEmployee;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.TextBox textBoxTotalCost;
        private System.Windows.Forms.TextBox textBoxStatus;
    }
}