using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_StreetFood.Common
{
    [Serializable]
    public class Food : INotifyPropertyChanged
    {
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public int Price { get; set; } 
        public string DescriptionField { get; set; } 
        public string ImagePath { get; set; } 
        public string RtfFilePath { get; set; } 
        public DateTime DateAdded { get; set; } 

        public Food(int price, string descriptionField, string imagePath, string rtfFilePath)
        {
            IsSelected = false;
            Price = price;
            DescriptionField = descriptionField;
            ImagePath = imagePath;
            RtfFilePath = rtfFilePath;
            DateAdded = DateTime.Now;
        }

        
        public Food()
        {
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

