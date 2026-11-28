namespace MiniSupermarket.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnCategory = new Button();
            btnCustomer = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.MidnightBlue;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(880, 65);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ SIÊU THỊ MINI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCategory
            // 
            btnCategory.BackColor = Color.RoyalBlue;
            btnCategory.CausesValidation = false;
            btnCategory.Cursor = Cursors.Hand;
            btnCategory.FlatStyle = FlatStyle.Flat;
            btnCategory.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnCategory.ForeColor = Color.White;
            btnCategory.Location = new Point(10, 95);
            btnCategory.Name = "btnCategory";
            btnCategory.Size = new Size(430, 125);
            btnCategory.TabIndex = 1;
            btnCategory.Text = "Quản lý nhóm hàng";
            btnCategory.UseVisualStyleBackColor = false;
            btnCategory.Click += btnCategory_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = Color.SeaGreen;
            btnCustomer.CausesValidation = false;
            btnCustomer.Cursor = Cursors.Hand;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnCustomer.ForeColor = Color.White;
            btnCustomer.Location = new Point(460, 95);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(430, 125);
            btnCustomer.TabIndex = 2;
            btnCustomer.Text = "Quản lý khách hàng";
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Firebrick;
            btnExit.CausesValidation = false;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(10, 240);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(880, 50);
            btnExit.TabIndex = 3;
            btnExit.Text = "Thoát chương trình";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1122, 415);
            Controls.Add(btnExit);
            Controls.Add(btnCustomer);
            Controls.Add(btnCategory);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý siêu thị mini";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Button btnCategory;
        private Button btnCustomer;
        private Button btnExit;
    }
}
