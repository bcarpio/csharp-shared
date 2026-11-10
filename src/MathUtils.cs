namespace Shared.Math;

/// <summary>Shared math helpers (the PRODUCER).</summary>
public static class MathUtils
{
    public static int Add(int a, int b, int factor) => (a + b) * factor;

    public static int Multiply(int a, int b) => a * b;
}
