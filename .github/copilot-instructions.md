# Project instructions
- Support scheduled oil and filter maintenance with an evidence checklist that prioritizes road safety, affordability, and responsible transition to lower-emission transport. Do not present unverified service steps as certified; research maintenance cost and environmental tradeoffs using reliable sources.
- Keep vehicle writes behind `IDiagnosticAdapter` and require explicit capability checks.
- Preserve the consumer-first workflow: connect, inspect, confirm, execute, verify.
- Do not add immobilizer, arbitrary ECU coding, or forced DPF procedures.
- Keep the demo adapter non-writing and update focused tests when behavior changes.
- Do not instruct users to wire an adapter directly to a vehicle or treat this demo as suitable for real-vehicle testing. Vehicle writes must remain disabled unless an independently validated adapter and explicit safety controls are implemented.
