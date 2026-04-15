using Godot;
using Godot.Collections;

namespace MindBridge
{
    /// <summary>
    /// Global application state autoload singleton.
    /// Register this as an autoload in Project Settings -> Autoloads.
    /// </summary>
    public partial class AppState : Node
    {
        // ── Singleton ────────────────────────────────────────────────────────────

        public static AppState Instance { get; private set; }

        // ── Navigation state ─────────────────────────────────────────────────────

        public string CurrentScreen { get; set; } = "splash";
        public int    CurrentTab    { get; set; } = 0;

        // ── Mood & wellness state ────────────────────────────────────────────────

        public Array<Dictionary> MoodHistory       { get; } = new Array<Dictionary>();
        public Array<Dictionary> JournalEntries    { get; } = new Array<Dictionary>();
        public int               WellnessStreak    { get; set; } = 3;
        public Array<string>     CompletedAssessments { get; } = new Array<string>();
        public int               TotalCheckIns     { get; set; } = 12;
        public int               ResourcesRead     { get; set; } = 5;

        // ── Signals ──────────────────────────────────────────────────────────────

        [Signal] public delegate void ScreenChangedEventHandler(string screenName);
        [Signal] public delegate void TabChangedEventHandler(int tabIndex);
        [Signal] public delegate void MoodLoggedEventHandler(int level, string note);
        [Signal] public delegate void JournalSavedEventHandler(string text);
        [Signal] public delegate void BreathingRequestedEventHandler(int exerciseIndex);

        // ── Lifecycle ────────────────────────────────────────────────────────────

        public override void _Ready()
        {
            Instance = this;
            SeedDemoData();
        }

        // ── Navigation methods ───────────────────────────────────────────────────

        /// <summary>Navigate to a named screen and emit ScreenChanged signal.</summary>
        public void NavigateTo(string screenName)
        {
            CurrentScreen = screenName;
            EmitSignal(SignalName.ScreenChanged, screenName);
        }

        /// <summary>Change the active bottom-tab index and emit TabChanged signal.</summary>
        public void SelectTab(int tabIndex)
        {
            CurrentTab = tabIndex;
            EmitSignal(SignalName.TabChanged, tabIndex);
        }

        // ── Mood logging ─────────────────────────────────────────────────────────

        /// <summary>Log a mood entry with level (1-5) and optional note.</summary>
        public void LogMood(int level, string note)
        {
            var entry = new Dictionary
            {
                { "level", level },
                { "note",  note },
                { "date",  Time.GetDatetimeStringFromSystem() },
            };
            MoodHistory.Add(entry);
            TotalCheckIns++;

            // Update streak
            WellnessStreak++;

            EmitSignal(SignalName.MoodLogged, level, note);
        }

        // ── Journal ──────────────────────────────────────────────────────────────

        /// <summary>Save a journal entry with text and current mood context.</summary>
        public void SaveJournal(string text)
        {
            var entry = new Dictionary
            {
                { "text", text },
                { "date", Time.GetDatetimeStringFromSystem() },
                { "mood", MoodHistory.Count > 0 ? (int)MoodHistory[MoodHistory.Count - 1]["level"] : 3 },
            };
            JournalEntries.Add(entry);
            EmitSignal(SignalName.JournalSaved, text);
        }

        // ── Assessment ───────────────────────────────────────────────────────────

        /// <summary>Mark an assessment as completed.</summary>
        public void CompleteAssessment(string assessmentId)
        {
            if (!CompletedAssessments.Contains(assessmentId))
                CompletedAssessments.Add(assessmentId);
        }

        // ── Demo data seed ───────────────────────────────────────────────────────

        private void SeedDemoData()
        {
            // Seed some mood history for the chart
            int[] demoMoods = { 3, 4, 3, 5, 4, 2, 4 };
            string[] demoDates = { "Apr 9", "Apr 10", "Apr 11", "Apr 12", "Apr 13", "Apr 14", "Apr 15" };
            for (int i = 0; i < demoMoods.Length; i++)
            {
                MoodHistory.Add(new Dictionary
                {
                    { "level", demoMoods[i] },
                    { "note",  "" },
                    { "date",  demoDates[i] },
                });
            }

            // Seed some journal entries
            JournalEntries.Add(new Dictionary
            {
                { "text", "Had a good study session today. Feeling more confident about the upcoming exam." },
                { "date", "Apr 14" },
                { "mood", 4 },
            });
            JournalEntries.Add(new Dictionary
            {
                { "text", "Tried the breathing exercise before bed. Slept much better than usual." },
                { "date", "Apr 13" },
                { "mood", 4 },
            });
            JournalEntries.Add(new Dictionary
            {
                { "text", "Feeling a bit overwhelmed with assignments. Need to plan better." },
                { "date", "Apr 11" },
                { "mood", 2 },
            });
        }

        // ── Persistence helpers (future integration) ─────────────────────────────

        /// <summary>Returns a plain dictionary snapshot suitable for JSON serialisation.</summary>
        public Dictionary GetSaveData()
        {
            return new Dictionary
            {
                { "streak",      WellnessStreak },
                { "check_ins",   TotalCheckIns },
                { "resources",   ResourcesRead },
                { "assessments", CompletedAssessments },
            };
        }
    }
}
