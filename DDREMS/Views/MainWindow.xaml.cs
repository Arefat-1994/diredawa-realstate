using System;
using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace DireDawaRealEstate.Views
{
    public partial class MainWindow : Window
    {
        private readonly string _role;
        private readonly string _fullName;

        public MainWindow(string role, string fullName)
        {
            _role = role;
            _fullName = fullName;
            InitializeComponent();
            UserInfo.Text = $"{_fullName} ({_role})";
            ConfigureRoleAccess();
        }

        private void ConfigureRoleAccess()
        {
            // Simple role-based visibility. Extend this with real navigation.
            BtnProperties.Visibility = Visibility.Visible;
            BtnMap.Visibility = Visibility.Visible;
            BtnReports.Visibility = _role == "SystemAdmin" || _role == "PropertyAdmin" || _role == "HouseAdmin" ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void BtnMap_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Visibility = Visibility.Collapsed;
            WebView.Visibility = Visibility.Visible;

            var assembly = typeof(MainWindow).Assembly;
            var exePath = AppDomain.CurrentDomain.BaseDirectory;
            var mapPath = Path.Combine(exePath, "Views", "property_map.html");
            if (!File.Exists(mapPath))
            {
                MessageBox.Show("Map file not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                await WebView.EnsureCoreWebView2Async();
                var uri = new Uri(mapPath);
                WebView.CoreWebView2.SetVirtualHostNameToFolderMapping("appassets", Path.GetDirectoryName(mapPath), CoreWebView2HostResourceAccessKind.Allow);
                WebView.Source = new Uri("http://appassets/property_map.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Map initialization error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnProperties_Click(object sender, RoutedEventArgs e)
        {
            WebView.Visibility = Visibility.Collapsed;
            ContentFrame.Visibility = Visibility.Visible;
            ContentFrame.Content = new System.Windows.Controls.TextBlock { Text = "Properties list - implement CRUD screens", Margin = new Thickness(12) };
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            WebView.Visibility = Visibility.Collapsed;
            ContentFrame.Visibility = Visibility.Visible;
            ContentFrame.Content = new System.Windows.Controls.TextBlock { Text = "Reports - implement report generation", Margin = new Thickness(12) };
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }
    }
}