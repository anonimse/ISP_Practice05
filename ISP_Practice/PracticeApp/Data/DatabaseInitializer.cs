using Microsoft.Data.Sqlite;

namespace PracticeApp.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

            // Таблица ролей
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Roles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                )");

            // Таблица пользователей
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    PasswordSalt TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    RoleId INTEGER NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    CreatedAt TEXT NOT NULL,
                    FOREIGN KEY (RoleId) REFERENCES Roles(Id)
                )");

            // Таблица попыток входа
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS LoginAttempts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserLogin TEXT NOT NULL,
                    IsSuccess INTEGER NOT NULL,
                    Message TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                )");

            // Таблица клиентов (абонентов)
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Clients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Address TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Email TEXT,
                    ContractNumber TEXT NOT NULL UNIQUE,
                    ContractDate TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                )");

            // Таблица тарифных планов
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS TariffPlans (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    Speed INTEGER NOT NULL,
                    Price REAL NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                )");

            // Таблица услуг (подключения клиентов к тарифам)
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Services (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ClientId INTEGER NOT NULL,
                    TariffPlanId INTEGER NOT NULL,
                    ConnectionDate TEXT NOT NULL,
                    DisconnectionDate TEXT,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    FOREIGN KEY (ClientId) REFERENCES Clients(Id),
                    FOREIGN KEY (TariffPlanId) REFERENCES TariffPlans(Id)
                )");

            // Вставка ролей
            Execute(connection, @"
                INSERT OR IGNORE INTO Roles (Id, Name) VALUES (1, 'admin'), (2, 'operator'), (3, 'user')
            ");

            // Вставка тестовых данных
            InsertTestData(connection);
        }

        private static void InsertTestData(SqliteConnection connection)
        {
            // Проверяем, есть ли уже данные
            using var checkCmd = connection.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM Users";
            var userCount = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (userCount > 0) return; // Данные уже есть

            // Создаем тестового администратора (логин: admin, пароль: admin123)
            string adminSalt = Services.PasswordHasher.GenerateSalt();
            string adminHash = Services.PasswordHasher.HashPassword("admin123", adminSalt);
            
            using var cmdAdmin = connection.CreateCommand();
            cmdAdmin.CommandText = @"
                INSERT INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
                VALUES ($login, $hash, $salt, $fullName, $roleId, 1, datetime('now'))
            ";
            cmdAdmin.Parameters.AddWithValue("$login", "admin");
            cmdAdmin.Parameters.AddWithValue("$hash", adminHash);
            cmdAdmin.Parameters.AddWithValue("$salt", adminSalt);
            cmdAdmin.Parameters.AddWithValue("$fullName", "Администратор Системы");
            cmdAdmin.Parameters.AddWithValue("$roleId", 1);
            cmdAdmin.ExecuteNonQuery();

            // Создаем тестового оператора (логин: operator, пароль: operator123)
            string operatorSalt = Services.PasswordHasher.GenerateSalt();
            string operatorHash = Services.PasswordHasher.HashPassword("operator123", operatorSalt);
            
            using var cmdOperator = connection.CreateCommand();
            cmdOperator.CommandText = @"
                INSERT INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
                VALUES ($login, $hash, $salt, $fullName, $roleId, 1, datetime('now'))
            ";
            cmdOperator.Parameters.AddWithValue("$login", "operator");
            cmdOperator.Parameters.AddWithValue("$hash", operatorHash);
            cmdOperator.Parameters.AddWithValue("$salt", operatorSalt);
            cmdOperator.Parameters.AddWithValue("$fullName", "Оператор Иванов");
            cmdOperator.Parameters.AddWithValue("$roleId", 2);
            cmdOperator.ExecuteNonQuery();

            // Тарифные планы
            Execute(connection, @"
                INSERT INTO TariffPlans (Name, Description, Speed, Price, IsActive) VALUES
                ('Базовый', 'Домашний интернет для базовых задач', 50, 500.00, 1),
                ('Стандарт', 'Оптимальный выбор для семьи', 100, 700.00, 1),
                ('Премиум', 'Максимальная скорость для требовательных пользователей', 200, 1000.00, 1),
                ('Бизнес', 'Для малого и среднего бизнеса', 500, 2500.00, 1)
            ");

            // Клиенты
            Execute(connection, @"
                INSERT INTO Clients (FullName, Address, Phone, Email, ContractNumber, ContractDate, IsActive) VALUES
                ('Петров Иван Сергеевич', 'г. Москва, ул. Ленина, д. 10, кв. 5', '+79161234567', 'petrov@mail.ru', 'ISP-2024-001', '2024-01-15', 1),
                ('Сидорова Мария Петровна', 'г. Москва, ул. Пушкина, д. 25, кв. 12', '+79167654321', 'sidorova@gmail.com', 'ISP-2024-002', '2024-02-20', 1),
                ('Козлов Алексей Дмитриевич', 'г. Москва, пр. Мира, д. 45, кв. 78', '+79169876543', 'kozlov@yandex.ru', 'ISP-2024-003', '2024-03-10', 1)
            ");

            // Услуги (подключения)
            Execute(connection, @"
                INSERT INTO Services (ClientId, TariffPlanId, ConnectionDate, IsActive) VALUES
                (1, 2, '2024-01-15', 1),
                (2, 1, '2024-02-20', 1),
                (3, 3, '2024-03-10', 1)
            ");
        }

        private static void Execute(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}
