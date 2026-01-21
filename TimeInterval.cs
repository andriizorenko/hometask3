using System;

public sealed class TimeInterval
{
    private readonly int _start;
    private readonly int _end;

    public int Start => _start;
    public int End => _end;

    public TimeInterval(int startMinute, int endMinute)
    {
        ValidateBounds(startMinute, endMinute);
        _start = startMinute;
        _end = endMinute;
    }

    public TimeInterval(string s)
    {
        if (s is null) throw new ArgumentNullException(nameof(s));

        var parts = s.Split('-', StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
            throw new FormatException("Expected format: HH:MM-HH:MM");

        int start = ParseTimeToMinutes(parts[0]);
        int end = ParseTimeToMinutes(parts[1]);

        ValidateBounds(start, end);
        _start = start;
        _end = end;
    }

    public static TimeInterval FromString(string s) => new TimeInterval(s);

    public override string ToString()
        => $"[{MinutesToTime(_start)}–{MinutesToTime(_end)}]";

    public override bool Equals(object? obj)
    {
        if (obj is not TimeInterval other) return false;
        return _start == other._start && _end == other._end;
    }

    public override int GetHashCode()
        => HashCode.Combine(_start, _end);

    public int Length() => _end - _start;

    public bool Overlaps(TimeInterval other)
    {
        if (other is null) throw new ArgumentNullException(nameof(other));
        return _start <= other._end && other._start <= _end;
    }

    public bool Overlaps(int minute)
        => minute >= _start && minute <= _end;

    public int this[int i] => i switch
    {
        0 => _start,
        1 => _end,
        _ => throw new IndexOutOfRangeException("Index must be 0 (start) or 1 (end).")
    };

    public int this[string name]
    {
        get
        {
            if (name is null) throw new ArgumentNullException(nameof(name));

            if (name.Equals("start", StringComparison.OrdinalIgnoreCase)) return _start;
            if (name.Equals("end", StringComparison.OrdinalIgnoreCase)) return _end;

            throw new ArgumentException("Name must be 'start' or 'end'.", nameof(name));
        }
    }

    public static bool operator ==(TimeInterval? a, TimeInterval? b)
        => Equals(a, b);

    public static bool operator !=(TimeInterval? a, TimeInterval? b)
        => !Equals(a, b);

    public static TimeInterval operator +(TimeInterval a, TimeInterval b)
    {
        if (a is null) throw new ArgumentNullException(nameof(a));
        if (b is null) throw new ArgumentNullException(nameof(b));

        return new TimeInterval(Math.Min(a._start, b._start), Math.Max(a._end, b._end));
    }

    public static TimeInterval operator *(TimeInterval a, TimeInterval b)
    {
        if (a is null) throw new ArgumentNullException(nameof(a));
        if (b is null) throw new ArgumentNullException(nameof(b));

        int start = Math.Max(a._start, b._start);
        int end = Math.Min(a._end, b._end);

        if (start > end)
            throw new InvalidOperationException("Intervals do not intersect.");

        return new TimeInterval(start, end);
    }

    public static explicit operator int(TimeInterval t)
    {
        if (t is null) throw new ArgumentNullException(nameof(t));
        return t.Length();
    }

    private static void ValidateBounds(int start, int end)
    {
        if (start < 0 || start > 1440) throw new ArgumentOutOfRangeException(nameof(start));
        if (end < 0 || end > 1440) throw new ArgumentOutOfRangeException(nameof(end));
        if (end < start) throw new ArgumentException("End must be >= start.");
    }

    private static int ParseTimeToMinutes(string time)
    {
        var parts = time.Split(':', StringSplitOptions.TrimEntries);
        if (parts.Length != 2) throw new FormatException("Expected HH:MM");

        if (!int.TryParse(parts[0], out int hh) || !int.TryParse(parts[1], out int mm))
            throw new FormatException("Invalid time numbers.");

        if (hh < 0 || hh > 23) throw new FormatException("Hours must be 0..23.");
        if (mm < 0 || mm > 59) throw new FormatException("Minutes must be 0..59.");

        return hh * 60 + mm;
    }

    private static string MinutesToTime(int minutes)
    {
        int hh = minutes / 60;
        int mm = minutes % 60;
        return $"{hh:00}:{mm:00}";
    }
}
