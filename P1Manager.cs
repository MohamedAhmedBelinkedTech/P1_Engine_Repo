using P1EngineRepo.Calculations;
using P1EngineRepo.DataTypes;
using P1EngineRepo.Events;

namespace P1EngineRepo;

public sealed class P1Manager
{
    private readonly SimpleEventChecker _eventChecker = new();
    public static string GetSoftwareVersion() => "P1_Engine_V1.0.0";

    public EngineOutputs Step(EngineInputs inputs)
    {
        var outputs = new EngineOutputs
        {
            VoltageRms = RmsCalculator.Calculate(inputs.VoltageA),
            CurrentRms = RmsCalculator.Calculate(inputs.CurrentA),
            FrequencyHz = inputs.NominalFrequencyHz
        };
        _eventChecker.Process(outputs);
        return outputs;
    }
}
