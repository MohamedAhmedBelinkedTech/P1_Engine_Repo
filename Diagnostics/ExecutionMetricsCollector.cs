using System.Diagnostics; using P1EngineRepo.DataTypes;
namespace P1EngineRepo.Diagnostics;
public sealed class ExecutionMetricsCollector
{
    private readonly Stopwatch _sw = new(); private double _sum;
    public ExecutionMetrics Metrics { get; } = new();
    public void Start() => _sw.Restart();
    public void Stop() { _sw.Stop(); Metrics.LastStepMs = _sw.Elapsed.TotalMilliseconds; Metrics.ProcessedWindows++; _sum += Metrics.LastStepMs; Metrics.AverageStepMs = _sum / Metrics.ProcessedWindows; }
}
