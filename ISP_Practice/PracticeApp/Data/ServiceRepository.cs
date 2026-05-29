using Microsoft.Data.Sqlite;
using PracticeApp.Models;

namespace PracticeApp.Data
{
    public class ServiceRepository
    {
        public List<Service> GetAll(string search = "")
        {
            var result = new List<Service>();

            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT s.Id, s.ClientId, c.FullName, s.TariffPlanId, t.Name,
                       s.ConnectionDate, s.DisconnectionDate, s.IsActive
                FROM Services s
                JOIN Clients c ON c.Id = s.ClientId
                JOIN TariffPlans t ON t.Id = s.TariffPlanId
                WHERE c.FullName LIKE '%' || $search || '%'
                   OR t.Name LIKE '%' || $search || '%'
                ORDER BY s.ConnectionDate DESC
            ";
            command.Parameters.AddWithValue("$search", search.Trim());

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Service
                {
                    Id = reader.GetInt32(0),
                    ClientId = reader.GetInt32(1),
                    ClientName = reader.GetString(2),
                    TariffPlanId = reader.GetInt32(3),
                    TariffPlanName = reader.GetString(4),
                    ConnectionDate = DateTime.Parse(reader.GetString(5)),
                    DisconnectionDate = reader.IsDBNull(6) ? null : DateTime.Parse(reader.GetString(6)),
                    IsActive = reader.GetInt32(7) == 1
                });
            }

            return result;
        }

        public void Add(Service service)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Services (ClientId, TariffPlanId, ConnectionDate, 
                                      DisconnectionDate, IsActive)
                VALUES ($clientId, $tariffPlanId, $connectionDate, 
                        $disconnectionDate, $isActive)
            ";
            FillParameters(command, service);
            command.ExecuteNonQuery();
        }

        public void Update(Service service)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Services
                SET ClientId = $clientId,
                    TariffPlanId = $tariffPlanId,
                    ConnectionDate = $connectionDate,
                    DisconnectionDate = $disconnectionDate,
                    IsActive = $isActive
                WHERE Id = $id
            ";
            FillParameters(command, service);
            command.Parameters.AddWithValue("$id", service.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Services WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        private static void FillParameters(SqliteCommand command, Service service)
        {
            command.Parameters.AddWithValue("$clientId", service.ClientId);
            command.Parameters.AddWithValue("$tariffPlanId", service.TariffPlanId);
            command.Parameters.AddWithValue("$connectionDate", service.ConnectionDate.ToString("s"));
            command.Parameters.AddWithValue("$disconnectionDate", 
                service.DisconnectionDate?.ToString("s") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("$isActive", service.IsActive ? 1 : 0);
        }
    }
}
