using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WPFDataModelFunktionVorlage.Model;

namespace WPFDataModelFunktionVorlage.ViewModels
{
    public class ProductViewModel
    {
        public Product Product { get; set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ProductViewModel(Product product)
        {
            Product = product;

            SaveCommand = new RelayCommand(w =>
            {
                if (w is System.Windows.Window window)
                    window.DialogResult = true;
            });

            CancelCommand = new RelayCommand(w =>
            {
                if (w is System.Windows.Window window)
                    window.DialogResult = false;
            });
        }
    }
}
