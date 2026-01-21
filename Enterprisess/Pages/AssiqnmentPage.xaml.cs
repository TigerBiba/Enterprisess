using Enterprisess.Models;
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

namespace Enterprisess.Pages
{
    /// <summary>
    /// Логика взаимодействия для AssiqnmentPage.xaml
    /// </summary>
    public partial class AssiqnmentPage : Page
    {
        OrderAssignments _orderAssignment = new OrderAssignments();
        public AssiqnmentPage(ProductionOrders order)
        {
            InitializeComponent();

            _orderAssignment.OrderId = order.Id;

            var context = EnterpriseBdEntities.GetContext();

            var employees = context.Employees.ToList();
            cbEmployee.ItemsSource = employees;

            var equipments = context.Equipments.ToList();
            cbEquipment.ItemsSource = equipments;

            var orderAssiqnments = context.OrderAssignments.Where(oa => oa.OrderId == _orderAssignment.OrderId).ToList();
            LVAssiqnment.ItemsSource = orderAssiqnments;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var context = EnterpriseBdEntities.GetContext();

            if (cbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (context.OrderAssignments.FirstOrDefault(oa => oa.OrderId == _orderAssignment.OrderId && oa.EmployerId == _orderAssignment.EmployerId) != null)
                {
                    MessageBox.Show("Сотрудник уже назначен", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                context.OrderAssignments.Add(_orderAssignment);
                context.SaveChanges();
                LVAssiqnment.ItemsSource = null;
                var orderAssiqnments = context.OrderAssignments.Where(oa => oa.OrderId == _orderAssignment.OrderId).ToList();
                LVAssiqnment.ItemsSource = orderAssiqnments;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            OrderAssignments selectedAssiqnment = LVAssiqnment.SelectedItem as OrderAssignments;

            var context = EnterpriseBdEntities.GetContext();

            try
            {
                var assiqnmentInDb = context.OrderAssignments.FirstOrDefault(oa => oa.OrderId == selectedAssiqnment.OrderId && oa.EmployerId == selectedAssiqnment.EmployerId);

                if (MessageBox.Show($"Вы действительно снять сотрудника с данного заказа?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    if (assiqnmentInDb == null)
                    {
                        MessageBox.Show("Запись не найдена в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    context.OrderAssignments.Remove(assiqnmentInDb);
                    context.SaveChanges();
                    MessageBox.Show("Сотрудник успешно снят", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    LVAssiqnment.ItemsSource = null;
                    var orderAssiqnments = context.OrderAssignments.Where(oa => oa.OrderId == _orderAssignment.OrderId).ToList();
                    LVAssiqnment.ItemsSource = orderAssiqnments;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
