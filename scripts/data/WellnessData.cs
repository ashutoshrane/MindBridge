using Godot;
using Godot.Collections;

namespace MindBridge
{
    /// <summary>
    /// Static data for wellness resources, exercises, assessments, and crisis helplines.
    /// </summary>
    public static class WellnessData
    {
        // ── Mood levels ──────────────────────────────────────────────────────────

        public static readonly (int level, string label, string emoji)[] MoodLevels =
        {
            (1, "Struggling", "\U0001F614"),  // sad face
            (2, "Low",        "\U0001F615"),  // confused face
            (3, "Okay",       "\U0001F610"),  // neutral face
            (4, "Good",       "\U0001F642"),  // slightly smiling
            (5, "Great",      "\U0001F60A"),  // smiling with eyes
        };

        // ── Breathing exercises ──────────────────────────────────────────────────

        public static readonly (string name, string description, string emoji, int inhale, int hold, int exhale, int cycles)[] BreathingExercises =
        {
            ("Box Breathing",    "Equal inhale, hold, exhale, hold. Used by Navy SEALs for calm focus.", "\U0001F4E6", 4, 4, 4, 4),
            ("4-7-8 Calm",       "Dr. Weil's technique for deep relaxation and better sleep.",           "\U0001F319", 4, 7, 8, 3),
            ("Pranayama Flow",   "Traditional yogic breathing for balance and energy.",                  "\U0001F9D8", 5, 2, 5, 5),
            ("Body Scan",        "Progressive relaxation with slow, mindful breathing.",                 "\U0001F331", 6, 0, 6, 6),
        };

        // ── Resource categories ──────────────────────────────────────────────────

        public static readonly (string title, string description, string emoji, int resourceCount, Color accentColor)[] ResourceCategories =
        {
            ("Understanding Anxiety",     "Learn about anxiety triggers and coping mechanisms",      "\U0001F9E0", 8,  new Color(0.608f, 0.557f, 0.769f)),  // Lavender
            ("Managing Academic Stress",  "Strategies for handling exam pressure and deadlines",      "\U0001F4DA", 12, new Color(0.420f, 0.561f, 0.443f)),  // Sage
            ("Sleep Hygiene",             "Build better sleep habits for mental clarity",             "\U0001F319", 6,  new Color(0.494f, 0.722f, 0.816f)),  // Sky Blue
            ("Building Relationships",    "Navigate friendships, family, and social connections",     "\U0001F91D", 9,  new Color(0.910f, 0.659f, 0.486f)),  // Peach
            ("Identity & Self-Worth",     "Explore your values and build self-compassion",            "\U0001F31F", 7,  new Color(0.545f, 0.451f, 0.333f)),  // Warm Stone
        };

        // ── Self-assessment tools ────────────────────────────────────────────────

        public static readonly (string id, string name, string fullName, string description, int questionCount, string emoji)[] Assessments =
        {
            ("phq9",  "PHQ-9",  "Patient Health Questionnaire",       "Screen for depression symptoms",  9,  "\U0001F4CB"),
            ("gad7",  "GAD-7",  "Generalized Anxiety Disorder Scale", "Measure anxiety levels",          7,  "\U0001F4CA"),
            ("ghq12", "GHQ-12", "General Health Questionnaire",       "Overall wellbeing check",         12, "\U0001F4C8"),
        };

        // ── Crisis helplines ─────────────────────────────────────────────────────

        public static readonly (string name, string number, string description)[] CrisisHelplines =
        {
            ("iCall",              "9152987821",      "Mon-Sat, 8am-10pm"),
            ("Vandrevala Foundation", "1860-2662-345", "24/7, multilingual"),
            ("Emergency",          "112",             "National emergency"),
        };

        // ── Talk options ─────────────────────────────────────────────────────────

        public static readonly (string title, string description, string emoji, Color cardColor)[] TalkOptions =
        {
            ("Saathi AI Companion",  "Confidential AI-guided coping support",    "\U0001F916", new Color(0.608f, 0.557f, 0.769f)),  // Lavender
            ("Peer Support",         "Anonymous moderated community",            "\U0001F465", new Color(0.420f, 0.561f, 0.443f)),  // Sage
            ("Book a Counsellor",    "Confidential professional support",        "\U0001FA7A", new Color(0.494f, 0.722f, 0.816f)),  // Sky Blue
        };

        // ── Wellness badges ──────────────────────────────────────────────────────

        public static readonly (string id, string name, string emoji, string description)[] WellnessBadges =
        {
            ("first_checkin",    "First Check-in",    "\U0001F31F", "Logged your first mood"),
            ("week_streak",      "Week Streak",       "\U0001F525", "7-day wellness streak"),
            ("journal_keeper",   "Journal Keeper",    "\U0001F4D3", "Wrote 5 journal entries"),
            ("self_aware",       "Self-Aware",        "\U0001F9E0", "Completed an assessment"),
            ("community_member", "Community Member",  "\U0001F91D", "Joined peer support"),
            ("mindful_breather", "Mindful Breather",  "\U0001F32C", "Completed 10 exercises"),
        };
    }
}
