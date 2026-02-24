using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WPFDataModelFunktionVorlage
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        // Prüft, ob Command ausgeführt werden darf
        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        // Führt den Command aus
        public void Execute(object? parameter) => _execute(parameter);

        // Event, damit WPF UI weiß, dass CanExecute sich geändert hat
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
