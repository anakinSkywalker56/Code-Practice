using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NSALoginApp.Models;
using NSALoginApp.Repositories;
using System.Xml.Linq;
using System.Diagnostics;

namespace NSALoginApp
{
    public partial class CreateEditForm : Form
    {
        public CreateEditForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void togglePass_Click(object sender, EventArgs e)
        {
            passtb.PasswordChar = passtb.PasswordChar == '\0' ? '•' : '\0';
        }

        private void toggleConfPass_Click(object sender, EventArgs e)
        {
            confpasstb.PasswordChar = confpasstb.PasswordChar == '\0' ? '•' : '\0';
        }

        public void EditClient(Client client)
        {
            this.Text = "Edit Client";
            this.titlelbl.Text = "Edit Client";

            this.id.Text = "" + client.id;
            this.nametb.Text = client.cadetName;
            this.schoolIDtb.Text = client.schoolIDNum;
            this.sectiontb.Text = client.section;
            this.emailtb.Text = client.email;
            this.usernametb.Text = client.username;

            this.clientId = client.id;
        }

        private int clientId;

        private void savebtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nametb.Text) ||
                    string.IsNullOrWhiteSpace(schoolIDtb.Text) ||
                    string.IsNullOrWhiteSpace(sectiontb.Text) ||
                    string.IsNullOrWhiteSpace(emailtb.Text) ||
                    string.IsNullOrWhiteSpace(usernametb.Text) ||
                    string.IsNullOrWhiteSpace(passtb.Text) ||
                    string.IsNullOrWhiteSpace(confpasstb.Text))
                {
                    MessageBox.Show("Please fill in all the required fields", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Client client = new Client();
                client.id = this.clientId;
                client.cadetName = this.nametb.Text;
                client.schoolIDNum = this.schoolIDtb.Text;
                client.section = this.sectiontb.Text;
                client.email = this.emailtb.Text;
                client.username = this.usernametb.Text;

                if (passtb.Text == confpasstb.Text) { 
                    client.passwordHash = this.passtb.Text;
                }

                var repo = new ClientRepository();

                if (client.id == 0)
                {
                    repo.CreateClient(client);
                }
                else
                {
                    Debug.WriteLine("INSIDE UPDATE");
                    repo.UpdateClient(client);
                }


                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine("TAN AW ARI : " + ex.ToString());
            }
        }
    }
}
