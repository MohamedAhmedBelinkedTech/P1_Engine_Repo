namespace P1EngineRepo.Calculations;
public static class WindowedRmsCalculator
{
    public static double Calculate(float[] samples, int start, int count)
    {
        if (samples == null || count <= 0 || start < 0 || start + count > samples.Length) return 0.0;
        double sum = 0; for (int i = start; i < start + count; i++) sum += samples[i] * samples[i];
        return System.Math.Sqrt(sum / count);
    }
}
