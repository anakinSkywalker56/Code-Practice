using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DinnerReservation.Repositories;

namespace DinnerReservation
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            ReadClients();
        }

        private void ReadClients()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("Contact");
            dataTable.Columns.Add("Schedule");
            dataTable.Columns.Add("Table Number");
            dataTable.Columns.Add("Date");

            var repo = new ClientRepository();
            var clients = repo.GetClients();

            foreach (var client in clients)
            {
                var row = dataTable.NewRow();

                row["ID"] = client.reservationID;
                row["Name"] = client.reservationName;
                row["Email"] = client.email;
                row["Contact"] = client.contact;
                row["Schedule"] = client.schedule;
                row["Table Number"] = client.tableNum;
                row["Date"] = client.created_at;

                dataTable.Rows.Add(row);
            }

            

        }










        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
