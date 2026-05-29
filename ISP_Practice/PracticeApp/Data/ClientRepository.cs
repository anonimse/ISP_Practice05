using Microsoft.Data.Sqlite;
using PracticeApp.Models;

namespace PracticeApp.Data
{
    public class ClientRepository
    {
        public List<Client> GetAll(string search = "")
        {
            var result = new List<Client>();

            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, FullName, Address, Phone, Email, ContractNumber, 
                       ContractDate, IsActive
                FROM Clients
                WHERE FullName LIKE '%' || $search || '%'
                   OR Phone LIKE '%' || $search || '%'
                   OR ContractNumber LIKE '%' || $search || '%'
                ORDER BY FullName
            ";
            command.Parameters.AddWithValue("$search", search.Trim());

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Client
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Address = reader.GetString(2),
                    Phone = reader.GetString(3),
                    Email = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    ContractNumber = reader.GetString(5),
                    ContractDate = DateTime.Parse(reader.GetString(6)),
                    IsActive = reader.GetInt32(7) == 1
                });
            }

            return result;
        }

        public void Add(Client client)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Clients (FullName, Address, Phone, Email, ContractNumber, 
                                     ContractDate, IsActive)
                VALUES ($fullName, $address, $phone, $email, $contractNumber, 
                        $contractDate, $isActive)
            ";
            FillParameters(command, client);
            command.ExecuteNonQuery();
        }

        public void Update(Client client)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Clients
                SET FullName = $fullName,
                    Address = $address,
                    Phone = $phone,
                    Email = $email,
                    ContractNumber = $contractNumber,
                    ContractDate = $contractDate,
                    IsActive = $isActive
                WHERE Id = $id
            ";
            FillParameters(command, client);
            command.Parameters.AddWithValue("$id", client.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Clients WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        private static void FillParameters(SqliteCommand command, Client client)
        {
            command.Parameters.AddWithValue("$fullName", client.FullName.Trim());
            command.Parameters.AddWithValue("$address", client.Address.Trim());
            command.Parameters.AddWithValue("$phone", client.Phone.Trim());
            command.Parameters.AddWithValue("$email", client.Email.Trim());
            command.Parameters.AddWithValue("$contractNumber", client.ContractNumber.Trim());
            command.Parameters.AddWithValue("$contractDate", client.ContractDate.ToString("s"));
            command.Parameters.AddWithValue("$isActive", client.IsActive ? 1 : 0);
        }
    }
}
