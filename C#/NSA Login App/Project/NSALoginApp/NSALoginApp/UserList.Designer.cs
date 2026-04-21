namespace NSALoginApp
{
    partial class UserList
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
            CadetList = new DataGridView();
            panel2 = new Panel();
            exit = new Label();
            delete = new Label();
            edit = new Label();
            add = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)CadetList).BeginInit();
            panel2.SuspendLayout();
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
            // CadetList
            // 
            CadetList.AllowUserToAddRows = false;
            CadetList.AllowUserToResizeRows = false;
            CadetList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            CadetList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CadetList.BackgroundColor = SystemColors.Control;
            CadetList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CadetList.GridColor = SystemColors.ControlDark;
            CadetList.Location = new Point(226, 47);
            CadetList.MultiSelect = false;
            CadetList.Name = "CadetList";
            CadetList.RowHeadersVisible = false;
            CadetList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CadetList.Size = new Size(832, 541);
            CadetList.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = SystemColors.HotTrack;
            panel2.Controls.Add(exit);
            panel2.Controls.Add(delete);
            panel2.Controls.Add(edit);
            panel2.Controls.Add(add);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(0, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(208, 577);
            panel2.TabIndex = 3;
            // 
            // exit
            // 
            exit.AutoSize = true;
            exit.Font = new Font("Segoe UI", 12F);
            exit.ForeColor = Color.White;
            exit.Location = new Point(158, 292);
            exit.Name = "exit";
            exit.Size = new Size(34, 21);
            exit.TabIndex = 11;
            exit.Text = "Exit";
            exit.Click += exit_Click;
            // 
            // delete
            // 
            delete.AutoSize = true;
            delete.Font = new Font("Segoe UI", 12F);
            delete.ForeColor = Color.White;
            delete.Location = new Point(102, 253);
            delete.Name = "delete";
            delete.Size = new Size(90, 21);
            delete.TabIndex = 10;
            delete.Text = "Delete User";
            delete.Click += delete_Click;
            // 
            // edit
            // 
            edit.AutoSize = true;
            edit.Font = new Font("Segoe UI", 12F);
            edit.ForeColor = Color.White;
            edit.Location = new Point(120, 215);
            edit.Name = "edit";
            edit.Size = new Size(72, 21);
            edit.TabIndex = 9;
            edit.Text = "Edit User";
            edit.Click += edit_Click;
            // 
            // add
            // 
            add.AutoSize = true;
            add.Font = new Font("Segoe UI", 12F);
            add.ForeColor = Color.White;
            add.Location = new Point(118, 179);
            add.Name = "add";
            add.Size = new Size(74, 21);
            add.TabIndex = 7;
            add.Text = "Add User";
            add.Click += add_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(122, 19);
            label5.Name = "label5";
            label5.Size = new Size(70, 21);
            label5.TabIndex = 6;
            label5.Text = "User List";
            // 
            // UserList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 600);
            Controls.Add(panel2);
            Controls.Add(CadetList);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UserList";
            Text = "UserList";
            Load += UserList_Load;
            ((System.ComponentModel.ISupportInitialize)CadetList).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView CadetList;
        private Panel panel2;
        private Label edit;
        private Label add;
        private Label label5;
        private Label delete;
        private Label exit;
    }
}