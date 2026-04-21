namespace NSALoginApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateEditForm));
            panel1 = new Panel();
            panel2 = new Panel();
            nametb = new TextBox();
            schoolIDtb = new TextBox();
            sectiontb = new TextBox();
            emailtb = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            confpasstb = new TextBox();
            passtb = new TextBox();
            usernametb = new TextBox();
            id = new Label();
            cancelbtn = new Button();
            savebtn = new Button();
            titlelbl = new Label();
            togglePass = new PictureBox();
            toggleConfPass = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)togglePass).BeginInit();
            ((System.ComponentModel.ISupportInitialize)toggleConfPass).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = SystemColors.Highlight;
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1072, 28);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = SystemColors.HotTrack;
            panel2.Location = new Point(0, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(208, 577);
            panel2.TabIndex = 4;
            // 
            // nametb
            // 
            nametb.Location = new Point(475, 187);
            nametb.Name = "nametb";
            nametb.Size = new Size(371, 23);
            nametb.TabIndex = 5;
            // 
            // schoolIDtb
            // 
            schoolIDtb.Location = new Point(475, 225);
            schoolIDtb.Name = "schoolIDtb";
            schoolIDtb.Size = new Size(371, 23);
            schoolIDtb.TabIndex = 6;
            // 
            // sectiontb
            // 
            sectiontb.Location = new Point(475, 262);
            sectiontb.Name = "sectiontb";
            sectiontb.Size = new Size(371, 23);
            sectiontb.TabIndex = 7;
            // 
            // emailtb
            // 
            emailtb.Location = new Point(475, 296);
            emailtb.Name = "emailtb";
            emailtb.Size = new Size(371, 23);
            emailtb.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(394, 264);
            label1.Name = "label1";
            label1.Size = new Size(61, 21);
            label1.TabIndex = 15;
            label1.Text = "Section";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(317, 227);
            label2.Name = "label2";
            label2.Size = new Size(138, 21);
            label2.TabIndex = 14;
            label2.Text = "School ID Number";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(403, 189);
            label3.Name = "label3";
            label3.Size = new Size(52, 21);
            label3.TabIndex = 13;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(432, 153);
            label4.Name = "label4";
            label4.Size = new Size(23, 21);
            label4.TabIndex = 12;
            label4.Text = "Id";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(407, 298);
            label6.Name = "label6";
            label6.Size = new Size(48, 21);
            label6.TabIndex = 16;
            label6.Text = "Email";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(374, 337);
            label7.Name = "label7";
            label7.Size = new Size(81, 21);
            label7.TabIndex = 17;
            label7.Text = "Username";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(379, 377);
            label8.Name = "label8";
            label8.Size = new Size(76, 21);
            label8.TabIndex = 18;
            label8.Text = "Password";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(318, 416);
            label9.Name = "label9";
            label9.Size = new Size(137, 21);
            label9.TabIndex = 19;
            label9.Text = "Confirm Password";
            // 
            // confpasstb
            // 
            confpasstb.Location = new Point(475, 414);
            confpasstb.Name = "confpasstb";
            confpasstb.PasswordChar = '•';
            confpasstb.Size = new Size(371, 23);
            confpasstb.TabIndex = 22;
            // 
            // passtb
            // 
            passtb.Location = new Point(475, 372);
            passtb.Name = "passtb";
            passtb.PasswordChar = '•';
            passtb.Size = new Size(371, 23);
            passtb.TabIndex = 21;
            // 
            // usernametb
            // 
            usernametb.Location = new Point(475, 335);
            usernametb.Name = "usernametb";
            usernametb.Size = new Size(371, 23);
            usernametb.TabIndex = 20;
            // 
            // id
            // 
            id.AutoSize = true;
            id.Font = new Font("Segoe UI", 12F);
            id.ForeColor = Color.Black;
            id.Location = new Point(475, 153);
            id.Name = "id";
            id.Size = new Size(23, 21);
            id.TabIndex = 23;
            id.Text = "Id";
            // 
            // cancelbtn
            // 
            cancelbtn.BackColor = SystemColors.Control;
            cancelbtn.Cursor = Cursors.Hand;
            cancelbtn.FlatAppearance.BorderColor = SystemColors.Highlight;
            cancelbtn.FlatStyle = FlatStyle.Flat;
            cancelbtn.Font = new Font("Segoe UI", 12F);
            cancelbtn.ForeColor = SystemColors.Highlight;
            cancelbtn.Location = new Point(651, 459);
            cancelbtn.Name = "cancelbtn";
            cancelbtn.Size = new Size(94, 42);
            cancelbtn.TabIndex = 24;
            cancelbtn.Text = "Cancel";
            cancelbtn.UseVisualStyleBackColor = false;
            cancelbtn.Click += cancelbtn_Click;
            // 
            // savebtn
            // 
            savebtn.BackColor = SystemColors.Highlight;
            savebtn.Cursor = Cursors.Hand;
            savebtn.FlatAppearance.BorderColor = SystemColors.Highlight;
            savebtn.FlatStyle = FlatStyle.Flat;
            savebtn.Font = new Font("Segoe UI", 12F);
            savebtn.ForeColor = Color.White;
            savebtn.Location = new Point(751, 459);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(94, 42);
            savebtn.TabIndex = 25;
            savebtn.Text = "Save";
            savebtn.UseVisualStyleBackColor = false;
            savebtn.Click += savebtn_Click;
            // 
            // titlelbl
            // 
            titlelbl.AutoSize = true;
            titlelbl.Font = new Font("Segoe UI", 20F);
            titlelbl.ForeColor = Color.Black;
            titlelbl.Location = new Point(329, 84);
            titlelbl.Name = "titlelbl";
            titlelbl.Size = new Size(126, 37);
            titlelbl.TabIndex = 26;
            titlelbl.Text = "Add User";
            // 
            // togglePass
            // 
            togglePass.Image = (Image)resources.GetObject("togglePass.Image");
            togglePass.Location = new Point(852, 370);
            togglePass.Name = "togglePass";
            togglePass.Size = new Size(24, 25);
            togglePass.SizeMode = PictureBoxSizeMode.StretchImage;
            togglePass.TabIndex = 27;
            togglePass.TabStop = false;
            togglePass.Click += togglePass_Click;
            // 
            // toggleConfPass
            // 
            toggleConfPass.Image = (Image)resources.GetObject("toggleConfPass.Image");
            toggleConfPass.Location = new Point(852, 412);
            toggleConfPass.Name = "toggleConfPass";
            toggleConfPass.Size = new Size(24, 25);
            toggleConfPass.SizeMode = PictureBoxSizeMode.StretchImage;
            toggleConfPass.TabIndex = 28;
            toggleConfPass.TabStop = false;
            toggleConfPass.Click += toggleConfPass_Click;
            // 
            // CreateEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 600);
            Controls.Add(toggleConfPass);
            Controls.Add(togglePass);
            Controls.Add(titlelbl);
            Controls.Add(savebtn);
            Controls.Add(cancelbtn);
            Controls.Add(id);
            Controls.Add(confpasstb);
            Controls.Add(passtb);
            Controls.Add(usernametb);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label1);
            Controls.Add(emailtb);
            Controls.Add(label2);
            Controls.Add(sectiontb);
            Controls.Add(label3);
            Controls.Add(schoolIDtb);
            Controls.Add(label4);
            Controls.Add(nametb);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CreateEditForm";
            Text = "CreateEditForm";
            ((System.ComponentModel.ISupportInitialize)togglePass).EndInit();
            ((System.ComponentModel.ISupportInitialize)toggleConfPass).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox nametb;
        private TextBox schoolIDtb;
        private TextBox sectiontb;
        private TextBox emailtb;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox confpasstb;
        private TextBox passtb;
        private TextBox usernametb;
        private Label id;
        private Button cancelbtn;
        private Button savebtn;
        private Label titlelbl;
        private PictureBox togglePass;
        private PictureBox toggleConfPass;
    }
}