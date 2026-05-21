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

namespace mod4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private demo21Entities db = new demo21Entities();

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(Login.Text == "" || Password.Password == "")
            {
                MessageBox.Show("Введите логин или пароль");
            }
            else
            {
                var user = db.User.FirstOrDefault(item => item.login == Login.Text);
                if (user != null)
                {
                    if(Password.Password == user.password)
                    {
                        if(user.isBlocked == false)
                        {
                            user.count = 0;
                            db.SaveChanges();
                           
                            if(user.role == 1)
                            {
                                user.count = 0;
                                db.SaveChanges();
                                MessageBox.Show("Вы успешно авторизовались как админ");

                                var adminWindow = new AdminWindow();
                                adminWindow.Show();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Вы успешно авторизовались как пользователь");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Вы заблокированы!");
                        }
                    }
                    else
                    {
                        user.count++;
                        db.SaveChanges();
                        MessageBox.Show("Введите верно пароль");
                        if(user.count>=3)
                        {
                            user.count++;
                            db.SaveChanges();
                            MessageBox.Show("Вы заблокированы обратитесь к администратору!");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Введите верно логин ");
                }
            }
        }

        
    }
}
