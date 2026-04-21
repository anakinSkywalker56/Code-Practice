using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NSALoginApp.Repositories;

namespace NSALoginApp
{
    public partial class AdminPage : Form
    {
        public AdminPage()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            ReadClients();
            ReadClients1();
        }


        private void Logout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void view_Click(object sender, EventArgs e)
        {
            UserList window = new UserList();
            window.Show();
        }

        private void ReadClients()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Section");
            dataTable.Columns.Add("Created at");

            var repo = new ClientRepository();
            var clients = repo.GetLogin();

            foreach (var client in clients)
            {
                var row = dataTable.NewRow();
                row["ID"] = client.id;
                row["Name"] = client.cadetName;
                row["Section"] = client.section;
                row["Created at"] = client.created_at;

                dataTable.Rows.Add(row);
            }

            this.LoginTable.DataSource = dataTable;
        }

        private void ReadClients1()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Section");
            dataTable.Columns.Add("Created at");

            var repo = new ClientRepository();
            var clients = repo.GetLogin();

            foreach (var client in clients)
            {
                var row = dataTable.NewRow();
                row["ID"] = client.id;
                row["Name"] = client.cadetName;
                row["Section"] = client.section;
                row["Created at"] = client.created_at;

                dataTable.Rows.Add(row);
            }

            this.LogoutTable.DataSource = dataTable;
        }
    }
}
