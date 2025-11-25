using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace pi_approximation_csharp;

public static class Approximate
{
    public record struct Point(float X, float Y);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static float ApproxFloat(int numPoints)
    {
        uint insideCircle = 0;
        for (int i = 0; i < numPoints; i++)
        {
            var x = Random.Shared.NextSingle();
            var y = Random.Shared.NextSingle();
            if (x * x + y * y <= 1)
            {
                insideCircle++;
            }
        }

        return 4f * insideCircle / numPoints;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double ApproxDouble(int numPoints)
    {
        uint insideCircle = 0;
        for (var i = 0; i < numPoints; i++)
        {
            var x = Random.Shared.NextDouble();
            var y = Random.Shared.NextDouble();
            if (x * x + y * y <= 1)
            {
                insideCircle++;
            }
        }

        return 4.0 * insideCircle / numPoints;
    }

    private const string NativeLibraryName = "pi_approximation_cpp";

    [DllImport(NativeLibraryName, EntryPoint = "approximate_pi_float", CallingConvention = CallingConvention.Cdecl)]
    private static extern float ApproximatePiFloatNative(int numPoints);

    [DllImport(NativeLibraryName, EntryPoint = "approximate_pi_double", CallingConvention = CallingConvention.Cdecl)]
    private static extern double ApproximatePiDoubleNative(int numPoints);

    private static void EnsurePositivePoints(int numPoints)
    {
        if (numPoints <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(numPoints), "Number of points must be positive.");
        }
    }

    public static float ApproxFloatNative(int numPoints)
    {
        EnsurePositivePoints(numPoints);
        return ApproximatePiFloatNative(numPoints);
    }

    public static double ApproxDoubleNative(int numPoints)
    {
        EnsurePositivePoints(numPoints);
        return ApproximatePiDoubleNative(numPoints);
    }
}