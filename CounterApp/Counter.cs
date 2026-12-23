using System;

namespace CounterApp
{
    public class Counter : ICounter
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

        public Counter(Counter other) : this(CheckNotNull(other).minimum, other.maximum, other.current, other.step)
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
            if ((long)current + step > maximum)
                throw new InvalidOperationException("Лічильник не може перевищити максимальне значення");
            current += step;
        }

        public void Decrement()
        {
            if ((long)current - step < minimum)
                throw new InvalidOperationException("Лічильник не може стати меншим за мінімальне значення");
            current -= step;
        }

        public override bool Equals(object obj)
        {
            Counter other = obj as Counter;
            if (other == null)
                return false;
            return minimum == other.minimum && maximum == other.maximum
                && current == other.current && step == other.step;
        }

        public override int GetHashCode()
        {
            return ((minimum * 31 + maximum) * 31 + current) * 31 + step;
        }

        public override string ToString()
        {
            return current + " [" + minimum + "; " + maximum + "], крок " + step;
        }

        private static Counter CheckNotNull(Counter other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return other;
        }
    }
}
