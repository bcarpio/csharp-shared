namespace Shared.Math;

/// <summary>Shared math helpers (the PRODUCER).</summary>
public static class MathUtils
{
    public static int Add(int a, int b) => a + b;

    public static int Multiply(int a, int b) => a * b;

    public static int Divide(int a, int b)
    {
        Console.WriteLine("dividing");
        return a / b;
    }
}
