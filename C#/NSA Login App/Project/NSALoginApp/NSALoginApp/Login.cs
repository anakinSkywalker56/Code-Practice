using System.Diagnostics;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using NSALoginApp.Models;
using NSALoginApp.Repositories;

namespace NSALoginApp
{
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            /*
            username.KeyDown += EnterKeyPress;
            password.KeyDown += EnterKeyPress;
            LoginBtn.Click += LoginBtn_Click;

            Controls.Add(username);
            Controls.Add(password);
            Controls.Add(LoginBtn);
            */
        }

        /*
        private void EnterKeyPress(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginBtn.PerformClick(); // Simulates button click
            }
        }
        */

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            /*
            // Secret Close Command

            use only when termination is NECESSARY
            app should stay open as much as possible
            so cadets won't have to keep reopening the program
            or accidentally terminating it, leading to login issues

             */
            if (username.Text == "close" && password.Text == "abc@123")
            {
                Close();
                return;
            }

            // secret admin user

            /*
            Admin User can:
                - monitor all logs, IN and OUT
                - perform maintenance
                - add, edit, and delete users
                    - name
                    - id num
                    - gmail
                    - username*
                    - password*
                    - and other information

             */
            if (username.Text == "@adm1n!" && password.Text == "abc@123")
            {
                AdminPage adminPage = new AdminPage();
                adminPage.Show();
                return;
            }

            var repo = new ClientRepository();
            var clients = repo.existInDB(username.Text, password.Text);

            if (clients) {
                Debug.WriteLine("Yes it exists in DB!!");
                Client client = new Client();
                client.username = username.Text;
                client.passwordHash = password.Text;

                repo.CreateLogin(client);
                return;
            }

            MessageBox.Show("No such user exists", "Invalid entry", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        

        private void togglePass_Click(object sender, EventArgs e)
        {
            password.PasswordChar = password.PasswordChar == '\0' ? '•' : '\0';
        }
    }
}
