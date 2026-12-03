using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SupermarketMdiApp
{
    // Model Sản phẩm cho Form Danh mục (tự động đồng bộ 2 chiều với DataGridView)
    public class Product : INotifyPropertyChanged
    {
        private string _productId;
        private string _productName;
        private string _category;
        private decimal _price;
        private int _quantity;

        public string ProductId
        {
            get => _productId;
            set { if (_productId != value) { _productId = value; OnPropertyChanged(); } }
        }

        public string ProductName
        {
            get => _productName;
            set { if (_productName != value) { _productName = value; OnPropertyChanged(); } }
        }

        public string Category
        {
            get => _category;
            set { if (_category != value) { _category = value; OnPropertyChanged(); } }
        }

        public decimal Price
        {
            get => _price;
            set { if (_price != value) { _price = value; OnPropertyChanged(); } }
        }

        public int Quantity
        {
            get => _quantity;
            set { if (_quantity != value) { _quantity = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Model dòng kết quả Báo cáo doanh thu (nạp bất đồng bộ)
    public class RevenueReportItem
    {
        public string CategoryName { get; set; }
        public int TotalOrders { get; set; }
        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
        public decimal Profit { get; set; }
    }

    // Model log đơn hàng đồng bộ thời gian thực từ luồng ngầm
    public class RealtimeOrderLog
    {
        public string SyncTime { get; set; }
        public string OrderCode { get; set; }
        public string CustomerName { get; set; }
        public decimal OrderAmount { get; set; }
        public decimal ExchangeRate { get; set; }
    }
}