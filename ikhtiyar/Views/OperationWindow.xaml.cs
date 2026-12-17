
using System.Windows;
using ikhtiyar.Data;

namespace ikhtiyar.Views
{
    public partial class OperationWindow : Window
    {
        private readonly string _mode; // "Customer", "Debt", "Payment"
        private readonly int _customerId;

        public OperationWindow(string mode, int customerId = 0, string customerName = "")
        {
            InitializeComponent();
            _mode = mode;
            _customerId = customerId;

            if (_mode == "Customer")
            {
                LblTitle.Text = "إضافة زبون جديد";
            }
            else if (_mode == "Debt")
            {
                LblTitle.Text = "تسجيل دين على: " + customerName;
                LblField1.Text = "مبلغ الدين:";
                LblField2.Text = "ملاحظة (البضاعة):";
                LblField3.Visibility = Visibility.Collapsed;
                TxtField3.Visibility = Visibility.Collapsed;
            }
            else if (_mode == "Payment")
            {
                LblTitle.Text = "تسجيل سداد من: " + customerName;
                LblField1.Text = "المبلغ المسدد:";
                LblField2.Visibility = Visibility.Collapsed;
                TxtField2.Visibility = Visibility.Collapsed;
                LblField3.Visibility = Visibility.Collapsed;
                TxtField3.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_mode == "Customer")
            {
                if (string.IsNullOrWhiteSpace(TxtField1.Text)) { MessageBox.Show("أدخل اسم الزبون."); return; }
                DatabaseHelper.AddCustomer(TxtField1.Text.Trim(), TxtField2.Text.Trim(), TxtField3.Text.Trim());
            }
            else
            {
                decimal amount;
                if (!decimal.TryParse(TxtField1.Text, out amount) || amount <= 0)
                {
                    MessageBox.Show("أدخل مبلغاً صحيحاً أكبر من الصفر.");
                    return;
                }
                if (_mode == "Debt") DatabaseHelper.AddDebt(_customerId, amount, TxtField2.Text.Trim());
                else DatabaseHelper.AddPayment(_customerId, amount);
            }
            DialogResult = true;
            Close();
        }
    }
}
