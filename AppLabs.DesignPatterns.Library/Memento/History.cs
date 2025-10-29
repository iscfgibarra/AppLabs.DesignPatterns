namespace AppLabs.DesignPatterns.Library.Memento;

public class History<T>  where T : class
{
    public List<T> States { get; set; } = new List<T>();
    
    public void Push(T state)
    {
        States.Add(state);
    }

    public T Pop()
    {
        var lastState = States.Last();
        States.Remove(lastState);
        return lastState;
    }
    
}