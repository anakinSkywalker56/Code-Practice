namespace SQLTest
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
            btnAddReserve = new Button();
            btnEditReserve = new Button();
            btnDelete = new Button();
            clientsTable = new DataGridView();
            panel1 = new Panel();
            shutdown = new PictureBox();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)clientsTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)shutdown).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(1161, 36);
            label1.TabIndex = 0;
            label1.Text = "List of Reservations";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnAddReserve
            // 
            btnAddReserve.BackColor = Color.Red;
            btnAddReserve.Cursor = Cursors.Hand;
            btnAddReserve.FlatAppearance.BorderSize = 0;
            btnAddReserve.FlatStyle = FlatStyle.Flat;
            btnAddReserve.Font = new Font("Segoe UI", 10F);
            btnAddReserve.ForeColor = SystemColors.Control;
            btnAddReserve.Location = new Point(12, 69);
            btnAddReserve.Name = "btnAddReserve";
            btnAddReserve.Size = new Size(142, 38);
            btnAddReserve.TabIndex = 1;
            btnAddReserve.Text = "Add Reservation";
            btnAddReserve.UseVisualStyleBackColor = false;
            btnAddReserve.Click += btnAddReserve_Click;
            // 
            // btnEditReserve
            // 
            btnEditReserve.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditReserve.BackColor = Color.Red;
            btnEditReserve.Cursor = Cursors.Hand;
            btnEditReserve.FlatAppearance.BorderSize = 0;
            btnEditReserve.FlatStyle = FlatStyle.Flat;
            btnEditReserve.Font = new Font("Segoe UI", 10F);
            btnEditReserve.ForeColor = SystemColors.Control;
            btnEditReserve.Location = new Point(936, 69);
            btnEditReserve.Name = "btnEditReserve";
            btnEditReserve.Size = new Size(142, 38);
            btnEditReserve.TabIndex = 2;
            btnEditReserve.Text = "Edit Reservation";
            btnEditReserve.UseVisualStyleBackColor = false;
            btnEditReserve.Click += btnEditReserve_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.Red;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = SystemColors.Control;
            btnDelete.Location = new Point(1084, 69);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 38);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // clientsTable
            // 
            clientsTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            clientsTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            clientsTable.BackgroundColor = SystemColors.Control;
            clientsTable.BorderStyle = BorderStyle.None;
            clientsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            clientsTable.GridColor = Color.Snow;
            clientsTable.Location = new Point(12, 122);
            clientsTable.MultiSelect = false;
            clientsTable.Name = "clientsTable";
            clientsTable.RowHeadersVisible = false;
            clientsTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            clientsTable.Size = new Size(1161, 316);
            clientsTable.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Red;
            panel1.Location = new Point(-1, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1190, 18);
            panel1.TabIndex = 5;
            // 
            // shutdown
            // 
            shutdown.Image = (Image)resources.GetObject("shutdown.Image");
            shutdown.Location = new Point(1120, 30);
            shutdown.Name = "shutdown";
            shutdown.Size = new Size(32, 33);
            shutdown.SizeMode = PictureBoxSizeMode.StretchImage;
            shutdown.TabIndex = 6;
            shutdown.TabStop = false;
            shutdown.Click += shutdown_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.Red;
            panel2.Location = new Point(12, 111);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1161, 1);
            panel2.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1185, 450);
            Controls.Add(panel2);
            Controls.Add(shutdown);
            Controls.Add(panel1);
            Controls.Add(clientsTable);
            Controls.Add(btnDelete);
            Controls.Add(btnEditReserve);
            Controls.Add(btnAddReserve);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "ReservationManager";
            ((System.ComponentModel.ISupportInitialize)clientsTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)shutdown).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnAddReserve;
        private Button btnEditReserve;
        private Button btnDelete;
        private DataGridView clientsTable;
        private Panel panel1;
        private PictureBox shutdown;
        private Panel panel2;
    }
}
