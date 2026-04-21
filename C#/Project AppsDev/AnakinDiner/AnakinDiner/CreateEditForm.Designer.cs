namespace AnakinDiner
{
    partial class CreateEditForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            NameTB = new TextBox();
            EmailTB = new TextBox();
            ContactTB = new TextBox();
            TableTB = new TextBox();
            Title = new Label();
            button1 = new Button();
            button2 = new Button();
            Sched = new DateTimePicker();
            label6 = new Label();
            Id = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(82, 137);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(82, 195);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 1;
            label2.Text = "Contact";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(82, 166);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 2;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(82, 224);
            label4.Name = "label4";
            label4.Size = new Size(82, 15);
            label4.TabIndex = 3;
            label4.Text = "Table Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(82, 253);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 4;
            label5.Text = "Schedule";
            // 
            // NameTB
            // 
            NameTB.Location = new Point(193, 129);
            NameTB.Name = "NameTB";
            NameTB.Size = new Size(315, 23);
            NameTB.TabIndex = 5;
            // 
            // EmailTB
            // 
            EmailTB.Location = new Point(193, 158);
            EmailTB.Name = "EmailTB";
            EmailTB.Size = new Size(315, 23);
            EmailTB.TabIndex = 6;
            // 
            // ContactTB
            // 
            ContactTB.Location = new Point(193, 187);
            ContactTB.Name = "ContactTB";
            ContactTB.Size = new Size(315, 23);
            ContactTB.TabIndex = 7;
            // 
            // TableTB
            // 
            TableTB.Location = new Point(193, 216);
            TableTB.Name = "TableTB";
            TableTB.Size = new Size(315, 23);
            TableTB.TabIndex = 8;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(284, 69);
            Title.Name = "Title";
            Title.Size = new Size(127, 15);
            Title.TabIndex = 10;
            Title.Text = "Create new reservation";
            // 
            // button1
            // 
            button1.Location = new Point(119, 317);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 11;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(218, 317);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 12;
            button2.Text = "Cancel";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Sched
            // 
            Sched.Location = new Point(193, 245);
            Sched.Name = "Sched";
            Sched.Size = new Size(315, 23);
            Sched.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(83, 111);
            label6.Name = "label6";
            label6.Size = new Size(17, 15);
            label6.TabIndex = 14;
            label6.Text = "Id";
            // 
            // Id
            // 
            Id.AutoSize = true;
            Id.Location = new Point(193, 111);
            Id.Name = "Id";
            Id.Size = new Size(0, 15);
            Id.TabIndex = 15;
            // 
            // CreateEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 526);
            Controls.Add(Id);
            Controls.Add(label6);
            Controls.Add(Sched);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(Title);
            Controls.Add(TableTB);
            Controls.Add(ContactTB);
            Controls.Add(EmailTB);
            Controls.Add(NameTB);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CreateEditForm";
            Text = "CreateEditForm";
            Load += CreateEditForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox NameTB;
        private TextBox EmailTB;
        private TextBox ContactTB;
        private TextBox TableTB;
        private Label Title;
        private Button button1;
        private Button button2;
        private DateTimePicker Sched;
        private Label label6;
        private Label Id;
    }
}