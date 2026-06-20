using System;
using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using DireDawaRealEstate.Data;
using DireDawaRealEstate.Services;
using DireDawaRealEstate.Models;

namespace DireDawaRealEstate.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly AuthService _auth;
        private readonly AppDbContext _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginWindow"/> class.
        /// </summary>
        public LoginWindow()
        {
            InitializeComponent();

            // Load configuration from appsettings.json located next to the executable.
            var exePath = AppDomain.CurrentDomain.BaseDirectory;
            var config = new ConfigurationBuilder()
                .SetBasePath(exePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            var conn = config.GetConnectionString("Diredawa");
            if (string.IsNullOrWhiteSpace(conn))
            {
                MessageBox.Show("Connection string 'Diredawa' not found in appsettings.json", "Configuration error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(conn, ServerVersion.AutoDetect(conn))
                .Options;

            _db = new AppDbContext(options);

            try
            {
                // Ensure DB is created (will not override existing data)
                _db.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Database error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            _auth = new AuthService(_db);

            // Ensure at least one SystemAdmin exists for first-run
            var adminExists = _db.Users.AnyAsync(u => u.Email == "admin@local").Result;
            if (!adminExists)
            {
                try
                {
                    _auth.Register("System Admin", "admin@local", "Admin@123", "SystemAdmin");
                }
                catch (Exception se)
                {
                    MessageBox.Show($"Failed to create initial admin: {se.Message}", "Seeding error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        /// <summary>
        /// Handles the Exit button click event.
        /// </summary>
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Handles the Login button click event.
        /// </summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var email = EmailTextBox.Text?.Trim();
                var password = PasswordBox.Password;

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter email and password.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var user = _auth.Authenticate(email, password);
                if (user == null)
                {
                    MessageBox.Show("Invalid credentials.", "Login failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Open main window with role context
                var main = new MainWindow(user.Role, user.FullName);
                main.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}