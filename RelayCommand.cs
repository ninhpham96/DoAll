using System;
using System.Windows.Input;

public class RelayCommand : ICommand
{
    private readonly Action _Execute;
    private readonly Func<bool>? _CanExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _Execute = execute;
        _CanExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _CanExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => _Execute();

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
