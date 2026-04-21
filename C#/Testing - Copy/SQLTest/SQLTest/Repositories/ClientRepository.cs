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
        private readonly string connectionString = "Data Source=localhost\\sqlexpress;Initial Catalog=ErikaSamsonDB;Integrated Security=True;Trust Server Certificate=True";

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
                                client.instructorName = reader.GetString(2);
                                client.subjects = reader.GetString(3);
                                client.schedule = reader.GetString(4);
                                client.created_at = reader.GetDateTime(5).ToString();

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
                                client.instructorName = reader.GetString(2);
                                client.subjects = reader.GetString(3);
                                client.schedule = reader.GetString(4);
                                client.created_at = reader.GetDateTime(5).ToString();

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
                /*if (checker(client.schedule, client.tableNum)) {
                    MessageBox.Show("Table already reserved, please select another!","Cannot Reserve!" ,MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return; 
                }*/
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO clients " +
                                 "(nameReservation, instructorName, subjects, schedule) VALUES" +
                                 "(@nameReservation, @instructorName, @subjects, @schedule);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nameReservation", client.nameReservation);
                        command.Parameters.AddWithValue("@instructorName", client.instructorName);
                        command.Parameters.AddWithValue("@subjects", client.subjects);
                        command.Parameters.AddWithValue("@schedule", client.schedule);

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
                                 "SET nameReservation=@nameReservation, instructorName=@instructorName, " +
                                 "subjects=@subjects, schedule=@schedule " +
                                 "WHERE id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nameReservation", client.nameReservation);
                        command.Parameters.AddWithValue("@instructorName", client.instructorName);
                        command.Parameters.AddWithValue("@subjects", client.subjects);
                        command.Parameters.AddWithValue("@schedule", client.schedule);
                        command.Parameters.AddWithValue("@id", client.id);


                        Debug.WriteLine(client.id);
                        Debug.WriteLine(client.nameReservation);
                        Debug.WriteLine(client.instructorName);
                        Debug.WriteLine(client.subjects);
                        Debug.WriteLine(client.schedule);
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

        /*public bool checker(String schedule, String tableNum)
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
        }*/
    }
}
