using P1EngineRepo.DataTypes;
namespace P1EngineRepo.Events;
public sealed class VoltageDipHysteresisChecker
{
    private bool _active;
    public void Process(EngineOutputs o, double enter = 180.0, double exit = 195.0)
    {
        if (!_active && o.VoltageRms < enter) { _active = true; o.Events.Add("VoltageDip:In"); }
        else if (_active && o.VoltageRms > exit) { _active = false; o.Events.Add("VoltageDip:Out"); }
    }
}
