namespace CounterApp
{
    public interface ICounter
    {
        int Current { get; }

        void Increment();

        void Decrement();
    }
}
