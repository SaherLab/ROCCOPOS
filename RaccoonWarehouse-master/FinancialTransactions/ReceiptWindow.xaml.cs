using RaccoonWarehouse.Application.Service.FinancialTransactions;
using RaccoonWarehouse.Domain.Enums;
using RaccoonWarehouse.Domain.FinancialTransactions.DTOs;
using System;
using System.Windows;
using System.Windows.Threading;

namespace RaccoonWarehouse.FinancialTransactions
{
    public partial class ReceiptWindow : Window
    {
        private readonly IFinancialTransactionService _service;
        private readonly FinancialTransactionWriteDto _dto;
        private DispatcherTimer _timer;

        public ReceiptWindow(IFinancialTransactionService service)
        {
            InitializeComponent();

            _service = service;

            _dto = new FinancialTransactionWriteDto
            {
                TransactionNumber = GenerateTransactionNumber(),
                Date = DateTime.Now,
                Type = FinancialTransactionType.Receipt,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };

            DataContext = _dto;

            LoadPaymentMethods();
            StartClock();
        }

        private string GenerateTransactionNumber()
            => $"REC-{DateTime.Now:yyyyMMdd-HHmmss}";

        private void LoadPaymentMethods()
        {
            PaymentMethodCombo.ItemsSource = Enum.GetValues(typeof(PaymentMethod));
        }

        private void StartClock()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += (_, _) =>
            {
                _dto.Date = DateTime.Now;
                DataContext = null;
                DataContext = _dto;
            };

            _timer.Start();
        }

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
                MessageBox.Show("تم تسجيل سند القبض بنجاح ✅");
                Close();
            }
            else
            {
                MessageBox.Show(result.Message ?? "حدث خطأ أثناء الحفظ");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
