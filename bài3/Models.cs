using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace SupermarketMdiApp
{
    // Model Sản phẩm (Kế thừa Bài 1 & 2)
    public class Product : INotifyPropertyChanged
    {
        private string _productId;
        private string _productName;
        private string _category;
        private decimal _price;
        private int _quantity;
        private string _imagePath;

        public string ProductId
        {
            get => _productId;
            set { _productId = value; OnPropertyChanged(); }
        }

        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalValue)); }
        }

        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalValue)); }
        }

        public string ImagePath
        {
            get => _imagePath;
            set { _imagePath = value; OnPropertyChanged(); OnPropertyChanged(nameof(ImageFileName)); }
        }

        public string ImageFileName =>
            string.IsNullOrWhiteSpace(ImagePath) ? "(Chưa có ảnh)" : Path.GetFileName(ImagePath);

        public decimal TotalValue => Price * Quantity;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Model Dữ liệu Báo cáo Doanh thu (Scenario B)
    public class RevenueReportItem
    {
        public string Category { get; set; }
        public int TotalOrders { get; set; }
        public int ItemsSold { get; set; }
        public decimal GrossRevenue { get; set; }
        public decimal EstimatedProfit { get; set; }
    }

    // Model Nhật ký Đồng bộ Thời gian thực (Scenario C)
    public class RealtimeSyncLog
    {
        public string SyncTime { get; set; }
        public string EventType { get; set; }
        public string Detail { get; set; }
        public string ThreadInfo { get; set; }
    }
}