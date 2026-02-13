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
    /// Interaction logic for StockMovementsReport.xaml
    /// </summary>
    public partial class StockMovementsReport : Window
    {
        public StockMovementsReport()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // بيانات عرضية لتعبئة DataGrid
            var sampleData = new List<StockMovement>
            {
                new StockMovement { MovementID = "M001", Date = new DateTime(2025,9,1), ProductName = "صنف 1", Quantity = 50, MovementType = "ادخال", WarehouseName = "المستودع الرئيسي" },
                new StockMovement { MovementID = "M002", Date = new DateTime(2025,9,2), ProductName = "صنف 2", Quantity = 30, MovementType = "اخراج", WarehouseName = "المستودع الرئيسي" },
                new StockMovement { MovementID = "M003", Date = new DateTime(2025,9,3), ProductName = "صنف 3", Quantity = 20, MovementType = "ادخال", WarehouseName = "مستودع الفرع" },
                new StockMovement { MovementID = "M004", Date = new DateTime(2025,9,5), ProductName = "صنف 1", Quantity = 10, MovementType = "اخراج", WarehouseName = "المستودع الرئيسي" },
                new StockMovement { MovementID = "M005", Date = new DateTime(2025,9,6), ProductName = "صنف 2", Quantity = 25, MovementType = "ادخال", WarehouseName = "مستودع الفرع" }
            };

            StockMovementsGrid.ItemsSource = sampleData;
        }
    

    // نموذج البيانات لكل صف
    public class StockMovement
    {
        public string MovementID { get; set; }
        public DateTime Date { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public string MovementType { get; set; }
        public string WarehouseName { get; set; }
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
