using FluentValidation;
using FluentValidation.Results;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

public abstract class ValidatableViewModel<T> : INotifyPropertyChanged, INotifyDataErrorInfo
    where T : class
{
    protected readonly IValidator<T> Validator;

    // Lưu cả message + severity theo property
    private readonly Dictionary<string, List<ValidationIssue>> _IssuesByPropertyName = new();

    private bool _LastHasErrors;
    private bool _LastHasWarnings;

    protected ValidatableViewModel(IValidator<T> validator, bool validateOnStartup = true)
    {
        Validator = validator;

        if (validateOnStartup)
            ValidateAll();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    /// <summary>
    /// Chỉ tính Severity.Error (KHÔNG tính Warning)
    /// </summary>
    public bool HasErrors =>
        _IssuesByPropertyName.Values.Any(list => list.Any(x => x.Severity == Severity.Error));

    public bool HasWarnings =>
        _IssuesByPropertyName.Values.Any(list => list.Any(x => x.Severity == Severity.Warning));

    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
            return _IssuesByPropertyName.SelectMany(x => x.Value).Select(x => x.Message);

        return _IssuesByPropertyName.TryGetValue(propertyName, out var items)
            ? items.Select(x => x.Message)
            : Enumerable.Empty<string>();
    }

    protected bool SetProperty<TValue>(
        ref TValue field,
        TValue value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<TValue>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);

        ValidateProperty(propertyName);

        return true;
    }

    /// <summary>
    /// Validate 1 property, update error store + notify WPF
    /// </summary>
    protected void ValidateProperty(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
            return;

        var instance = (T)(object)this;

        ValidationResult result = Validator.Validate(
            instance,
            options => options.IncludeProperties(propertyName));

        // remove old issues for this property
        _IssuesByPropertyName.Remove(propertyName);

        var newItems = result.Errors
            .Where(x => x.PropertyName == propertyName)
            .Select(x => new ValidationIssue(x.ErrorMessage, x.Severity))
            .ToList();

        if (newItems.Count != 0)
            _IssuesByPropertyName[propertyName] = newItems;

        // Notify WPF that errors for this property changed
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));

        // Notify HasErrors / HasWarnings only when they actually changed
        NotifyAggregatesIfChanged();
    }

    public void ValidateAll()
    {
        var instance = (T)(object)this;
        ValidationResult result = Validator.Validate(instance);

        _IssuesByPropertyName.Clear();

        foreach (var group in result.Errors.GroupBy(x => x.PropertyName))
        {
            _IssuesByPropertyName[group.Key] = [.. group.Select(x => new ValidationIssue(x.ErrorMessage, x.Severity))];

            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(group.Key));
        }

        NotifyAggregatesIfChanged(force: true);
    }

    /// <summary>
    /// Optional: clear all issues (e.g. reset form)
    /// </summary>
    public void ClearIssues()
    {
        var keys = _IssuesByPropertyName.Keys.ToList();
        _IssuesByPropertyName.Clear();

        foreach (var key in keys)
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(key));

        NotifyAggregatesIfChanged(force: true);
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void NotifyAggregatesIfChanged(bool force = false)
    {
        var hasErrorsNow = HasErrors;
        var hasWarningsNow = HasWarnings;

        if (force || _LastHasErrors != hasErrorsNow)
        {
            _LastHasErrors = hasErrorsNow;
            OnPropertyChanged(nameof(HasErrors));
            OnBlockingStateChanged(); // hook để refresh command
        }

        if (force || _LastHasWarnings != hasWarningsNow)
        {
            _LastHasWarnings = hasWarningsNow;
            OnPropertyChanged(nameof(HasWarnings));
        }
    }

    /// <summary>
    /// Override nếu bạn muốn tự refresh command khi HasErrors đổi.
    /// </summary>
    protected virtual void OnBlockingStateChanged()
    {
        // default: do nothing
    }

    protected sealed record ValidationIssue(string Message, Severity Severity);
}
