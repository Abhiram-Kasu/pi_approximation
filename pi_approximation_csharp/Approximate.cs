using System.Runtime.CompilerServices;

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
            if (x*x + y*y <= 1)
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
            if (x*x + y*y <= 1)
            {
                insideCircle++;
            }
        }
        
        return 4.0 * insideCircle / numPoints;
    }
}