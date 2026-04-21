using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SQLTest.Models;

namespace SQLTest.Repositories
{
    public class ClientRepository
    {
        private readonly string connectionString = "Data Source=localhost\\sqlexpress;Initial Catalog=winformdb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public List<Client> GetClients() 
        {
            var clients = new List<Client>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM clients ORDER BY id DESC";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Client client = new Client();
                                client.id = reader.GetInt32(0);
                                client.nameReservation = reader.GetString(1);
                                client.email = reader.GetString(2);
                                client.contact = reader.GetString(3);
                                client.schedule = reader.GetString(4);
                                client.tableNum = reader.GetString(5);
                                client.created_at = reader.GetDateTime(6).ToString();

                                clients.Add(client); 
                            }
                        }
                    }
                }
            }
            catch (Exception e) 
            { 
                Console.WriteLine("Exception: " + e.ToString());
            }

            return clients;
        }

        public Client? GetClient(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM clients WHERE id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                Client client = new Client();
                                client.id = reader.GetInt32(0);
                                client.nameReservation = reader.GetString(1);
                                client.email = reader.GetString(2);
                                client.contact = reader.GetString(3);
                                client.schedule = reader.GetString(4);
                                client.tableNum = reader.GetString(5);
                                client.created_at = reader.GetDateTime(6).ToString();

                                return client;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return null;
        }

        public void CreateClient(Client client)
        {
            try
            {
                if (checker(client.schedule, client.tableNum)) {
                    MessageBox.Show("Table already reserved, please select another!","Cannot Reserve!" ,MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return; 
                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO clients " +
                                 "(nameReservation, email, contact, schedule, tableNum) VALUES" +
                                 "(@nameReservation, @email, @contact, @schedule, @tableNum);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nameReservation", client.nameReservation);
                        command.Parameters.AddWithValue("@email", client.email);
                        command.Parameters.AddWithValue("@contact", client.contact);
                        command.Parameters.AddWithValue("@schedule", client.schedule);
                        command.Parameters.AddWithValue("@tableNum", client.tableNum);

                        command.ExecuteNonQuery();
                    }
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception " + ex.ToString());
            }
        }


        public void UpdateClient(Client client)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "UPDATE clients " +
                                 "SET nameReservation=@nameReservation, email=@email, " +
                                 "contact=@contact, schedule=@schedule, tableNum=@tableNum " +
                                 "WHERE id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nameReservation", client.nameReservation);
                        command.Parameters.AddWithValue("@email", client.email);
                        command.Parameters.AddWithValue("@contact", client.contact);
                        command.Parameters.AddWithValue("@schedule", client.schedule);
                        command.Parameters.AddWithValue("@tableNum", client.tableNum);
                        command.Parameters.AddWithValue("@id", client.id);


                        Debug.WriteLine(client.id);
                        Debug.WriteLine(client.nameReservation);
                        Debug.WriteLine(client.email);
                        Debug.WriteLine(client.contact);
                        Debug.WriteLine(client.schedule);
                        Debug.WriteLine(client.tableNum);
                        command.ExecuteNonQuery();
                        Debug.WriteLine("Sheesh, debugging");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.ToString());
                
            }
        }

        public void DeleteClient(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM clients WHERE id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch(Exception e) 
            { 
                Console.WriteLine("Exception: " + e.ToString()); 
            }
        }

        public bool checker(String schedule, String tableNum)
        {
            String sql = "SELECT COUNT(*) FROM clients WHERE tableNum=@tableNum AND schedule=@schedule";
            
            using (SqlConnection connection = new SqlConnection(connectionString)) {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@tableNum", tableNum);
                    command.Parameters.AddWithValue("@schedule", schedule);

                    connection.Open();
                    
                    
                    int count = (int) command.ExecuteScalar();
                    if(count > 0) { return true; }
                }
            }
            return false;
        }
    }
}
