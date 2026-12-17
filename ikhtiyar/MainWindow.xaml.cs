
using System.Windows;
using System.Windows.Controls;
using ikhtiyar.Data;
using ikhtiyar.Views;

namespace ikhtiyar
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
            LoadData();
        }

        private void LoadData()
        {
            if (DgCustomers == null) return;
            bool onlyOverdue = ChkOverdue.IsChecked == true;
            DgCustomers.ItemsSource = DatabaseHelper.GetCustomersReport(TxtSearch.Text.Trim(), onlyOverdue);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadData();
        private void FilterChanged(object sender, RoutedEventArgs e) => LoadData();

        private void BtnAddCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (new OperationWindow("Customer").ShowDialog() == true) LoadData();
        }

        private void BtnAddDebt_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgCustomers.SelectedItem as CustomerSummary;
            if (selected == null) { MessageBox.Show("اختر زبوناً من الجدول أولاً."); return; }
            if (new OperationWindow("Debt", selected.CustomerId, selected.CustomerName).ShowDialog() == true) LoadData();
        }

        private void BtnAddPayment_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgCustomers.SelectedItem as CustomerSummary;
            if (selected == null) { MessageBox.Show("اختر زبوناً من الجدول أولاً."); return; }
            if (new OperationWindow("Payment", selected.CustomerId, selected.CustomerName).ShowDialog() == true) LoadData();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgCustomers.SelectedItem as CustomerSummary;
            if (selected == null) { MessageBox.Show("اختر زبوناً لحذفه."); return; }
            if (MessageBox.Show("حذف الزبون " + selected.CustomerName + "؟", "تأكيد", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DatabaseHelper.DeleteCustomer(selected.CustomerId);
                LoadData();
            }
        }
    }
}
