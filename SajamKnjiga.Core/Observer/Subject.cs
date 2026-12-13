namespace SajamKnjiga.Core.Observer;

// Preuzeto sa vjezbi 6 (Observer, CRUDExample)
// Cuva listu posmatraca i obavjestava ih kada se podaci promijene.
public class Subject
{
    private readonly List<IObserver> _observers = new();

    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (IObserver observer in _observers)
        {
            observer.Update();
        }
    }
}
