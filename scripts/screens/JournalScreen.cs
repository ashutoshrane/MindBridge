using Godot;
using Godot.Collections;

namespace MindBridge
{
    public partial class JournalScreen : Control
    {
        // ── Color palette ────────────────────────────────────────────────
        private static readonly Color ColorHavenSage    = new Color(0.420f, 0.561f, 0.443f);
        private static readonly Color ColorSunsetPeach  = new Color(0.910f, 0.659f, 0.486f);
        private static readonly Color ColorBg           = new Color(0.961f, 0.949f, 0.929f);
        private static readonly Color ColorSurface      = new Color(0.980f, 0.973f, 0.961f);
        private static readonly Color ColorTextPrimary  = new Color(0.176f, 0.165f, 0.149f);
        private static readonly Color ColorTextSecondary= new Color(0.420f, 0.396f, 0.376f);
        private static readonly Color ColorTextTertiary = new Color(0.639f, 0.620f, 0.596f);
        private static readonly Color ColorBorder       = new Color(0.910f, 0.894f, 0.875f);
        private static readonly Color ColorWhite        = new Color(0.984f, 0.976f, 0.961f);

        public override void _Ready()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);
            ClipContents = true;

            var bgRect = new ColorRect();
            bgRect.Color = ColorBg;
            bgRect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            bgRect.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            bgRect.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            AddChild(bgRect);

            var rootVBox = new VBoxContainer();
            rootVBox.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            rootVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            rootVBox.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            rootVBox.AddThemeConstantOverride("separation", 0);
            AddChild(rootVBox);

            // Header
            BuildHeader(rootVBox);

            // Scroll
            var scroll = new ScrollContainer();
            scroll.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            scroll.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
            rootVBox.AddChild(scroll);

            var contentVBox = new VBoxContainer();
            contentVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            contentVBox.AddThemeConstantOverride("separation", 0);
            scroll.AddChild(contentVBox);

            // Journal entries list
            BuildJournalEntries(contentVBox);

            var bottomPad = new Control();
            bottomPad.CustomMinimumSize = new Vector2(0f, 80f);
            contentVBox.AddChild(bottomPad);

            // Floating "New Entry" button
            BuildNewEntryButton();
        }

        // ── HEADER ───────────────────────────────────────────────────────
        private void BuildHeader(VBoxContainer parent)
        {
            var header = MakePanel(390f, 108f, ColorHavenSage, 0);
            header.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            parent.AddChild(header);

            var headerVBox = new VBoxContainer();
            headerVBox.AddThemeConstantOverride("separation", 0);
            header.AddChild(headerVBox);

            var statusPad = new Control();
            statusPad.CustomMinimumSize = new Vector2(390f, 32f);
            headerVBox.AddChild(statusPad);

            var rowMargin = new MarginContainer();
            rowMargin.AddThemeConstantOverride("margin_left",  16);
            rowMargin.AddThemeConstantOverride("margin_right", 16);
            headerVBox.AddChild(rowMargin);

            var row = new HBoxContainer();
            row.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            rowMargin.AddChild(row);

            var leftVBox = new VBoxContainer();
            leftVBox.AddThemeConstantOverride("separation", 2);
            row.AddChild(leftVBox);

            var subtitle = MakeLabel("Your private thoughts", 11, new Color(1f, 1f, 1f, 0.70f));
            leftVBox.AddChild(subtitle);

            var titleLbl = MakeLabel("My Journal", 20, ColorWhite, bold: true);
            leftVBox.AddChild(titleLbl);

            var spacer = new Control();
            spacer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            row.AddChild(spacer);

            int count = AppState.Instance?.JournalEntries.Count ?? 0;
            var countLbl = MakeLabel($"{count} entries", 12, new Color(1f, 1f, 1f, 0.60f));
            row.AddChild(countLbl);
        }

        // ── JOURNAL ENTRIES ──────────────────────────────────────────────
        private void BuildJournalEntries(VBoxContainer parent)
        {
            var entries = AppState.Instance?.JournalEntries;
            if (entries == null || entries.Count == 0)
            {
                // Empty state
                var emptyMargin = new MarginContainer();
                emptyMargin.AddThemeConstantOverride("margin_top", 60);
                parent.AddChild(emptyMargin);

                var emptyCenter = new CenterContainer();
                emptyCenter.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                emptyMargin.AddChild(emptyCenter);

                var emptyVBox = new VBoxContainer();
                emptyVBox.AddThemeConstantOverride("separation", 12);
                emptyCenter.AddChild(emptyVBox);

                var emptyEmoji = MakeLabel("\U0001F4D3", 48, ColorTextTertiary);
                emptyEmoji.HorizontalAlignment = HorizontalAlignment.Center;
                emptyVBox.AddChild(emptyEmoji);

                var emptyTitle = MakeLabel("No entries yet", 16, ColorTextSecondary);
                emptyTitle.HorizontalAlignment = HorizontalAlignment.Center;
                emptyVBox.AddChild(emptyTitle);

                var emptyDesc = MakeLabel("Tap the button below to start writing", 13, ColorTextTertiary);
                emptyDesc.HorizontalAlignment = HorizontalAlignment.Center;
                emptyVBox.AddChild(emptyDesc);

                return;
            }

            // Show entries in reverse chronological order
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                var entry = entries[i];
                string text = entry.ContainsKey("text") ? (string)entry["text"] : "";
                string date = entry.ContainsKey("date") ? (string)entry["date"] : "";
                int mood = entry.ContainsKey("mood") ? (int)entry["mood"] : 3;

                // Get mood emoji
                string moodEmoji = "\U0001F610"; // default neutral
                foreach (var (level, label, emoji) in WellnessData.MoodLevels)
                {
                    if (level == mood)
                    {
                        moodEmoji = emoji;
                        break;
                    }
                }

                var margin = new MarginContainer();
                margin.AddThemeConstantOverride("margin_left",   16);
                margin.AddThemeConstantOverride("margin_right",  16);
                margin.AddThemeConstantOverride("margin_top",    8);
                margin.AddThemeConstantOverride("margin_bottom", 0);
                parent.AddChild(margin);

                var card = MakePanel(358f, 0f, ColorSurface, 16, ColorBorder, 1);
                card.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                margin.AddChild(card);

                var innerMargin = new MarginContainer();
                innerMargin.AddThemeConstantOverride("margin_left",   16);
                innerMargin.AddThemeConstantOverride("margin_right",  16);
                innerMargin.AddThemeConstantOverride("margin_top",    14);
                innerMargin.AddThemeConstantOverride("margin_bottom", 14);
                card.AddChild(innerMargin);

                var cardVBox = new VBoxContainer();
                cardVBox.AddThemeConstantOverride("separation", 6);
                innerMargin.AddChild(cardVBox);

                // Date + mood row
                var dateRow = new HBoxContainer();
                dateRow.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                dateRow.AddThemeConstantOverride("separation", 8);
                cardVBox.AddChild(dateRow);

                var dateLbl = MakeLabel(date, 12, ColorTextTertiary);
                dateRow.AddChild(dateLbl);

                var dateSpacer = new Control();
                dateSpacer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                dateRow.AddChild(dateSpacer);

                // Mood tag
                var moodTagBg = new Color(ColorHavenSage.R, ColorHavenSage.G, ColorHavenSage.B, 0.12f);
                var moodTag = MakePanel(0f, 24f, moodTagBg, 12);

                var moodTagMargin = new MarginContainer();
                moodTagMargin.AddThemeConstantOverride("margin_left",  8);
                moodTagMargin.AddThemeConstantOverride("margin_right", 8);
                moodTag.AddChild(moodTagMargin);

                var moodTagLbl = MakeLabel(moodEmoji, 12, ColorTextPrimary);
                moodTagMargin.AddChild(moodTagLbl);
                dateRow.AddChild(moodTag);

                // Text preview (first 100 chars)
                string preview = text.Length > 100 ? text.Substring(0, 100) + "..." : text;
                var textLbl = MakeLabel(preview, 13, ColorTextPrimary);
                textLbl.AutowrapMode = TextServer.AutowrapMode.Word;
                textLbl.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                cardVBox.AddChild(textLbl);
            }
        }

        // ── FLOATING NEW ENTRY BUTTON ────────────────────────────────────
        private void BuildNewEntryButton()
        {
            var btnAnchor = new Control();
            btnAnchor.SetAnchorsPreset(Control.LayoutPreset.BottomRight);
            btnAnchor.OffsetLeft   = -80f;
            btnAnchor.OffsetTop    = -150f;
            btnAnchor.OffsetRight  = -16f;
            btnAnchor.OffsetBottom = -80f;
            AddChild(btnAnchor);

            var fabPanel = MakePanel(56f, 56f, ColorHavenSage, 28);
            fabPanel.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            btnAnchor.AddChild(fabPanel);

            var fabCenter = new CenterContainer();
            fabCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            fabPanel.AddChild(fabCenter);

            var fabIcon = MakeLabel("\u270F\uFE0F", 24, ColorWhite);
            fabCenter.AddChild(fabIcon);

            // Button overlay
            var fabBtn = new Button();
            fabBtn.Flat = true;
            fabBtn.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            fabBtn.Text = "";
            var invisStyle = new StyleBoxFlat { BgColor = new Color(0f, 0f, 0f, 0f) };
            fabBtn.AddThemeStyleboxOverride("normal",  invisStyle);
            fabBtn.AddThemeStyleboxOverride("hover",   invisStyle);
            fabBtn.AddThemeStyleboxOverride("pressed", invisStyle);
            fabBtn.AddThemeStyleboxOverride("focus",   invisStyle);
            fabPanel.AddChild(fabBtn);

            fabBtn.Pressed += () =>
            {
                AppState.Instance?.SaveJournal("New journal entry...");
            };
        }

        // ── HELPERS ──────────────────────────────────────────────────────
        private static PanelContainer MakePanel(float w, float h, Color color, int radius = 0, Color? borderColor = null, int borderWidth = 0)
        {
            var style = new StyleBoxFlat
            {
                BgColor = color,
                CornerRadiusTopLeft     = radius,
                CornerRadiusTopRight    = radius,
                CornerRadiusBottomLeft  = radius,
                CornerRadiusBottomRight = radius,
            };
            if (borderColor.HasValue)
            {
                style.BorderColor       = borderColor.Value;
                style.BorderWidthLeft   = style.BorderWidthRight =
                style.BorderWidthTop    = style.BorderWidthBottom = borderWidth;
            }
            var panel = new PanelContainer();
            panel.AddThemeStyleboxOverride("panel", style);
            panel.CustomMinimumSize = new Vector2(w, h);
            return panel;
        }

        private static Label MakeLabel(string text, int size, Color color, bool bold = false)
        {
            var label = new Label { Text = text };
            label.AddThemeFontSizeOverride("font_size", size);
            label.AddThemeColorOverride("font_color", color);
            return label;
        }
    }
}
