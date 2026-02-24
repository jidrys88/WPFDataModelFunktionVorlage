using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WPFDataModelFunktionVorlage.Model;

namespace WPFDataModelFunktionVorlage.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<Product> Products { get; set; } = new();

        public ICommand NewCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            // Dummy Daten
            Products.Add(new Product { Id = 1, Name = "Produkt A", Price = 10 });
            Products.Add(new Product { Id = 2, Name = "Produkt B", Price = 20 });

            NewCommand = new RelayCommand(_ => OpenProductWindow(null));
            EditCommand = new RelayCommand(p => OpenProductWindow(p as Product), p => p != null);
            DeleteCommand = new RelayCommand(p => DeleteProduct(p as Product), p => p != null);
        }

        private void OpenProductWindow(Product? product)
        {
            var window = new Views.ProductWindow();
            if (product != null)
                window.DataContext = new ProductViewModel(product);
            else
                window.DataContext = new ProductViewModel(new Product());

            if (window.ShowDialog() == true)
            {
                var vm = window.DataContext as ProductViewModel;
                if (product == null)
                {
                    // Neu
                    Products.Add(vm!.Product);
                }
                else
                {
                    // Bearbeiten: ObservableCollection aktualisiert automatisch
                }
            }
        }

        private void DeleteProduct(Product? product)
        {
            if (product != null)
                Products.Remove(product);
        }
    }
}
