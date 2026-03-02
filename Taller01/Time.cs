using System;

namespace Taller01
{
    public class Time
    {
        private int _hour;
        private int _millisecond;
        private int _minute;
        private int _second;

        public int Hour
        {
            get => _hour;
            set => _hour = ValidHour(value);
        }

        public int Millisecond
        {
            get => _millisecond;
            set => _millisecond = ValidMillisecond(value);
        }

        public int Minute
        {
            get => _minute;
            set => _minute = ValidMinute(value);
        }

        public int Second
        {
            get => _second;
            set => _second = ValidSecond(value);
        }

        public Time() : this(0, 0, 0, 0) { }
        public Time(int hour) : this(hour, 0, 0, 0) { }
        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }
        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }
        public Time(int hour, int minute, int second, int millisecond)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        private int ValidHour(int hour) => (hour >= 0 && hour <= 23) ? hour : throw new Exception($"The hour: {hour}, is not valid.");
        private int ValidMinute(int minute) => (minute >= 0 && minute <= 59) ? minute : throw new Exception($"The minute: {minute}, is not valid.");
        private int ValidSecond(int second) => (second >= 0 && second <= 59) ? second : throw new Exception($"The second: {second}, is not valid.");
        private int ValidMillisecond(int millisecond) => (millisecond >= 0 && millisecond <= 999) ? millisecond : throw new Exception($"The millisecond: {millisecond}, is not valid.");

        public long ToMilliseconds() => (long)(((Hour * 3600) + (Minute * 60) + Second) * 1000) + Millisecond;
        public long ToSeconds() => ToMilliseconds() / 1000;
        public long ToMinutes() => ToSeconds() / 60;

        public override string ToString()
        {
            int h12 = Hour % 12;
            string tt = Hour < 12 ? "AM" : "PM";
            return $"{h12:00}:{Minute:00}:{Second:00}.{Millisecond:000} {tt}";
        }

        public bool IsOtherDay(Time other)
        {
            return (this.ToMilliseconds() + other.ToMilliseconds()) >= 86400000;
        }

        public Time Add(Time other)
        {
            long totalMs = (this.ToMilliseconds() + other.ToMilliseconds()) % 86400000;
            int h = (int)(totalMs / 3600000);
            int m = (int)((totalMs % 3600000) / 60000);
            int s = (int)((totalMs % 60000) / 1000);
            int ms = (int)(totalMs % 1000);
            return new Time(h, m, s, ms);
        }
    }
}
