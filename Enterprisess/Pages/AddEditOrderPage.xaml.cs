using Enterprisess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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

namespace Enterprisess.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrderPage.xaml
    /// </summary>
    public partial class AddEditOrderPage : Page
    {
        private ProductionOrders _order;
        public AddEditOrderPage(ProductionOrders order)
        {
            InitializeComponent();

            var context = EnterpriseBdEntities.GetContext();

            var clients = context.Clients.ToList();
            cbClient.ItemsSource = clients;

            var statuses = context.Statuses.ToList();
            cbStatus.ItemsSource = statuses;

            if(order != null)
            {
                _order = order;
                btnAssiqnment.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;

                cbClient.SelectedIndex = (int)context.Clients.First(x => x.Id == order.ClientId).Id - 1;
                cbStatus.SelectedIndex = (int)context.Statuses.First(x => x.Id == order.StatuseId).Id - 1;
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var context = EnterpriseBdEntities.GetContext();

            try
            {
                if (MessageBox.Show($"Вы действительно данный заказ?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    var orderInDb = context.ProductionOrders.FirstOrDefault(o => o.Id == _order.Id);

                    if (orderInDb == null)
                    {
                        MessageBox.Show("Заказ не найден в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    context.ProductionOrders.Remove(orderInDb);
                    context.SaveChanges();
                    MessageBox.Show("Заказ успешно удален", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var context = EnterpriseBdEntities.GetContext();

            List<string> errors = new List<string>();

            if (cbClient.SelectedIndex == -1)
                errors.Add("Укажите клиента");

            if (tbStart.Text == null)
                errors.Add("Укажите дату заказа");

            if (tbEnd.Text != null && DateTime.Parse(tbEnd.Text) < DateTime.Parse(tbStart.Text))
                errors.Add("Дата окончания заказа не должна быть меньше даты заказа");

            if (cbStatus.SelectedIndex == -1)
                errors.Add("Укажите статус");

            if (errors.Count != 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Ошибки валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if(_order != null)
                {
                    var order = context.ProductionOrders.First(x => x.Id == _order.Id);
                    order.StartDate = DateTime.Parse(tbStart.Text);
                    order.EndTime = DateTime.Parse(tbEnd.Text);
                    order.ClientId = cbClient.SelectedIndex + 1;
                    order.StatuseId = cbStatus.SelectedIndex + 1;

                    context.SaveChanges();
                    MessageBox.Show("Данные сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();

                }

                var order1 = new ProductionOrders();

                order1.StartDate = DateTime.Parse(tbStart.Text);
                order1.EndTime = DateTime.Parse(tbEnd.Text);
                order1.ClientId = cbClient.SelectedIndex + 1;
                order1.StatuseId = cbStatus.SelectedIndex + 1;


                context.SaveChanges();
                MessageBox.Show("Данные сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAssiqnment_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AssiqnmentPage(_order));
        }
    }
}
