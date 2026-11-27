using System.Globalization;

#pragma warning disable SYSLIB0050 // ICloneable is required by the assignment.

namespace Session7;

// ==================== Part 1: Interfaces ====================

internal interface IMoveable
{
    void MoveForward();
    void MoveBackward();
}

internal interface IFlyable
{
    void MoveUp();
    void MoveDown();
}

/// <summary>An interface that inherits other interfaces without declaring any new member.</summary>
internal interface IVehicle : IMoveable, IFlyable
{
}

/// <summary>Q9: the pre-interface problem - one class is forced to know every kind of movement.</summary>
internal class CarWithoutInterface
{
    public void MoveForward() => Console.WriteLine("CarWithoutInterface: moving forward on the ground.");
    public void MoveBackward() => Console.WriteLine("CarWithoutInterface: moving backward on the ground.");
    public void MoveUp() => Console.WriteLine("CarWithoutInterface: cannot move up (meaningless method).");
    public void MoveDown() => Console.WriteLine("CarWithoutInterface: cannot move down (meaningless method).");
}

/// <summary>Q11: a car only implements the movement it actually has.</summary>
internal class Car : IMoveable
{
    public void MoveForward() => Console.WriteLine("Car: moving forward on the ground.");
    public void MoveBackward() => Console.WriteLine("Car: moving backward on the ground.");
}

/// <summary>Q11: a ship only implements the movement it actually has.</summary>
internal class Ship : IMoveable
{
    public void MoveForward() => Console.WriteLine("Ship: moving forward on the sea.");
    public void MoveBackward() => Console.WriteLine("Ship: moving backward on the sea.");
}

/// <summary>Q11: an airplane implements both contracts.</summary>
internal class Airplane : IMoveable, IFlyable
{
    public void MoveForward() => Console.WriteLine("Airplane: moving forward in the air.");
    public void MoveBackward() => Console.WriteLine("Airplane: moving backward in the air.");
    public void MoveUp() => Console.WriteLine("Airplane: moving up in the air.");
    public void MoveDown() => Console.WriteLine("Airplane: moving down in the air.");
}

/// <summary>Q14: explicit interface implementation - the method is not part of the class's public surface.</summary>
internal class ShipExplicit : IMoveable
{
    void IMoveable.MoveForward() => Console.WriteLine("ShipExplicit: moving forward on the sea (explicit).");

    public void MoveBackward() => Console.WriteLine("ShipExplicit: moving backward on the sea.");
}

/// <summary>Q13: one class implementing the composed interface; every method is virtual.</summary>
internal class Vehicle : IVehicle
{
    public virtual void MoveForward() => Console.WriteLine("Vehicle: moving forward.");
    public virtual void MoveBackward() => Console.WriteLine("Vehicle: moving backward.");
    public virtual void MoveUp() => Console.WriteLine("Vehicle: moving up.");
    public virtual void MoveDown() => Console.WriteLine("Vehicle: moving down.");
}

// ==================== Assignment 04 - First Project: Point3D ====================

/// <summary>3D point with chained constructors, value equality, compare and clone support.</summary>
internal class Point3D : IComparable, ICloneable
{
    public Point3D() : this(0, 0, 0)
    {
    }

    public Point3D(int x) : this(x, 0, 0)
    {
    }

    public Point3D(int x, int y) : this(x, y, 0)
    {
    }

    public Point3D(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public int X { get; set; }
    public int Y { get; set; }
    public int Z { get; set; }

    public override string ToString() => $"Point Coordinates: ({X}, {Y}, {Z})";

    /// <summary>Sorts by X, then by Y, then by Z.</summary>
    public int CompareTo(object? obj)
    {
        if (obj is not Point3D other)
        {
            return 1;
        }

        var byX = X.CompareTo(other.X);
        if (byX != 0)
        {
            return byX;
        }

        var byY = Y.CompareTo(other.Y);
        return byY != 0 ? byY : Z.CompareTo(other.Z);
    }

    public object Clone() => new Point3D(X, Y, Z);

    public override bool Equals(object? obj) =>
        obj is Point3D other && X == other.X && Y == other.Y && Z == other.Z;

    public override int GetHashCode() => HashCode.Combine(X, Y, Z);

    public static bool operator ==(Point3D? left, Point3D? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Point3D? left, Point3D? right) => !(left == right);
}

// ==================== Assignment 04 - Second Project: Maths ====================

/// <summary>A static class: its methods are called without creating an instance.</summary>
internal static class Maths
{
    public static double Add(double a, double b) => a + b;
    public static double Subtract(double a, double b) => a - b;
    public static double Multiply(double a, double b) => a * b;

    /// <summary>Dividing by zero produces Infinity/NaN for doubles, so it never throws.</summary>
    public static double Divide(double a, double b) => a / b;
}

// ==================== Assignment 04 - Third Project + Session 09: Duration ====================

/// <summary>Duration normalised to total seconds, with object members and operators overloaded.</summary>
internal class Duration
{
    public Duration(int hours, int minutes, int seconds)
        : this(hours * 3600 + minutes * 60 + seconds)
    {
    }

    public Duration(int totalSeconds)
    {
        TotalSeconds = Math.Max(0, totalSeconds);
    }

    public int TotalSeconds { get; private set; }
    public int Hours => TotalSeconds / 3600;
    public int Minutes => (TotalSeconds % 3600) / 60;
    public int Seconds => TotalSeconds % 60;

    public override string ToString()
    {
        var text = Hours != 0 ? $"Hours: {Hours}, " : string.Empty;
        return $"{text}Minutes :{Minutes}, Seconds :{Seconds}";
    }

    public override bool Equals(object? obj) =>
        obj is Duration other && other.TotalSeconds == TotalSeconds;

    public override int GetHashCode() => TotalSeconds.GetHashCode();

    public static Duration operator +(Duration left, Duration right) =>
        new(left.TotalSeconds + right.TotalSeconds);

    public static Duration operator +(Duration left, int seconds) =>
        new(left.TotalSeconds + seconds);

    public static Duration operator +(int seconds, Duration right) =>
        new(seconds + right.TotalSeconds);

    public static Duration operator -(Duration left, Duration right) =>
        new(Math.Max(0, left.TotalSeconds - right.TotalSeconds));

    public static Duration operator ++(Duration value)
    {
        value.TotalSeconds += 60;
        return value;
    }

    public static Duration operator --(Duration value)
    {
        value.TotalSeconds = Math.Max(0, value.TotalSeconds - 60);
        return value;
    }

    public static bool operator >(Duration left, Duration right) => left.TotalSeconds > right.TotalSeconds;
    public static bool operator <(Duration left, Duration right) => left.TotalSeconds < right.TotalSeconds;
    public static bool operator >=(Duration left, Duration right) => left.TotalSeconds >= right.TotalSeconds;
    public static bool operator <=(Duration left, Duration right) => left.TotalSeconds <= right.TotalSeconds;
    public static bool operator true(Duration value) => value.TotalSeconds > 0;
    public static bool operator false(Duration value) => value.TotalSeconds <= 0;

    public static explicit operator DateTime(Duration value) => DateTime.Today.AddSeconds(value.TotalSeconds);
}

// ==================== Main ====================

internal static class Program
{
    private static void Main()
    {
        InterfacesPart();
        Console.WriteLine();
        Point3DProject();
        Console.WriteLine();
        MathsProject();
        Console.WriteLine();
        DurationProject();
    }

    // ---------- Part 1 ----------

    private static void InterfacesPart()
    {
        Console.WriteLine("===== Part 1: Interfaces (Q9-Q14) =====");

        Console.WriteLine("--- Q9: the problem before interfaces ---");
        new CarWithoutInterface().MoveForward();
        new CarWithoutInterface().MoveUp();
        Console.WriteLine("Problem: a class that only moves on the ground is forced to implement MoveUp/MoveDown.");
        Console.WriteLine("The methods exist but are meaningless, every vehicle must carry all four, and clients");
        Console.WriteLine("cannot ask for 'only flying' or 'only ground' behaviour. Interfaces split the contracts.");
        Console.WriteLine();

        Console.WriteLine("--- Q11/Q12: concrete types ---");
        var car = new Car();
        car.MoveForward();
        car.MoveBackward();

        var ship = new Ship();
        ship.MoveForward();
        ship.MoveBackward();

        var airplane = new Airplane();
        airplane.MoveForward();
        airplane.MoveBackward();
        airplane.MoveUp();
        airplane.MoveDown();
        Console.WriteLine();

        Console.WriteLine("--- Q12: through interface references ---");
        IMoveable carRef = new Car();
        IMoveable planeRef = new Airplane();
        carRef.MoveForward();
        carRef.MoveBackward();
        planeRef.MoveForward();
        planeRef.MoveBackward();
        Console.WriteLine("Can we call planeRef.MoveUp()? No: the declared reference type IMoveable has no MoveUp().");
        Console.WriteLine("We need an IFlyable reference (or Airplane, or the combined IVehicle reference).");
        IFlyable flyRef = (IFlyable)planeRef; // the object really is an Airplane, so this cast succeeds
        flyRef.MoveUp();
        Console.WriteLine();

        Console.WriteLine("--- Q13: interface inheritance ---");
        IVehicle vehicle = new Vehicle();
        vehicle.MoveForward();
        vehicle.MoveBackward();
        vehicle.MoveUp();
        vehicle.MoveDown();
        Console.WriteLine("Benefit: IVehicle composes both contracts once. One reference exposes all movement");
        Console.WriteLine("capabilities, no members are repeated, and any type implementing both can be used here.");
        Console.WriteLine();

        Console.WriteLine("--- Q14: explicit interface implementation ---");
        var explicitShip = new ShipExplicit();
        ((IMoveable)explicitShip).MoveForward();
        explicitShip.MoveBackward();
        Console.WriteLine("Calling explicitShip.MoveForward() directly does NOT compile: the method is not a public");
        Console.WriteLine("member of ShipExplicit. It is only reachable through an IMoveable reference (a cast).");
    }

    // ---------- First project ----------

    private static void Point3DProject()
    {
        Console.WriteLine("===== Assignment 04 - First Project: Point3D =====");

        var sample = new Point3D(10, 10, 10);
        Console.WriteLine(sample);

        var p1 = ReadPoint("P1");
        var p2 = ReadPoint("P2");
        Console.WriteLine($"P1 = {p1}");
        Console.WriteLine($"P2 = {p2}");
        Console.WriteLine();

        Console.WriteLine("--- Q4: does == work properly? ---");
        object rawA = new Point3D(10, 10, 10);
        object rawB = new Point3D(10, 10, 10);
        Console.WriteLine($"Two different objects with equal coordinates, compared as object: {rawA == rawB}");
        Console.WriteLine("By default == compares references, so it is false. Point3D therefore overloads ==");
        Console.WriteLine($"Two Point3D values (10,10,10) with the overloaded operator: {new Point3D(10, 10, 10) == new Point3D(10, 10, 10)}");
        Console.WriteLine($"Our two points from input are equal: {p1 == p2}");
        Console.WriteLine();

        Console.WriteLine("--- Q5/Q6: sort and clone ---");
        var points = new[]
        {
            new Point3D(3, 1, 5),
            new Point3D(1, 9, 2),
            new Point3D(1, 2, 8),
            new Point3D(2, 1, 7)
        };

        Array.Sort(points);
        foreach (var point in points)
        {
            Console.WriteLine(point);
        }

        var clone = (Point3D)p1.Clone();
        Console.WriteLine($"Clone of P1: {clone}, same value: {clone == p1}, same object: {ReferenceEquals(clone, p1)}");
        Console.WriteLine($"Interfaces implemented: {string.Join(", ", typeof(Point3D).GetInterfaces().Select(i => i.Name))}");
    }

    private static Point3D ReadPoint(string name) => new(
        ReadIntSafe($"Enter X of {name}: "),
        ReadIntSafe($"Enter Y of {name}: "),
        ReadIntSafe($"Enter Z of {name}: "));

    // ---------- Second project ----------

    private static void MathsProject()
    {
        Console.WriteLine("===== Assignment 04 - Second Project: Maths =====");

        const double a = 12;
        const double b = 4;

        Console.WriteLine($"Maths.Add({a}, {b}) = {Maths.Add(a, b)}");
        Console.WriteLine($"Maths.Subtract({a}, {b}) = {Maths.Subtract(a, b)}");
        Console.WriteLine($"Maths.Multiply({a}, {b}) = {Maths.Multiply(a, b)}");
        Console.WriteLine($"Maths.Divide({a}, {b}) = {Maths.Divide(a, b)}");
        Console.WriteLine("No instance was created: the class and all four methods are static.");
    }

    // ---------- Third project ----------

    private static void DurationProject()
    {
        Console.WriteLine("===== Assignment 04 - Third Project + Session 09: Duration =====");

        var d1 = new Duration(1, 10, 15);
        var from3600 = new Duration(3600);
        var from7800 = new Duration(7800);
        var from666 = new Duration(666);

        Console.WriteLine(d1);
        Console.WriteLine(from3600);
        Console.WriteLine(from7800);
        Console.WriteLine(from666);
        Console.WriteLine($"Equals and GetHashCode: {new Duration(3600).Equals(new Duration(1, 0, 0))}, " +
                          $"{new Duration(3600).GetHashCode() == new Duration(1, 0, 0).GetHashCode()}");
        Console.WriteLine();

        var left = new Duration(1, 10, 15);
        var right = new Duration(2, 10, 0);
        Console.WriteLine($"D1 + D2      = {left + right}");
        Console.WriteLine($"D1 + 7800    = {left + 7800}");
        Console.WriteLine($"666 + D3     = {666 + from666}");
        Console.WriteLine($"D1 - D2      = {left - right}");

        var increment = new Duration(1, 10, 15);
        var afterIncrement = ++increment;
        Console.WriteLine($"++D1         = {afterIncrement}");

        var decrement = new Duration(2, 10, 0);
        var afterDecrement = --decrement;
        Console.WriteLine($"--D2         = {afterDecrement}");

        Console.WriteLine($"{left} > {right}  : {left > right}");
        Console.WriteLine($"{left} <= {right} : {left <= right}");

        if (left)
        {
            Console.WriteLine("if (D1) is true: operator true returns true when the duration is positive.");
        }

        DateTime converted = (DateTime)left;
        Console.WriteLine($"(DateTime)D1 = {converted:yyyy-MM-dd HH:mm:ss}");
    }

    // ---------- Safe input ----------

    private static int ReadIntSafe(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        return int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : 0;
    }
}

#pragma warning restore SYSLIB0050
