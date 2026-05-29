using Microsoft.Data.Sqlite;
using PracticeApp.Models;

namespace PracticeApp.Data
{
    public class TariffPlanRepository
    {
        public List<TariffPlan> GetAll(string search = "")
        {
            var result = new List<TariffPlan>();

            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Name, Description, Speed, Price, IsActive
                FROM TariffPlans
                WHERE Name LIKE '%' || $search || '%'
                ORDER BY Name
            ";
            command.Parameters.AddWithValue("$search", search.Trim());

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new TariffPlan
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Speed = reader.GetInt32(3),
                    Price = reader.GetDecimal(4),
                    IsActive = reader.GetInt32(5) == 1
                });
            }

            return result;
        }

        public void Add(TariffPlan tariff)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO TariffPlans (Name, Description, Speed, Price, IsActive)
                VALUES ($name, $description, $speed, $price, $isActive)
            ";
            FillParameters(command, tariff);
            command.ExecuteNonQuery();
        }

        public void Update(TariffPlan tariff)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE TariffPlans
                SET Name = $name,
                    Description = $description,
                    Speed = $speed,
                    Price = $price,
                    IsActive = $isActive
                WHERE Id = $id
            ";
            FillParameters(command, tariff);
            command.Parameters.AddWithValue("$id", tariff.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM TariffPlans WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        private static void FillParameters(SqliteCommand command, TariffPlan tariff)
        {
            command.Parameters.AddWithValue("$name", tariff.Name.Trim());
            command.Parameters.AddWithValue("$description", tariff.Description.Trim());
            command.Parameters.AddWithValue("$speed", tariff.Speed);
            command.Parameters.AddWithValue("$price", tariff.Price);
            command.Parameters.AddWithValue("$isActive", tariff.IsActive ? 1 : 0);
        }
    }
}
