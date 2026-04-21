using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using NSALoginApp.Models;

using System.Security.Cryptography;

namespace NSALoginApp.Repositories
{
    public class ClientRepository
    {
        private readonly string connectionString = "Data Source=localhost\\sqlexpress;Initial Catalog=NSALoginDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public List<Client> GetClients()
        {
            var clients = new List<Client>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM cadetList ORDER BY id DESC";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Client client = new Client();
                                client.id = reader.GetInt32(0);
                                client.cadetName = reader.GetString(1);
                                client.schoolIDNum = reader.GetString(2);
                                client.section = reader.GetString(3);
                                client.email = reader.GetString(4);
                                client.username = reader.GetString(5);

                                byte[] hashBytes = (byte[])reader["passwordHash"];
                                string storedHash = Convert.ToBase64String(hashBytes);
                                client.passwordHash = storedHash.ToString();


                                client.created_at = reader.GetDateTime(7).ToString();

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

        public List<Client> GetLogin()
        {
            var clients = new List<Client>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM loginList ORDER BY id DESC";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Client client = new Client();
                                client.id = reader.GetInt32(0);
                                client.cadetName = reader.GetString(1);
                                client.schoolIDNum = reader.GetString(2);
                                client.section = reader.GetString(3);
                                client.email = reader.GetString(4);
                                client.username = reader.GetString(5);

                                byte[] hashBytes = (byte[])reader["passwordHash"];
                                string storedHash = Convert.ToBase64String(hashBytes);
                                client.passwordHash = storedHash.ToString();


                                client.created_at = reader.GetDateTime(7).ToString();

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
                    string sql = "SELECT * FROM cadetList WHERE id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Client client = new Client();
                                client.id = reader.GetInt32(0);
                                client.cadetName = reader.GetString(1);
                                client.schoolIDNum = reader.GetString(2);
                                client.section = reader.GetString(3);
                                client.email = reader.GetString(4);
                                client.username = reader.GetString(5);

                                byte[] hashBytes = (byte[])reader["passwordHash"];
                                string storedHash = Convert.ToBase64String(hashBytes);
                                client.passwordHash = storedHash.ToString();

                                client.created_at = reader.GetDateTime(7).ToString();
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
                    string sql = "INSERT INTO cadetList " +
                                 "(cadetName, schoolIDNum, section, email, username, passwordHash) VALUES" +
                                 "(@cadetName, @schoolIDNum, @section, @email, @username, CONVERT(VARBINARY(MAX), HASHBYTES('SHA2_256', CONVERT(VARCHAR(255), @passwordHash)))  );";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@cadetName", client.cadetName);
                        command.Parameters.AddWithValue("@schoolIDNum", client.schoolIDNum);
                        command.Parameters.AddWithValue("@section", client.section);
                        command.Parameters.AddWithValue("@email", client.email);
                        command.Parameters.AddWithValue("@username", client.username);
                        command.Parameters.AddWithValue("@passwordHash", client.passwordHash);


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
                    string sql = "UPDATE cadetList " +
                                 "SET cadetName=@cadetName, schoolIDNum=@schoolIDNum, " +
                                 "section=@section, email=@email, username=@username, " + 
                                 "passwordHash=CONVERT(VARBINARY(MAX), HASHBYTES('SHA2_256', CONVERT(VARCHAR(255), @passwordHash))) " +
                                 "WHERE id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@cadetName", client.cadetName);
                        command.Parameters.AddWithValue("@schoolIDNum", client.schoolIDNum);
                        command.Parameters.AddWithValue("@section", client.section);
                        command.Parameters.AddWithValue("@email", client.email);
                        command.Parameters.AddWithValue("@username", client.username);
                        command.Parameters.AddWithValue("@passwordHash", client.passwordHash);
                        command.Parameters.AddWithValue("@id", client.id);

                        command.ExecuteNonQuery();
                        Debug.WriteLine("UPDATED");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine("Exception: " + e.ToString());
                Debug.WriteLine("Failed to update");
            }
        }

        public void DeleteClient(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM cadetList WHERE id=@id";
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

        public void CreateLogin(Client client)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO loginList (cadetID, cadetName, cadetSection, cadetEmail) " +
                                 "SELECT schoolIDNum, cadetName, section, email FROM cadetList " +
                                 "WHERE username=@username " +
                                 "AND passwordHash=CONVERT(VARBINARY(MAX), HASHBYTES('SHA2_256', CONVERT(VARCHAR(255), @passwordHash)))";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@username", client.username);
                        command.Parameters.AddWithValue("@passwordHash", client.passwordHash);

                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception " + ex.ToString());
            }
        }

        public bool existInDB(string username, string password)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Take note of the WHERE clause below
                    // 1st issue: Because when you created the table "passwordHash VARBINARY(MAX) NOT NULL" is of type VARBINARY(MAX) you have to convert the Hash first step 3 below
                    // 2nd issue: why string literal '25271784' works but not @passwordHash - it is because HASHBYTES is sensitive
                    // SQL server evaluates @passwordHash as nvarchar by default and the insert table treats inserts as varchar, so nvarchar != varchar. Solution step 1 below
                    // Step 1: CONVERT(VARCHAR(255), @passwordHash)
                    // Step 2: HASHBYTES('SHA2_256', CONVERT(VARCHAR(255), @passwordHash)) - put Step 1 inside
                    // Step 3: CONVERT(VARBINARY(MAX), HASHBYTES('SHA2_256', CONVERT(VARCHAR(255), @passwordHash))) - put Step 2 inside
                    string sql = "SELECT COUNT(*) " +
                                 "FROM cadetList " +
                                 "WHERE username = @username " +
                                 "AND passwordHash = CONVERT(VARBINARY(MAX), HASHBYTES('SHA2_256', CONVERT(VARCHAR(255), @passwordHash)));"; // hash the password first and then convert not convert first then hash :D
                    // wrong! => "AND passwordHash = HASHBYTES('SHA2_256', CONVERT(VARBINARY, @passwordHash))" // this converted the pass into VARBINARY first before Hashing it which is wrong!
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@passwordHash", password);

                        // Trivia Did you know C# accepts different culture char as variable/function names 🤣
                        var やめてください = "Yamete kudasai";
                        Debug.WriteLine(やめてください);

                        var rowCount = (int)command.ExecuteScalar();
                        return rowCount > 0;
                    }

                }
            }
            catch(Exception ex) 
            { 
                Console.WriteLine(ex.ToString());
            }



            return false;
        }
    }
}
