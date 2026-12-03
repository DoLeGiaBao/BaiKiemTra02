using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace InventoryManagerApp
{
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
            set
            {
                if (_productId != value)
                {
                    _productId = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ProductName
        {
            get => _productName;
            set
            {
                if (_productName != value)
                {
                    _productName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Category
        {
            get => _category;
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged();
                }
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (_price != value)
                {
                    _price = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ImagePath
        {
            get => _imagePath;
            set
            {
                if (_imagePath != value)
                {
                    _imagePath = value;
                    OnPropertyChanged();
                    // Thông báo thêm cho thuộc tính chỉ đọc ImageFileName để lưới tự cập nhật tên file
                    OnPropertyChanged(nameof(ImageFileName));
                }
            }
        }

        // Thuộc tính chỉ đọc trích xuất tên file từ đường dẫn đầy đủ để hiển thị gọn trên DataGridView
        public string ImageFileName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImagePath))
                    return string.Empty;

                try
                {
                    return Path.GetFileName(ImagePath);
                }
                catch
                {
                    return string.Empty;
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}