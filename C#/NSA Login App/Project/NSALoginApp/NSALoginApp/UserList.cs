using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NSALoginApp.Repositories;

namespace NSALoginApp
{
    public partial class UserList : Form
    {
        public UserList()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            ReadClients();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void add_Click(object sender, EventArgs e)
        {
            CreateEditForm form = new CreateEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                ReadClients();
            }
        }



        private void edit_Click(object sender, EventArgs e)
        {
            var val = this.CadetList.SelectedRows[0].Cells[0].Value.ToString();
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



        private void UserList_Load(object sender, EventArgs e)
        {

        }


        private void ReadClients()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("School ID");
            dataTable.Columns.Add("Section");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("Username");
            dataTable.Columns.Add("Created at");

            var repo = new ClientRepository();
            var clients = repo.GetClients();

            foreach (var client in clients)
            {
                var row = dataTable.NewRow();
                row["ID"] = client.id;
                row["Name"] = client.cadetName;
                row["School ID"] = client.schoolIDNum;
                row["Section"] = client.section;
                row["Email"] = client.email;
                row["Username"] = client.username;
                row["Created at"] = client.created_at;

                dataTable.Rows.Add(row);
            }

            this.CadetList.DataSource = dataTable;
        }

        private void delete_Click(object sender, EventArgs e)
        {
            var val = this.CadetList.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int clientId = int.Parse(val);

            DialogResult dialogResult =
                MessageBox.Show("Are you sure you want to delete user permanently?"
                , "Delete Cadet", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            var repo = new ClientRepository();
            repo.DeleteClient(clientId);

            ReadClients();
        }
    }
}
