using DinnerReservation.Models;
using DinnerReservation.Repositories;
using System.Data;

namespace DinnerReservation
{
    public partial class Form1 : Form
    {
        

        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private int clientID = 0;


        private void NextButton_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            client.reservationID = this.clientID;
            client.reservationName = this.NameTextBox.Text;
            client.email = this.EmailTextBox.Text;
            client.contact = this.ContactTextBox.Text;
            client.schedule = this.SchedulePicker.Text;

            

            MessageBox.Show(NameTextBox.Text + EmailTextBox.Text + ContactTextBox.Text + SchedulePicker.Text);
            Form2 targetForm = new Form2();

            targetForm.Show();
            Hide();
        }
    }
}
/*
░█████╗░███╗░░██╗░█████╗░██╗░░██╗██╗███╗░░██╗██╗░██████╗  ██████╗░██╗███╗░░██╗███╗░░██╗███████╗██████╗░
██╔══██╗████╗░██║██╔══██╗██║░██╔╝██║████╗░██║╚█║██╔════╝  ██╔══██╗██║████╗░██║████╗░██║██╔════╝██╔══██╗
███████║██╔██╗██║███████║█████═╝░██║██╔██╗██║░╚╝╚█████╗░  ██║░░██║██║██╔██╗██║██╔██╗██║█████╗░░██████╔╝
██╔══██║██║╚████║██╔══██║██╔═██╗░██║██║╚████║░░░░╚═══██╗  ██║░░██║██║██║╚████║██║╚████║██╔══╝░░██╔══██╗
██║░░██║██║░╚███║██║░░██║██║░╚██╗██║██║░╚███║░░░██████╔╝  ██████╔╝██║██║░╚███║██║░╚███║███████╗██║░░██║
╚═╝░░╚═╝╚═╝░░╚══╝╚═╝░░╚═╝╚═╝░░╚═╝╚═╝╚═╝░░╚══╝░░░╚═════╝░  ╚═════╝░╚═╝╚═╝░░╚══╝╚═╝░░╚══╝╚══════╝╚═╝░░╚═╝

██████╗░███████╗░██████╗███████╗██████╗░██╗░░░██╗░█████╗░████████╗██╗░█████╗░███╗░░██╗
██╔══██╗██╔════╝██╔════╝██╔════╝██╔══██╗██║░░░██║██╔══██╗╚══██╔══╝██║██╔══██╗████╗░██║
██████╔╝█████╗░░╚█████╗░█████╗░░██████╔╝╚██╗░██╔╝███████║░░░██║░░░██║██║░░██║██╔██╗██║
██╔══██╗██╔══╝░░░╚═══██╗██╔══╝░░██╔══██╗░╚████╔╝░██╔══██║░░░██║░░░██║██║░░██║██║╚████║
██║░░██║███████╗██████╔╝███████╗██║░░██║░░╚██╔╝░░██║░░██║░░░██║░░░██║╚█████╔╝██║░╚███║
╚═╝░░╚═╝╚══════╝╚═════╝░╚══════╝╚═╝░░╚═╝░░░╚═╝░░░╚═╝░░╚═╝░░░╚═╝░░░╚═╝░╚════╝░╚═╝░░╚══╝
 */