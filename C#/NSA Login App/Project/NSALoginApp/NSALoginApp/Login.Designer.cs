
namespace NSALoginApp
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            togglePass = new PictureBox();
            LoginBtn = new Button();
            label6 = new Label();
            label5 = new Label();
            password = new TextBox();
            username = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)togglePass).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = SystemColors.Highlight;
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1072, 28);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(350, 95);
            label1.Name = "label1";
            label1.Size = new Size(370, 46);
            label1.TabIndex = 1;
            label1.Text = "University of Cebu - LapuLapu and Mandaue\r\n";
            label1.TextAlign = ContentAlignment.BottomCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(350, 125);
            label2.Name = "label2";
            label2.Size = new Size(370, 28);
            label2.TabIndex = 2;
            label2.Text = "A.C. Cortes Ave., Looc Mandaue";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 25F);
            label3.Location = new Point(183, 203);
            label3.Name = "label3";
            label3.Size = new Size(718, 125);
            label3.TabIndex = 3;
            label3.Text = "UCLM NSA | Quarter Deck Operation | Digital Log Monitoring System\r\n";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(127, 63);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(227, 117);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(726, 63);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(209, 117);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = SystemColors.Highlight;
            panel2.Controls.Add(togglePass);
            panel2.Controls.Add(LoginBtn);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(password);
            panel2.Controls.Add(username);
            panel2.Location = new Point(296, 335);
            panel2.Name = "panel2";
            panel2.Size = new Size(501, 231);
            panel2.TabIndex = 1;
            // 
            // togglePass
            // 
            togglePass.Image = (Image)resources.GetObject("togglePass.Image");
            togglePass.Location = new Point(437, 101);
            togglePass.Name = "togglePass";
            togglePass.Size = new Size(24, 25);
            togglePass.SizeMode = PictureBoxSizeMode.StretchImage;
            togglePass.TabIndex = 7;
            togglePass.TabStop = false;
            togglePass.Click += togglePass_Click;
            // 
            // LoginBtn
            // 
            LoginBtn.BackColor = SystemColors.Highlight;
            LoginBtn.Cursor = Cursors.Hand;
            LoginBtn.FlatAppearance.BorderColor = Color.White;
            LoginBtn.FlatStyle = FlatStyle.Flat;
            LoginBtn.Font = new Font("Segoe UI", 12F);
            LoginBtn.ForeColor = Color.White;
            LoginBtn.Location = new Point(345, 158);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(94, 42);
            LoginBtn.TabIndex = 7;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = false;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(52, 105);
            label6.Name = "label6";
            label6.Size = new Size(76, 21);
            label6.TabIndex = 6;
            label6.Text = "Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(52, 51);
            label5.Name = "label5";
            label5.Size = new Size(81, 21);
            label5.TabIndex = 5;
            label5.Text = "Username";
            // 
            // password
            // 
            password.Location = new Point(140, 103);
            password.Name = "password";
            password.PasswordChar = '•';
            password.PlaceholderText = "Enter password...";
            password.Size = new Size(291, 23);
            password.TabIndex = 3;
            // 
            // username
            // 
            username.Location = new Point(139, 49);
            username.Name = "username";
            username.PlaceholderText = "Enter username...";
            username.Size = new Size(291, 23);
            username.TabIndex = 2;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 600);
            Controls.Add(panel2);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)togglePass).EndInit();
            ResumeLayout(false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private TextBox username;
        private TextBox password;
        private Label label5;
        private Label label6;
        private Button LoginBtn;
        private PictureBox togglePass;
    }
}
