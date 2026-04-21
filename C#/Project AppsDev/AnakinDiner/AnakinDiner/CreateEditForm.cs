using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AnakinDiner.Models;
using AnakinDiner.Repositories;

namespace AnakinDiner
{
    public partial class CreateEditForm : Form
    {
        public CreateEditForm()
        {
            InitializeComponent();
            this.DialogResult = DialogResult.Cancel;
        }

        private void CreateEditForm_Load(object sender, EventArgs e)
        {

        }

        private int clientId = 0;

        public void EditClient(Client client)
        {
            this.Text = "Edit Client";
            this.Title.Text = "Edit Client";

            this.Id.Text = "" + client.id;
            this.NameTB.Text = client.nameReserve;
            this.EmailTB.Text = client.email;
            this.ContactTB.Text = client.contact;
            this.TableTB.Text = client.tableNum;
            this.Sched.Text = client.schedule;

            this.clientId = client.id;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Client client = new Client();
                client.id = this.clientId;
                client.nameReserve = this.NameTB.Text;
                client.email = this.EmailTB.Text;
                client.contact = this.ContactTB.Text;
                client.tableNum = this.TableTB.Text;
                client.schedule = this.Sched.Text;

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

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
