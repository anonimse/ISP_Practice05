using PracticeApp.Data;
using PracticeApp.Forms;

namespace PracticeApp;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        // Инициализация базы данных
        DatabaseInitializer.Initialize();
        
        // Показываем форму входа
        var loginForm = new LoginForm();
        if (loginForm.ShowDialog() == DialogResult.OK && loginForm.CurrentUser != null)
        {
            // После успешного входа открываем главное окно
            Application.Run(new MainForm(loginForm.CurrentUser));
        }
    }    
}