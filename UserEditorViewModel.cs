using FluentValidation;
using System.Windows;
using System.Windows.Input;
using TestFluentValidation;
using MessageBox = TestFluentValidation.MessageBox;

public class UserEditorViewModel : ValidatableViewModel<UserEditorViewModel>
{
    private string _Name = "1111";
    private string _Email = "2@g";
    private string _AgeText = "";

    private readonly RelayCommand _SaveCommand;
    public ICommand SaveCommand => _SaveCommand;

    public UserEditorViewModel()
        : base(new UserEditorViewModelValidator(), validateOnStartup: true)
    {
        _SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
        _SaveCommand.RaiseCanExecuteChanged(); // sync initial enabled state
    }

    public string Name
    {
        get => _Name;
        set => SetProperty(ref _Name, value);
    }

    public string Email
    {
        get => _Email;
        set => SetProperty(ref _Email, value);
    }

    public string AgeText
    {
        get => _AgeText;
        set => SetProperty(ref _AgeText, value);
    }

    private bool CanExecuteSave() => !HasErrors; // WARNING không chặn

    private void ExecuteSave()
    {
        MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageType.Confirmation, "Có, thoát ngay", "Không");
        // Nút hiện: [Có, thoát ngay] [Không]
        // Nút hiện: [OK]
    }

    protected override void OnBlockingStateChanged()
    {
        // chỉ refresh khi HasErrors đổi -> không cần gọi ở từng property
        _SaveCommand?.RaiseCanExecuteChanged();
    }
}


public class UserEditorViewModelValidator : AbstractValidator<UserEditorViewModel>
{
    public UserEditorViewModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithSeverity(Severity.Error).WithMessage("Name is required.")
            .Length(3, 50).WithSeverity(Severity.Error).WithMessage("Name must be 3-50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithSeverity(Severity.Error).WithMessage("Email is required.")
            .EmailAddress().WithSeverity(Severity.Error).WithMessage("Email format is invalid.");

        RuleFor(x => x.AgeText)
            .Must(s => int.TryParse(s, out var n) && n >= 1 && n <= 120)
            .WithSeverity(Severity.Error)
            .WithMessage("Age must be between 1 and 120.")
            .When(x => int.TryParse(x.AgeText, out var n) && n != 0);

        // WARNING (không chặn)
        RuleFor(x => x.AgeText)
            .Must(s => int.TryParse(s, out var n) && n != 0)
            .WithSeverity(Severity.Warning)
            .WithMessage("Age is 0. Please double-check.");

    }
}

