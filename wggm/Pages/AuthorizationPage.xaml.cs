using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using wggm.AppData;

namespace wggm.Pages
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }


        private void AuthorizationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = txtLogin.Text;
                string password = txtPassword.Password;
                var userObj = AppData.AppConnect.modeldb01.User.FirstOrDefault(x => x.Login == login && x.Password == password);
                if(userObj != null)
                {
                    AppData.AppConnect.user = userObj;
                    MessageBox.Show($"Добропожаловать, {userObj.FIO}");
                    AppData.AppFrame.mainFrame.Navigate(new Pages.ProductPage());
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message );
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            AppData.AppConnect.user = null;
            AppFrame.mainFrame.Navigate(new Pages.ProductPage());
        }
    }
}
