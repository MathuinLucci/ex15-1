namespace CloneCustomer
{
    partial class frmCloneCustomer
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
            lblCustomer = new Label();
            label1 = new Label();
            txtCopies = new TextBox();
            btnClone = new Button();
            lstCustomers = new ListBox();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblCustomer
            // 
            lblCustomer.BorderStyle = BorderStyle.Fixed3D;
            lblCustomer.Location = new Point(19, 19);
            lblCustomer.Margin = new Padding(2, 0, 2, 0);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(339, 32);
            lblCustomer.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 79);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 1;
            label1.Text = "Copies:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCopies
            // 
            txtCopies.Location = new Point(107, 75);
            txtCopies.Margin = new Padding(2, 3, 2, 3);
            txtCopies.Name = "txtCopies";
            txtCopies.Size = new Size(67, 27);
            txtCopies.TabIndex = 2;
            // 
            // btnClone
            // 
            btnClone.Location = new Point(200, 75);
            btnClone.Margin = new Padding(2, 3, 2, 3);
            btnClone.Name = "btnClone";
            btnClone.Size = new Size(86, 31);
            btnClone.TabIndex = 3;
            btnClone.Text = "Clone";
            btnClone.UseVisualStyleBackColor = true;
            btnClone.Click += btnClone_Click;
            // 
            // lstCustomers
            // 
            lstCustomers.FormattingEnabled = true;
            lstCustomers.ItemHeight = 20;
            lstCustomers.Location = new Point(19, 129);
            lstCustomers.Margin = new Padding(2, 3, 2, 3);
            lstCustomers.Name = "lstCustomers";
            lstCustomers.Size = new Size(339, 124);
            lstCustomers.TabIndex = 4;
            // 
            // btnExit
            // 
            btnExit.DialogResult = DialogResult.Cancel;
            btnExit.Location = new Point(378, 224);
            btnExit.Margin = new Padding(2, 3, 2, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(86, 31);
            btnExit.TabIndex = 5;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmCloneCustomer
            // 
            AcceptButton = btnClone;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(485, 271);
            Controls.Add(btnExit);
            Controls.Add(lstCustomers);
            Controls.Add(btnClone);
            Controls.Add(txtCopies);
            Controls.Add(label1);
            Controls.Add(lblCustomer);
            Margin = new Padding(2, 3, 2, 3);
            Name = "frmCloneCustomer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clone Customer";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label lblCustomer;
        private Label label1;
        private TextBox txtCopies;
        private Button btnClone;
        private ListBox lstCustomers;
        private Button btnExit;
    }
}