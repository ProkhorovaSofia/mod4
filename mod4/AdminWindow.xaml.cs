using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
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
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            NameDataGrid.ItemsSource = db.User.ToList();
        }
        private demo21Entities db = new demo21Entities();
        private void NameDataGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            if(e.Row.Item is User user)
            {
                db.User.AddOrUpdate(user);
            }


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            db.SaveChanges();
            MessageBox.Show("Данные успешно сохранены!");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var newUser = new AddUser();
            newUser.Show();
            this.Close();


        }
    }
}
