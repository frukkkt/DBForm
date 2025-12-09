namespace DBForm
{
    partial class Rates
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rates));
            this.textBoxFinder = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonChangeRow = new System.Windows.Forms.Button();
            this.buttonDeleteRow = new System.Windows.Forms.Button();
            this.buttonAddRow = new System.Windows.Forms.Button();
            this.buttonUpgdate = new System.Windows.Forms.Button();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.textBoxRateName = new System.Windows.Forms.TextBox();
            this.textBoxID = new System.Windows.Forms.TextBox();
            this.dataGridView_Rates = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Rates)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxFinder
            // 
            this.textBoxFinder.Location = new System.Drawing.Point(789, 81);
            this.textBoxFinder.Name = "textBoxFinder";
            this.textBoxFinder.Size = new System.Drawing.Size(167, 22);
            this.textBoxFinder.TabIndex = 36;
            this.textBoxFinder.Click += new System.EventHandler(this.textBoxFinder_TextChanged);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(610, 482);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(173, 23);
            this.buttonSave.TabIndex = 35;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonChangeRow
            // 
            this.buttonChangeRow.Location = new System.Drawing.Point(610, 453);
            this.buttonChangeRow.Name = "buttonChangeRow";
            this.buttonChangeRow.Size = new System.Drawing.Size(173, 23);
            this.buttonChangeRow.TabIndex = 34;
            this.buttonChangeRow.Text = "Изменить";
            this.buttonChangeRow.UseVisualStyleBackColor = true;
            this.buttonChangeRow.Click += new System.EventHandler(this.buttonChangeRow_Click);
            // 
            // buttonDeleteRow
            // 
            this.buttonDeleteRow.Location = new System.Drawing.Point(610, 424);
            this.buttonDeleteRow.Name = "buttonDeleteRow";
            this.buttonDeleteRow.Size = new System.Drawing.Size(173, 23);
            this.buttonDeleteRow.TabIndex = 33;
            this.buttonDeleteRow.Text = "Удалить Запись";
            this.buttonDeleteRow.UseVisualStyleBackColor = true;
            this.buttonDeleteRow.Click += new System.EventHandler(this.buttonDeleteRow_Click);
            // 
            // buttonAddRow
            // 
            this.buttonAddRow.Location = new System.Drawing.Point(610, 395);
            this.buttonAddRow.Name = "buttonAddRow";
            this.buttonAddRow.Size = new System.Drawing.Size(173, 23);
            this.buttonAddRow.TabIndex = 32;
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
            this.buttonUpgdate.TabIndex = 31;
            this.buttonUpgdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.buttonUpgdate.UseVisualStyleBackColor = false;
            this.buttonUpgdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(35, 476);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(262, 22);
            this.textBoxPrice.TabIndex = 29;
            // 
            // textBoxRateName
            // 
            this.textBoxRateName.Location = new System.Drawing.Point(35, 439);
            this.textBoxRateName.Name = "textBoxRateName";
            this.textBoxRateName.Size = new System.Drawing.Size(262, 22);
            this.textBoxRateName.TabIndex = 28;
            // 
            // textBoxID
            // 
            this.textBoxID.Location = new System.Drawing.Point(35, 401);
            this.textBoxID.Name = "textBoxID";
            this.textBoxID.Size = new System.Drawing.Size(262, 22);
            this.textBoxID.TabIndex = 27;
            // 
            // dataGridView_Rates
            // 
            this.dataGridView_Rates.AllowUserToAddRows = false;
            this.dataGridView_Rates.AllowUserToDeleteRows = false;
            this.dataGridView_Rates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Rates.Location = new System.Drawing.Point(17, 32);
            this.dataGridView_Rates.Name = "dataGridView_Rates";
            this.dataGridView_Rates.ReadOnly = true;
            this.dataGridView_Rates.RowHeadersWidth = 51;
            this.dataGridView_Rates.RowTemplate.Height = 24;
            this.dataGridView_Rates.Size = new System.Drawing.Size(766, 337);
            this.dataGridView_Rates.TabIndex = 26;
            this.dataGridView_Rates.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Rates_CellClick);
            // 
            // Rates
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(973, 537);
            this.Controls.Add(this.textBoxFinder);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonChangeRow);
            this.Controls.Add(this.buttonDeleteRow);
            this.Controls.Add(this.buttonAddRow);
            this.Controls.Add(this.buttonUpgdate);
            this.Controls.Add(this.textBoxPrice);
            this.Controls.Add(this.textBoxRateName);
            this.Controls.Add(this.textBoxID);
            this.Controls.Add(this.dataGridView_Rates);
            this.Name = "Rates";
            this.Text = "Rates";
            this.Load += new System.EventHandler(this.Rates_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Rates)).EndInit();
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
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.TextBox textBoxRateName;
        private System.Windows.Forms.TextBox textBoxID;
        private System.Windows.Forms.DataGridView dataGridView_Rates;
    }
}