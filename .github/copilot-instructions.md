# Project instructions

- Keep vehicle writes behind `IDiagnosticAdapter` and require explicit capability checks.
- Preserve the consumer-first workflow: connect, inspect, confirm, execute, verify.
- Do not add immobilizer, arbitrary ECU coding, or forced DPF procedures.
- Keep the demo adapter non-writing and update focused tests when behavior changes.
