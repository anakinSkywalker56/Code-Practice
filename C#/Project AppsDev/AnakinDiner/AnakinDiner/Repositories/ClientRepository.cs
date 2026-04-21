using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnakinDiner.Models;
using Microsoft.Data.SqlClient;

namespace AnakinDiner.Repositories
{
    public class ClientRepository
    {
        private readonly string connectionString = "Data Source=localhost\\sqlexpress;Initial Catalog=AnakinDinerDB;Integrated Security=True;Trust Server Certificate=True";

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
                                client.nameReserve = reader.GetString(1);
                                client.email = reader.GetString(2);
                                client.contact = reader.GetString(3);
                                client.tableNum = reader.GetString(4);
                                client.schedule = reader.GetString(5);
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
                                client.nameReserve = reader.GetString(1);
                                client.email = reader.GetString(2);
                                client.contact = reader.GetString(3);
                                client.tableNum = reader.GetString(4);
                                client.schedule = reader.GetString(5);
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
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO clients " +
                                 "(nameReserve, email, contact, tableNum, schedule) VALUES" +
                                 "(@nameReserve, @email, @contact, @tableNum, @schedule);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nameReserve", client.nameReserve);
                        command.Parameters.AddWithValue("@email", client.email);
                        command.Parameters.AddWithValue("@contact", client.contact);
                        command.Parameters.AddWithValue("@tableNum", client.tableNum);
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
                                 "SET nameReserve=@nameReserve, email=@email, " +
                                 "contact=@contact, tableNum=@tableNum, schedule=@schedule" +
                                 "WHERE id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nameReserve", client.nameReserve);
                        command.Parameters.AddWithValue("@email", client.email);
                        command.Parameters.AddWithValue("@contact", client.contact);
                        command.Parameters.AddWithValue("@schedule", client.schedule);
                        command.Parameters.AddWithValue("@tableNum", client.tableNum);
                        command.Parameters.AddWithValue("@id", client.id);


                        command.ExecuteNonQuery();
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
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.ToString());
            }
        }
    }
}
