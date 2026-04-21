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
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using SQLTest.Models;
using SQLTest.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SQLTest
{
    public partial class CreateEditForm : Form
    {
        private readonly string connectionString = "Data Source=localhost\\sqlexpress;Initial Catalog=winformdb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public CreateEditForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.DialogResult = DialogResult.Cancel; 
            
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Client client = new Client();
            for (int i = 1; i <= 9; i++)
            {
                if (checker(dpSched.Text, i.ToString()))
                {
                    switch (i)
                    {
                        case 1:
                            button1.Enabled = false;
                            button1.BackColor = Color.Red;
                            break;
                        case 2:
                            button2.Enabled = false;
                            button2.BackColor = Color.Red;
                            break;
                        case 3:
                            button3.Enabled = false;
                            button3.BackColor = Color.Red;
                            break;
                        case 4:
                            button4.Enabled = false;
                            button4.BackColor = Color.Red;
                            break;
                        case 5:
                            button5.Enabled = false;
                            button5.BackColor = Color.Red;
                            break;
                        case 6:
                            button6.Enabled = false;
                            button6.BackColor = Color.Red;
                            break;
                        case 7:
                            button7.Enabled = false;
                            button7.BackColor = Color.Red;
                            break;
                        case 8:
                            button8.Enabled = false;
                            button8.BackColor = Color.Red;
                            break;
                        case 9:
                            button9.Enabled = false;
                            button9.BackColor = Color.Red;
                            break;

                    }
                }

            }
        }

        private int clientId = 0;
        private int table = 0;
        private Button activeButton;

        public void EditClient(Client client)
        {
            this.Text = "Edit Client";
            this.lbTitle.Text = "Edit Client";

            this.lbID.Text = "" + client.id;
            this.tbName.Text = client.nameReservation;
            this.tbEmail.Text = client.email;
            this.tbContact.Text = client.contact;
            this.dpSched.Text = client.schedule;
            //this.tbTableNumber.Text = client.tableNum;

            this.clientId = client.id;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbName.Text) ||
                    string.IsNullOrWhiteSpace(tbEmail.Text) ||
                    string.IsNullOrWhiteSpace(tbContact.Text) ||
                    string.IsNullOrWhiteSpace(dpSched.Text) ||
                    table.ToString() == "0" )
                {
                    MessageBox.Show("Please fill in all the required fields, or select an available table", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Client client = new Client();
                client.id = this.clientId;
                client.nameReservation = this.tbName.Text;
                client.email = this.tbEmail.Text;
                client.contact = this.tbContact.Text;
                client.schedule = this.dpSched.Text;
                client.tableNum = "" + this.table;

                var repo = new ClientRepository();

                if (client.id == 0)
                {
                    repo.CreateClient(client);
                }
                else
                {
                    repo.UpdateClient(client);
                }


                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine("TAN AW ARI : " + ex.ToString());
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void TableButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Debug.WriteLine("button.click!! " + button.Name);
            
            
            
            if (button.BackColor == Color.Red) return;
            if(activeButton != null) activeButton.BackColor = Color.White;
            activeButton = button;
            activeButton.BackColor = Color.Lime;
            
           
      
            switch (button.Name)
            {
                case "button1":
                    table = 1;
                    break;
                case "button2":
                    table = 2;
                    break;
                case "button3":
                    table= 3;
                    break;
                case "button4":
                    table= 4;
                    break;
                case "button5":
                    table= 5;
                    break;
                case "button6":
                    table= 6;
                    break;
                case "button7":
                    table= 7;
                    break;
                case "button8":
                    table= 8;
                    break;
                case "button9":
                    table= 9;
                    break;
            }
        }

        public bool checker(string schedule, string tableNum)
        {
            string sql = "SELECT COUNT(*) FROM clients WHERE tableNum=@tableNum AND schedule=@schedule";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    try
                    {

                        command.Parameters.AddWithValue("@tableNum", tableNum);
                        command.Parameters.AddWithValue("@schedule", schedule);

                        connection.Open();


                        int count = (int)command.ExecuteScalar();
                        Debug.WriteLine(count);
                        Debug.WriteLine(schedule);
                        if (count > 0) { return true; }
                    }
                    catch(Exception e)
                    {
                        Debug.WriteLine(e.ToString());
                    }
                }
            }
            return false;
        }
    }
}

