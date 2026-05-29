using PracticeApp.Data;
using PracticeApp.Models;

namespace PracticeApp.Services
{
    public class AuthService
    {
        private readonly UserRepository _users;
        private int _failedAttempts;
        private DateTime? _blockedUntil;

        public AuthService(UserRepository users)
        {
            _users = users;
        }

        public User? Login(string login, string password)
        {
            if (_blockedUntil.HasValue && DateTime.Now < _blockedUntil.Value)
            {
                throw new InvalidOperationException("Вход временно заблокирован.");
            }

            User? user = _users.FindByLogin(login);
            if (user == null || !PasswordHasher.Verify(password, user.PasswordSalt, user.PasswordHash))
            {
                RegisterFailure(login, "Неверный логин или пароль.");
                throw new InvalidOperationException("Неверный логин или пароль.");
            }

            _failedAttempts = 0;
            _users.AddLoginAttempt(login, true, "Успешный вход");
            return user;
        }

        private void RegisterFailure(string login, string message)
        {
            _failedAttempts++;
            _users.AddLoginAttempt(login, false, message);

            if (_failedAttempts >= 3)
            {
                _blockedUntil = DateTime.Now.AddSeconds(30);
                _failedAttempts = 0;
            }
        }
    }
}
