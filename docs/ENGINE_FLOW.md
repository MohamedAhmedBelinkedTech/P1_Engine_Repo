# P1 Engine Flow

```mermaid
flowchart LR
  Input[EngineInputs] --> Manager[P1Manager.Step]
  Manager --> Rms[RMS Calculator]
  Manager --> Events[Simple Event Checker]
  Rms --> Output[EngineOutputs]
  Events --> Output
```
