using System;
using System.Collections.Generic;

namespace VehicleServiceTool.Core.Models
{
    /// <summary>
    /// Records a single step of the maintenance workflow.
    /// Each step can be verified by OBD-II (diagnostics before/after)
    /// and/or RFID (confirming parts were used).
    /// </summary>
    public class MaintenanceStepRecord
    {
        /// <summary>
        /// Step number in the workflow (1, 2, 3, ...).
        /// Used for sequencing and UI display.
        /// </summary>
        public int StepNumber { get; set; }

        /// <summary>
        /// Step title (e.g., "Remove Old Oil Filter").
        /// Displayed as the task heading.
        /// </summary>
        public string StepName { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description of what to do and why.
        /// Includes safety considerations and best practices.
        /// </summary>
        public string StepDescription { get; set; } = string.Empty;

        /// <summary>
        /// Current status of this step in the workflow.
        /// </summary>
        public MaintenanceStepStatus Status { get; set; } = MaintenanceStepStatus.Pending;

        /// <summary>
        /// Parts scanned during this step for verification.
        /// Example: Scan the new oil filter to confirm it's genuine before installation.
        /// </summary>
        public List<RFIDPart> ScannedParts { get; set; } = new();

        /// <summary>
        /// OBD-II diagnostics BEFORE this step was performed.
        /// Allows comparison to detect step impact on vehicle health.
        /// </summary>
        public OBDDiagnostics? OBDStateBeforeStep { get; set; }

        /// <summary>
        /// OBD-II diagnostics AFTER this step was performed.
        /// Used to validate the step had the intended effect.
        /// </summary>
        public OBDDiagnostics? OBDStateAfterStep { get; set; }

        /// <summary>
        /// UTC timestamp when step execution began.
        /// </summary>
        public DateTime StartTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// UTC timestamp when step was completed.
        /// Null if still in progress or skipped.
        /// </summary>
        public DateTime? CompletedTime { get; set; }

        /// <summary>
        /// Free-text notes from the user during this step.
        /// Example: "Filter was very dirty, drained slowly."
        /// </summary>
        public string? UserNotes { get; set; }

        /// <summary>
        /// Duration of this step from start to completion.
        /// Null if not yet completed.
        /// </summary>
        public TimeSpan? Duration => CompletedTime.HasValue ? CompletedTime.Value - StartTime : null;

        public override string ToString()
            => $"Step {StepNumber}: {StepName} [{Status}] | Scanned parts: {ScannedParts.Count}";
    }

    /// <summary>
    /// Workflow step states.
    /// </summary>
    public enum MaintenanceStepStatus
    {
        /// <summary>Not yet started.</summary>
        Pending,

        /// <summary>User is actively working on this step.</summary>
        InProgress,

        /// <summary>Step completed and verified (OBD/RFID/manual confirmation).</summary>
        Verified,

        /// <summary>Step was skipped (e.g., not applicable to this vehicle).</summary>
        Skipped,

        /// <summary>Step failed; workflow blocked until resolved.</summary>
        Failed
    }
}
