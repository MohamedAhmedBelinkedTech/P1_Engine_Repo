# P1 Event Hysteresis
```mermaid
stateDiagram-v2
  Normal --> DipActive: Vrms < enter
  DipActive --> Normal: Vrms > exit
```
