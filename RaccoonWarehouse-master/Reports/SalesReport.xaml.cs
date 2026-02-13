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

namespace RaccoonWarehouse.Reports
{
    /// <summary>
    /// Interaction logic for SalesReport.xaml
    /// </summary>
    public partial class SalesReport : Window
    {
        public SalesReport()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // بيانات عرضية لتعبئة DataGrid
            var sampleData = new List<SalesInvoice>
            {
                new SalesInvoice { InvoiceID = "INV001", Date = new DateTime(2025, 9, 1), CustomerName = "زبون 1", Total = 500, PaymentMethod = "نقدي", Status = "تم الدفع" },
                new SalesInvoice { InvoiceID = "INV002", Date = new DateTime(2025, 9, 3), CustomerName = "زبون 2", Total = 1200, PaymentMethod = "آجل", Status = "قيد التحصيل" },
                new SalesInvoice { InvoiceID = "INV003", Date = new DateTime(2025, 9, 5), CustomerName = "زبون 3", Total = 750, PaymentMethod = "نقدي", Status = "تم الدفع" },
                new SalesInvoice { InvoiceID = "INV004", Date = new DateTime(2025, 9, 10), CustomerName = "زبون 1", Total = 300, PaymentMethod = "آجل", Status = "قيد التحصيل" },
                new SalesInvoice { InvoiceID = "INV005", Date = new DateTime(2025, 9, 12), CustomerName = "زبون 2", Total = 900, PaymentMethod = "نقدي", Status = "تم الدفع" }
            };

            SalesReportGrid.ItemsSource = sampleData;
        }
    

    // نموذج البيانات لكل صف
    public class SalesInvoice
    {
        public string InvoiceID { get; set; }
        public DateTime Date { get; set; }
        public string CustomerName { get; set; }
        public double Total { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
    }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void GenerateReportBtn_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
