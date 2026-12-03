using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DeviceManagerApp
{
    public class Device : INotifyPropertyChanged
    {
        private string _deviceId;
        private string _deviceName;
        private string _category;
        private decimal _price;
        private int _quantity;

        public string DeviceId
        {
            get => _deviceId;
            set
            {
                if (_deviceId != value)
                {
                    _deviceId = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DeviceName
        {
            get => _deviceName;
            set
            {
                if (_deviceName != value)
                {
                    _deviceName = value;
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

        // Sự kiện thông báo thay đổi thuộc tính cho BindingList<Device>
        public event PropertyChangedEventHandler PropertyChanged;

        // CallerMemberName tự động lấy tên thuộc tính đang gọi hàm này
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}