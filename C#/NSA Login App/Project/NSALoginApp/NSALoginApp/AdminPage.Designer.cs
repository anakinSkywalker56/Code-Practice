
namespace NSALoginApp
{
    partial class AdminPage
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
            panel1 = new Panel();
            panel2 = new Panel();
            logout = new Label();
            view = new Label();
            label5 = new Label();
            LoginTable = new DataGridView();
            LogoutTable = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            label8 = new Label();
            comboBox2 = new ComboBox();
            label9 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LoginTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LogoutTable).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = SystemColors.Highlight;
            panel1.Location = new Point(-11, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1088, 28);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = SystemColors.HotTrack;
            panel2.Controls.Add(logout);
            panel2.Controls.Add(view);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(0, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(208, 577);
            panel2.TabIndex = 2;
            // 
            // logout
            // 
            logout.AutoSize = true;
            logout.Font = new Font("Segoe UI", 12F);
            logout.ForeColor = Color.White;
            logout.Location = new Point(133, 213);
            logout.Name = "logout";
            logout.Size = new Size(59, 21);
            logout.TabIndex = 9;
            logout.Text = "Logout";
            logout.Click += Logout_Click;
            // 
            // view
            // 
            view.AutoSize = true;
            view.Font = new Font("Segoe UI", 12F);
            view.ForeColor = Color.White;
            view.Location = new Point(84, 167);
            view.Name = "view";
            view.Size = new Size(108, 21);
            view.TabIndex = 7;
            view.Text = "View User List";
            view.Click += view_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(97, 19);
            label5.Name = "label5";
            label5.Size = new Size(95, 21);
            label5.TabIndex = 6;
            label5.Text = "Admin Tools";
            // 
            // LoginTable
            // 
            LoginTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LoginTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            LoginTable.BackgroundColor = SystemColors.Control;
            LoginTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            LoginTable.Location = new Point(225, 180);
            LoginTable.MultiSelect = false;
            LoginTable.Name = "LoginTable";
            LoginTable.RowHeadersVisible = false;
            LoginTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            LoginTable.Size = new Size(407, 408);
            LoginTable.TabIndex = 3;
            // 
            // LogoutTable
            // 
            LogoutTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            LogoutTable.BackgroundColor = SystemColors.Control;
            LogoutTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            LogoutTable.Location = new Point(651, 180);
            LogoutTable.Name = "LogoutTable";
            LogoutTable.Size = new Size(407, 408);
            LogoutTable.TabIndex = 4;
            LogoutTable.CellContentClick += dataGridView2_CellContentClick;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(225, 46);
            label3.Name = "label3";
            label3.Size = new Size(100, 48);
            label3.TabIndex = 5;
            label3.Text = "Logs";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 20F);
            label4.Location = new Point(217, 129);
            label4.Name = "label4";
            label4.Size = new Size(100, 48);
            label4.TabIndex = 6;
            label4.Text = "In";
            label4.TextAlign = ContentAlignment.BottomLeft;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 20F);
            label6.Location = new Point(643, 129);
            label6.Name = "label6";
            label6.Size = new Size(100, 48);
            label6.TabIndex = 7;
            label6.Text = "Out";
            label6.TextAlign = ContentAlignment.BottomLeft;
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(281, 146);
            label7.Name = "label7";
            label7.Size = new Size(63, 28);
            label7.TabIndex = 8;
            label7.Text = "Name";
            label7.TextAlign = ContentAlignment.BottomLeft;
            label7.Click += label7_Click;
            // 
            // comboBox1
            // 
            comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(334, 151);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 10;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(459, 149);
            label2.Name = "label2";
            label2.Size = new Size(63, 28);
            label2.TabIndex = 11;
            label2.Text = "Date";
            label2.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "MM/dd/yyyy";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(502, 154);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(130, 23);
            dateTimePicker1.TabIndex = 12;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CustomFormat = "MM/dd/yyyy";
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Location = new Point(928, 154);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(130, 23);
            dateTimePicker2.TabIndex = 16;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(885, 149);
            label8.Name = "label8";
            label8.Size = new Size(63, 28);
            label8.TabIndex = 15;
            label8.Text = "Date";
            label8.TextAlign = ContentAlignment.BottomLeft;
            // 
            // comboBox2
            // 
            comboBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox2.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(760, 151);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 14;
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI", 12F);
            label9.Location = new Point(707, 146);
            label9.Name = "label9";
            label9.Size = new Size(63, 28);
            label9.TabIndex = 13;
            label9.Text = "Name";
            label9.TextAlign = ContentAlignment.BottomLeft;
            // 
            // AdminPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 600);
            Controls.Add(dateTimePicker2);
            Controls.Add(label8);
            Controls.Add(comboBox2);
            Controls.Add(label9);
            Controls.Add(dateTimePicker1);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(LogoutTable);
            Controls.Add(LoginTable);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminPage";
            Text = "UserPage";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)LoginTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)LogoutTable).EndInit();
            ResumeLayout(false);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label view;
        private Label label5;
        private DataGridView LoginTable;
        private DataGridView LogoutTable;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label logout;
        private ComboBox comboBox1;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private Label label8;
        private ComboBox comboBox2;
        private Label label9;
    }
}