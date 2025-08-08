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

namespace LoginFunctionalityWPF
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }
        public void OnLoginBtnClicked(object sender, RoutedEventArgs e)
        {
            string PasswordEntered = PasswordBox.Password;
            string? envPw = Environment.GetEnvironmentVariable("InvoiceManagement");
            if (envPw != null)
            {
                if (PasswordEntered == envPw)
                {
                    MessageBox.Show("Login Successfully");
                }
                else
                {
                    MessageBox.Show("Wrong password");
                }
            }
            else
            {
                MessageBox.Show("Environment Variable isn't found");
            }
        }

        public void OnPasswordChanged(object sender, EventArgs e)
        {
            LoginBtn.IsEnabled = !string.IsNullOrEmpty(PasswordBox.Password);
        }
    }
}
