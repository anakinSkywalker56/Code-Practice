using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DinnerReservation.Models;
using Microsoft.Data.SqlClient;

namespace DinnerReservation.Repositories
{
    public class ClientRepository
    {
        private readonly string connectionString = "Data Source=localhost\\sqlexpress;Initial Catalog=DBdinnerReservation;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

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
                                client.reservationID = reader.GetInt32(0);
                                client.reservationName = reader.GetString(1);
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
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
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
                                client.reservationID = reader.GetInt32(0);
                                client.reservationName = reader.GetString(1);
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
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO clients " +
                                 "(reservationName, email, contact, schedule, tableNum) VALUES" +
                                 "(@reservationName, @email, @contact, @schedule, @tableNum);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@reservationName", client.reservationName);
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
                                 "SET reservationName=@reservationName, email=@email, " +
                                 "contact=@contact, schedule=@schedule, tableNum=@tableNum" +
                                 "WHERE reservationID=@reservationID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@firstname", client.reservationName);
                        command.Parameters.AddWithValue("@email", client.email);
                        command.Parameters.AddWithValue("@contact", client.contact);
                        command.Parameters.AddWithValue("@schedule", client.schedule);
                        command.Parameters.AddWithValue("@tableNum", client.tableNum);
                        command.Parameters.AddWithValue("@reservationID", client.reservationID);


                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.ToString());
            }
        }

        public void DeleteClient(int reservationID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM clients WHERE reservationID=@reservationID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@reservationID", reservationID);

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
