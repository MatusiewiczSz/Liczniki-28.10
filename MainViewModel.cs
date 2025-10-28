using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Liczniki_SM.Models;
using Liczniki_SM.Services;

namespace Liczniki_SM.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly IDataService _dataService;

    public ObservableCollection<Counter> Counters { get; } = new();

    private string _newCounterName = string.Empty;
    public string NewCounterName
    {
        get => _newCounterName;
        set
        {
            _newCounterName = value;
            OnPropertyChanged();
        }
    }

    private int _newCounterInitialValue;
    public int NewCounterInitialValue
    {
        get => _newCounterInitialValue;
        set
        {
            _newCounterInitialValue = value;
            OnPropertyChanged();
        }
    }

    public Command AddCounterCommand { get; }
    public Command<Counter> IncrementCommand { get; }
    public Command<Counter> DecrementCommand { get; }
    public Command<Counter> DeleteCounterCommand { get; }

    public MainViewModel(IDataService dataService)
    {
        _dataService = dataService;

        AddCounterCommand = new Command(AddCounter, CanAddCounter);
        IncrementCommand = new Command<Counter>(IncrementCounter);
        DecrementCommand = new Command<Counter>(DecrementCounter);
        DeleteCounterCommand = new Command<Counter>(DeleteCounter);

        // Subskrypcja zmian właściwości dla walidacji
        PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(NewCounterName))
                AddCounterCommand.ChangeCanExecute();
        };

        InitializeAsync();
    }

    private async void InitializeAsync()
    {
        var savedCounters = await _dataService.LoadCountersAsync();
        foreach (var counter in savedCounters)
        {
            Counters.Add(counter);

            // Subskrypcja zmian wartości licznika
            counter.PropertyChanged += async (s, e) =>
            {
                if (e.PropertyName == nameof(Counter.Value))
                {
                    await _dataService.SaveCounterAsync(counter);
                }
            };
        }
    }

    private bool CanAddCounter()
    {
        return !string.IsNullOrWhiteSpace(NewCounterName);
    }

    private async void AddCounter()
    {
        if (!CanAddCounter())
            return;

        var counter = new Counter(NewCounterName.Trim(), NewCounterInitialValue);

        // Subskrypcja zmian wartości licznika
        counter.PropertyChanged += async (s, e) =>
        {
            if (e.PropertyName == nameof(Counter.Value))
            {
                await _dataService.SaveCounterAsync(counter);
            }
        };

        Counters.Add(counter);
        await _dataService.SaveCounterAsync(counter);

        // Reset pól formularza
        NewCounterName = string.Empty;
        NewCounterInitialValue = 0;
    }

    private void IncrementCounter(Counter counter)
    {
        counter?.Increment();
    }

    private void DecrementCounter(Counter counter)
    {
        counter?.Decrement();
    }

    private async void DeleteCounter(Counter counter)
    {
        if (counter != null)
        {
            Counters.Remove(counter);
            // Aktualizacja całej listy po usunięciu
            await _dataService.SaveCountersAsync(Counters.ToList());
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}