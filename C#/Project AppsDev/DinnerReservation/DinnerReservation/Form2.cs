using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DinnerReservation.Models;
using DinnerReservation.Repositories;

namespace DinnerReservation
{
    public partial class Form2 : Form
    {
        private Panel activepanel;
        private int number;
        public Form2()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            client.tableNum = "" + number;

            var repo = new ClientRepository();

            if (client.reservationID == 0)
            {
                repo.CreateClient(client);
            }
            else
            {
                repo.UpdateClient(client);
            }

            Form3 targetForm = new Form3();

            targetForm.Show();
            Hide();
        }

        private void Table1_Click(object sender, EventArgs e)
        {
            Panel clicked = panel1;
            /*
             if (reserved == true) in database.... make this red and unselectable, 
             displays a message dialog box 
            "Already Reserved, please select another"
             */
            if (activepanel != null) { 
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 1;
        }

        private void Table2_Click(object sender, EventArgs e)
        {
            Panel clicked = panel2;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 2;
        }

        private void Table3_Click(object sender, EventArgs e)
        {
            Panel clicked = panel3;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 3;
        }

        private void Table4_Click(object sender, EventArgs e)
        {
            Panel clicked = panel6;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 4;
        }

        private void Table5_Click(object sender, EventArgs e)
        {
            Panel clicked = panel5;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 5;
        }

        private void Table6_Click(object sender, EventArgs e)
        {
            Panel clicked = panel4;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 6;
        }

        private void Table7_Click(object sender, EventArgs e)
        {
            Panel clicked = panel9;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 7;
        }

        private void Table8_Click(object sender, EventArgs e)
        {
            Panel clicked = panel8;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 8;
        }

        private void Table9_Click(object sender, EventArgs e)
        {
            Panel clicked = panel7;
            if (activepanel != null)
            {
                activepanel.BackColor = Color.Lime;
            }
            clicked.BackColor = Color.Yellow;
            activepanel = clicked;
            number = 9;
        }

        private void label11_Click(object sender, EventArgs e)
        {


            Form1 targetForm = new Form1();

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