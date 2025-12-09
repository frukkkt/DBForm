namespace DBForm
{
    partial class View_CarRentalCount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(View_CarRentalCount));
            this.buttonExport = new System.Windows.Forms.Button();
            this.textBoxFinder = new System.Windows.Forms.TextBox();
            this.dataGridView_View = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_View)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonExport
            // 
            this.buttonExport.Location = new System.Drawing.Point(789, 57);
            this.buttonExport.Name = "buttonExport";
            this.buttonExport.Size = new System.Drawing.Size(167, 23);
            this.buttonExport.TabIndex = 24;
            this.buttonExport.Text = "Экспорт в Excel";
            this.buttonExport.UseVisualStyleBackColor = true;
            this.buttonExport.TextChanged += new System.EventHandler(this.buttonExport_Click);
            this.buttonExport.Click += new System.EventHandler(this.buttonExport_Click);
            // 
            // textBoxFinder
            // 
            this.textBoxFinder.Location = new System.Drawing.Point(789, 28);
            this.textBoxFinder.Name = "textBoxFinder";
            this.textBoxFinder.Size = new System.Drawing.Size(167, 22);
            this.textBoxFinder.TabIndex = 23;
            this.textBoxFinder.TextChanged += new System.EventHandler(this.textBoxFinder_TextChanged);
            // 
            // dataGridView_View
            // 
            this.dataGridView_View.AllowUserToAddRows = false;
            this.dataGridView_View.AllowUserToDeleteRows = false;
            this.dataGridView_View.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_View.Location = new System.Drawing.Point(17, 28);
            this.dataGridView_View.Name = "dataGridView_View";
            this.dataGridView_View.ReadOnly = true;
            this.dataGridView_View.RowHeadersWidth = 51;
            this.dataGridView_View.RowTemplate.Height = 24;
            this.dataGridView_View.Size = new System.Drawing.Size(766, 337);
            this.dataGridView_View.TabIndex = 22;
            // 
            // View_CarRentalCount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(973, 393);
            this.Controls.Add(this.buttonExport);
            this.Controls.Add(this.textBoxFinder);
            this.Controls.Add(this.dataGridView_View);
            this.Name = "View_CarRentalCount";
            this.Text = "View_CarRentalCount";
            this.Load += new System.EventHandler(this.View_CarRentalCount_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_View)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonExport;
        private System.Windows.Forms.TextBox textBoxFinder;
        private System.Windows.Forms.DataGridView dataGridView_View;
    }
}