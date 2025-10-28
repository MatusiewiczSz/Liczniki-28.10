using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Liczniki_SM.Models;

public class Counter : INotifyPropertyChanged
{
    private string _name;
    private int _value;
    private int _initialValue;

    public string Id { get; } = Guid.NewGuid().ToString();

    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }

    public int Value
    {
        get => _value;
        set
        {
            _value = value;
            OnPropertyChanged();
        }
    }

    public int InitialValue
    {
        get => _initialValue;
        set
        {
            _initialValue = value;
            OnPropertyChanged();
        }
    }

    public Counter(string name, int initialValue = 0)
    {
        Name = name;
        InitialValue = initialValue;
        Value = initialValue;
    }

    public void Increment()
    {
        Value++;
    }

    public void Decrement()
    {
        Value--;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}