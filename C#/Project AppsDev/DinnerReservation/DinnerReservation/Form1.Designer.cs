namespace DinnerReservation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            NameTextBox = new TextBox();
            EmailTextBox = new TextBox();
            ContactTextBox = new TextBox();
            SchedulePicker = new DateTimePicker();
            NextButton = new Label();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 20F);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(460, 56);
            label1.Name = "label1";
            label1.Size = new Size(240, 37);
            label1.TabIndex = 0;
            label1.Text = "Dinner Reservation";
            // 
            // NameTextBox
            // 
            NameTextBox.BackColor = SystemColors.ActiveCaptionText;
            NameTextBox.ForeColor = SystemColors.Window;
            NameTextBox.Location = new Point(460, 129);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(246, 23);
            NameTextBox.TabIndex = 7;
            // 
            // EmailTextBox
            // 
            EmailTextBox.BackColor = Color.Black;
            EmailTextBox.ForeColor = SystemColors.Window;
            EmailTextBox.Location = new Point(460, 175);
            EmailTextBox.Name = "EmailTextBox";
            EmailTextBox.Size = new Size(246, 23);
            EmailTextBox.TabIndex = 8;
            // 
            // ContactTextBox
            // 
            ContactTextBox.BackColor = SystemColors.MenuText;
            ContactTextBox.ForeColor = SystemColors.Window;
            ContactTextBox.Location = new Point(460, 223);
            ContactTextBox.Name = "ContactTextBox";
            ContactTextBox.Size = new Size(246, 23);
            ContactTextBox.TabIndex = 9;
            // 
            // SchedulePicker
            // 
            SchedulePicker.CalendarForeColor = SystemColors.ControlLightLight;
            SchedulePicker.Location = new Point(460, 272);
            SchedulePicker.Name = "SchedulePicker";
            SchedulePicker.Size = new Size(246, 23);
            SchedulePicker.TabIndex = 10;
            // 
            // NextButton
            // 
            NextButton.AutoSize = true;
            NextButton.BackColor = Color.Transparent;
            NextButton.ForeColor = SystemColors.ControlLightLight;
            NextButton.Location = new Point(651, 387);
            NextButton.Name = "NextButton";
            NextButton.Size = new Size(47, 15);
            NextButton.TabIndex = 11;
            NextButton.Text = "Next ->";
            NextButton.Click += NextButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(460, 111);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 12;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(460, 157);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 13;
            label2.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = SystemColors.Control;
            label4.Location = new Point(460, 205);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 14;
            label4.Text = "Contact Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(460, 254);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 15;
            label5.Text = "Schedule";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(NextButton);
            Controls.Add(SchedulePicker);
            Controls.Add(ContactTextBox);
            Controls.Add(EmailTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Dinner Reservation";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox NameTextBox;
        private TextBox EmailTextBox;
        private TextBox ContactTextBox;
        private DateTimePicker SchedulePicker;
        private Label NextButton;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label5;
    }
}
