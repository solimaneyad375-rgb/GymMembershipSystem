namespace GymMembershipSystem
{
    partial class MembersForm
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
            MemberAge = new TextBox();
            MemberPhone = new TextBox();
            MembershipType = new TextBox();
            Add = new Button();
            Display = new Button();
            Search = new Button();
            Delete = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // MemberName
            // 
            MemberName.Location = new Point(192, 99);
            MemberName.Name = "MemberName";
            MemberName.Size = new Size(374, 23);
            MemberName.TabIndex = 0;
            // 
            // MemberAge
            // 
            MemberAge.Location = new Point(192, 156);
            MemberAge.Name = "MemberAge";
            MemberAge.Size = new Size(374, 23);
            MemberAge.TabIndex = 1;
            // 
            // MemberPhone
            // 
            MemberPhone.Location = new Point(192, 218);
            MemberPhone.Name = "MemberPhone";
            MemberPhone.Size = new Size(374, 23);
            MemberPhone.TabIndex = 2;
            // 
            // MembershipType
            // 
            MembershipType.Location = new Point(192, 279);
            MembershipType.Name = "MembershipType";
            MembershipType.Size = new Size(374, 23);
            MembershipType.TabIndex = 3;
            // 
            // Add
            // 
            Add.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Add.Location = new Point(28, 363);
            Add.Name = "Add";
            Add.Size = new Size(102, 32);
            Add.TabIndex = 4;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // Display
            // 
            Display.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Display.Location = new Point(201, 363);
            Display.Name = "Display";
            Display.Size = new Size(102, 32);
            Display.TabIndex = 5;
            Display.Text = "Display";
            Display.UseVisualStyleBackColor = true;
            Display.Click += Display_Click;
            // 
            // Search
            // 
            Search.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Search.Location = new Point(425, 363);
            Search.Name = "Search";
            Search.Size = new Size(102, 32);
            Search.TabIndex = 6;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = true;
            Search.Click += Search_Click;
            // 
            // Delete
            // 
            Delete.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Delete.Location = new Point(609, 363);
            Delete.Name = "Delete";
            Delete.Size = new Size(102, 32);
            Delete.TabIndex = 7;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            Delete.Click += Delete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(313, 22);
            label1.Name = "label1";
            label1.Size = new Size(121, 32);
            label1.TabIndex = 8;
            label1.Text = "Members";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(28, 92);
            label2.Name = "label2";
            label2.Size = new Size(70, 30);
            label2.TabIndex = 9;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(28, 149);
            label3.Name = "label3";
            label3.Size = new Size(51, 30);
            label3.TabIndex = 10;
            label3.Text = "Age";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(28, 211);
            label4.Name = "label4";
            label4.Size = new Size(73, 30);
            label4.TabIndex = 11;
            label4.Text = "Phone";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(25, 272);
            label5.Name = "label5";
            label5.Size = new Size(59, 30);
            label5.TabIndex = 12;
            label5.Text = "Type";
            // 
            // MembersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Delete);
            Controls.Add(Search);
            Controls.Add(Display);
            Controls.Add(Add);
            Controls.Add(MembershipType);
            Controls.Add(MemberPhone);
            Controls.Add(MemberAge);
            Controls.Add(MemberName);
            Name = "MembersForm";
            Text = "MembersForm";
            Load += MembersForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox MemberName;
        private TextBox MemberAge;
        private TextBox MemberPhone;
        private TextBox MembershipType;
        private Button Add;
        private Button Display;
        private Button Search;
        private Button Delete;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
