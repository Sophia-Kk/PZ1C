using System;

namespace CounterApp
{
    public class Counter
    {
        private int minimum;
        private int maximum;
        private int current;
        private int step;

        public Counter() : this(0, 100, 0, 1)
        {
        }

        public Counter(int minimum, int maximum, int step) : this(minimum, maximum, minimum, step)
        {
        }

        public Counter(int minimum, int maximum, int current, int step)
        {
            if (minimum > maximum)
                throw new ArgumentException("Мінімальне значення не може бути більшим за максимальне");
            if (step <= 0)
                throw new ArgumentOutOfRangeException(nameof(step), "Крок приросту має бути додатним");
            if (current < minimum || current > maximum)
                throw new ArgumentOutOfRangeException(nameof(current), "Поточне значення поза межами лічильника");
            this.minimum = minimum;
            this.maximum = maximum;
            this.current = current;
            this.step = step;
        }

        public Counter(Counter other) : this(other.minimum, other.maximum, other.current, other.step)
        {
        }

        public int Minimum
        {
            get { return minimum; }
        }

        public int Maximum
        {
            get { return maximum; }
        }

        public int Step
        {
            get { return step; }
        }

        public int Current
        {
            get { return current; }
        }

        public void Increment()
        {
            throw new NotImplementedException();
        }

        public void Decrement()
        {
            throw new NotImplementedException();
        }

        public override bool Equals(object obj)
        {
            throw new NotImplementedException();
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}
