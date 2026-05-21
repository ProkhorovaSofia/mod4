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
using System.Windows.Shapes;

namespace mod4
{
    /// <summary>
    /// Interaction logic for AddUser.xaml
    /// </summary>
    public partial class AddUser : Window
    {
        public AddUser()
        {
            InitializeComponent();
        }
        private demo21Entities db = new demo21Entities();
        private void Aut_Click(object sender, RoutedEventArgs e)
        {
            if (Login.Text == "" || Password.Text == "")
            {
                MessageBox.Show("Заполните все поля");
            }
            else
            {
                var user = db.User.FirstOrDefault(item => item.login == Login.Text);
                if (user != null)
                {
                    MessageBox.Show("такой пользователь уже существует");
                }
                else
                {
                    var newUser = new User();
                    {
                        newUser.login = Login.Text;
                        newUser.password = Password.Text;
                        newUser.role = 0;
                        newUser.count = 0;
                        newUser.isBlocked = false;
                        db.User.Add(newUser);
                        db.SaveChanges();

                        MessageBox.Show("Пользователь успешно добавлен");

                    }
                    var adminWindow = new AdminWindow();
                    adminWindow.Show();
                    this.Close();
                }
            }
        }
    }
}