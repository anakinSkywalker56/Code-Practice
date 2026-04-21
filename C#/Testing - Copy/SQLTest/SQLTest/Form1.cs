using System.Data;
using System.Diagnostics;
using SQLTest.Repositories;

namespace SQLTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            ReadClients();
        }
        public void HideAddButton()
        {
            btnAddReserve.Visible = false; // Assuming 'addButton' is the button name
        }
        public void HideEditButton()
        {
            btnEditReserve.Visible = false; // Assuming 'addButton' is the button name
        }
        public void HideDeleteButton()
        {
            btnDelete.Visible = false; // Assuming 'addButton' is the button name
        }
        private void ReadClients()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Borrower's Name");
            dataTable.Columns.Add("Instructor's Name");
            dataTable.Columns.Add("Subjects");
            dataTable.Columns.Add("Schedule");
            dataTable.Columns.Add("Date");

            var repo = new ClientRepository();
            var clients = repo.GetClients();

            foreach (var client in clients)
            {
                var row = dataTable.NewRow();

                row["ID"] = client.id;
                row["Borrower's Name"] = client.nameReservation;
                row["Instructor's Name"] = client.instructorName;
                row["Subjects"] = client.subjects;
                row["Schedule"] = client.schedule; ;
                row["Date"] = client.created_at;

                dataTable.Rows.Add(row);
            }

            this.clientsTable.DataSource = dataTable;

        }

        private void btnAddReserve_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("Hello");
            CreateEditForm form = new CreateEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                ReadClients();
            }
        }

        private void btnEditReserve_Click(object sender, EventArgs e)
        {
            var val = this.clientsTable.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;
            int clientId = int.Parse(val);

            var repo = new ClientRepository();
            var client = repo.GetClient(clientId);
            if (client == null) return;

            CreateEditForm form = new CreateEditForm();
            form.EditClient(client);
            if (form.ShowDialog() == DialogResult.OK)
            {

                ReadClients();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var val = this.clientsTable.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int clientId = int.Parse(val);

            DialogResult dialogResult =
                MessageBox.Show("Are you sure you want to delete this reservation?"
                , "Delete Client", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            var repo = new ClientRepository();
            repo.DeleteClient(clientId);

            ReadClients();
        }

        private void shutdown_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void clientsTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
