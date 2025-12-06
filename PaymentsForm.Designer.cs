namespace GymMembershipSystem
{
    partial class PaymentsForm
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
            MemberName = new TextBox();
            Amount = new TextBox();
            Date = new TextBox();
            AddPayment = new Button();
            DisplayPayments = new Button();
            SearchPayment = new Button();
            DeletePayment = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // MemberName
            // 
            MemberName.Location = new Point(189, 114);
            MemberName.Name = "MemberName";
            MemberName.Size = new Size(459, 23);
            MemberName.TabIndex = 0;
            // 
            // Amount
            // 
            Amount.Location = new Point(189, 176);
            Amount.Name = "Amount";
            Amount.Size = new Size(459, 23);
            Amount.TabIndex = 1;
            // 
            // Date
            // 
            Date.Location = new Point(189, 246);
            Date.Name = "Date";
            Date.Size = new Size(459, 23);
            Date.TabIndex = 2;
            // 
            // AddPayment
            // 
            AddPayment.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddPayment.Location = new Point(12, 341);
            AddPayment.Name = "AddPayment";
            AddPayment.Size = new Size(142, 37);
            AddPayment.TabIndex = 3;
            AddPayment.Text = "Add Payment";
            AddPayment.UseVisualStyleBackColor = true;
            AddPayment.Click += AddPayment_Click;
            // 
            // DisplayPayments
            // 
            DisplayPayments.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DisplayPayments.Location = new Point(189, 341);
            DisplayPayments.Name = "DisplayPayments";
            DisplayPayments.Size = new Size(175, 37);
            DisplayPayments.TabIndex = 4;
            DisplayPayments.Text = "Display Payments";
            DisplayPayments.UseVisualStyleBackColor = true;
            DisplayPayments.Click += DisplayPayments_Click;
            // 
            // SearchPayment
            // 
            SearchPayment.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SearchPayment.Location = new Point(408, 341);
            SearchPayment.Name = "SearchPayment";
            SearchPayment.Size = new Size(175, 37);
            SearchPayment.TabIndex = 5;
            SearchPayment.Text = "Search Payment";
            SearchPayment.UseVisualStyleBackColor = true;
            SearchPayment.Click += SearchPayment_Click;
            // 
            // DeletePayment
            // 
            DeletePayment.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeletePayment.Location = new Point(613, 341);
            DeletePayment.Name = "DeletePayment";
            DeletePayment.Size = new Size(175, 37);
            DeletePayment.TabIndex = 6;
            DeletePayment.Text = "Delete Payment";
            DeletePayment.UseVisualStyleBackColor = true;
            DeletePayment.Click += DeletePayment_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(305, 21);
            label1.Name = "label1";
            label1.Size = new Size(107, 30);
            label1.TabIndex = 7;
            label1.Text = "Payemnts";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 116);
            label2.Name = "label2";
            label2.Size = new Size(120, 21);
            label2.TabIndex = 8;
            label2.Text = "Member Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 178);
            label3.Name = "label3";
            label3.Size = new Size(69, 21);
            label3.TabIndex = 9;
            label3.Text = "Amount";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 248);
            label4.Name = "label4";
            label4.Size = new Size(44, 21);
            label4.TabIndex = 10;
            label4.Text = "Date";
            // 
            // PaymentsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(DeletePayment);
            Controls.Add(SearchPayment);
            Controls.Add(DisplayPayments);
            Controls.Add(AddPayment);
            Controls.Add(Date);
            Controls.Add(Amount);
            Controls.Add(MemberName);
            Name = "PaymentsForm";
            Text = "PaymentsForm";
            Load += PaymentsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox MemberName;
        private TextBox Amount;
        private TextBox Date;
        private Button AddPayment;
        private Button DisplayPayments;
        private Button SearchPayment;
        private Button DeletePayment;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}