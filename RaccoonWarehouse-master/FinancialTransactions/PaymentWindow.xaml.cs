using RaccoonWarehouse.Application.Service.FinancialTransactions;
using RaccoonWarehouse.Domain.Enums;
using RaccoonWarehouse.Domain.FinancialTransactions.DTOs;
using System;
using System.Windows;
using System.Windows.Threading;

namespace RaccoonWarehouse.FinancialTransactions
{
    public partial class PaymentWindow : Window
    {
        private readonly IFinancialTransactionService _service;
        private readonly FinancialTransactionWriteDto _dto;
        private readonly DispatcherTimer _timer;

        public PaymentWindow(IFinancialTransactionService service)
        {
            InitializeComponent();

            _service = service;

            // 🔹 Init DTO
            _dto = new FinancialTransactionWriteDto
            {
                TransactionNumber = GenerateTransactionNumber(),
                Date = DateTime.Now,
                Type = FinancialTransactionType.Payment,
                Method = PaymentMethod.Cash, // افتراضي
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };

            DataContext = _dto;
            LoadPaymentMethods();

            // ⏱ تحديث الوقت تلقائياً
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += (_, _) =>
            {
                _dto.Date = DateTime.Now;
            };

            _timer.Start();

            // 🎯 Focus مباشرة على المبلغ
            Loaded += (_, _) => AmountTextBox.Focus();

        }
        private void LoadPaymentMethods()
        {
            PaymentMethodCombo.ItemsSource = Enum.GetValues(typeof(PaymentMethod));
        }
        // 🔢 Generate transaction number
        private string GenerateTransactionNumber()
        {
            return $"PAY-{DateTime.Now:yyyyMMdd-HHmmss}";
        }

        // 💾 Save
        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(AmountTextBox.Text, out var amount) || amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح");
                return;
            }

            if (PaymentMethodCombo.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار طريقة القبض");
                return;
            }

            _dto.Amount = amount;
            _dto.Method = (PaymentMethod)PaymentMethodCombo.SelectedItem;
            _dto.UpdatedDate = DateTime.Now;

            var result = await _service.CreateAsync(_dto);

            if (result.Success)
            {
                _timer.Stop();
                DialogResult = true; // مهم عند ShowDialog
                Close();
            }
            else
            {
                MessageBox.Show(result.Message ?? "حدث خطأ أثناء الحفظ", "خطأ");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            DialogResult = false;
            Close();
        }
    }
}
