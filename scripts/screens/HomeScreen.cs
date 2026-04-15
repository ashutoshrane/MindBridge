using Godot;

namespace MindBridge
{
    public partial class HomeScreen : Control
    {
        // ── Color palette ────────────────────────────────────────────────
        private static readonly Color ColorHavenSage    = new Color(0.420f, 0.561f, 0.443f);
        private static readonly Color ColorWarmStone    = new Color(0.545f, 0.451f, 0.333f);
        private static readonly Color ColorSoftLavender = new Color(0.608f, 0.557f, 0.769f);
        private static readonly Color ColorSunsetPeach  = new Color(0.910f, 0.659f, 0.486f);
        private static readonly Color ColorSkyBlue      = new Color(0.494f, 0.722f, 0.816f);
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

            // ── Root background ──────────────────────────────────────────
            var bgRect = new ColorRect();
            bgRect.Color = ColorBg;
            bgRect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            bgRect.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            bgRect.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            AddChild(bgRect);

            // ── Root VBox: header + scroll ───────────────────────────────
            var rootVBox = new VBoxContainer();
            rootVBox.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            rootVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            rootVBox.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            rootVBox.AddThemeConstantOverride("separation", 0);
            AddChild(rootVBox);

            // ── HEADER ──────────────────────────────────────────────────
            BuildHeader(rootVBox);

            // ── SCROLL CONTAINER ────────────────────────────────────────
            var scroll = new ScrollContainer();
            scroll.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            scroll.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
            rootVBox.AddChild(scroll);

            var contentVBox = new VBoxContainer();
            contentVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            contentVBox.AddThemeConstantOverride("separation", 0);
            scroll.AddChild(contentVBox);

            // ── Daily check-in card ─────────────────────────────────────
            BuildMoodCheckIn(contentVBox);

            // ── Wellness streak ─────────────────────────────────────────
            BuildStreakBanner(contentVBox);

            // ── Quick coping tools ──────────────────────────────────────
            BuildSectionHeader(contentVBox, "Quick Coping Tools", 16);
            BuildCopingTools(contentVBox);

            // ── Mood chart ──────────────────────────────────────────────
            BuildSectionHeader(contentVBox, "Your Week", 20);
            BuildMoodChart(contentVBox);

            // ── Recommended resources ───────────────────────────────────
            BuildSectionHeader(contentVBox, "Recommended for You", 20);
            BuildRecommendedCards(contentVBox);

            // ── Bottom padding ──────────────────────────────────────────
            var bottomPad = new Control();
            bottomPad.CustomMinimumSize = new Vector2(0f, 24f);
            contentVBox.AddChild(bottomPad);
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
            rowMargin.AddThemeConstantOverride("margin_top",   0);
            rowMargin.AddThemeConstantOverride("margin_bottom", 0);
            headerVBox.AddChild(rowMargin);

            var row = new HBoxContainer();
            row.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            row.AddThemeConstantOverride("separation", 0);
            rowMargin.AddChild(row);

            var leftVBox = new VBoxContainer();
            leftVBox.AddThemeConstantOverride("separation", 2);
            row.AddChild(leftVBox);

            var greetColor = new Color(1f, 1f, 1f, 0.70f);
            var greet = MakeLabel("Good morning \U0001F33F", 11, greetColor);
            leftVBox.AddChild(greet);

            var titleLbl = MakeLabel("My Space", 20, ColorWhite, bold: true);
            leftVBox.AddChild(titleLbl);

            var spacer = new Control();
            spacer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            row.AddChild(spacer);

            var rightHBox = new HBoxContainer();
            rightHBox.AddThemeConstantOverride("separation", 8);
            row.AddChild(rightHBox);

            var bellPanel = MakeCirclePanel(32f, new Color(1f, 1f, 1f, 0.20f), 16);
            var bellCenter = new CenterContainer();
            bellCenter.CustomMinimumSize = new Vector2(32f, 32f);
            var bellLbl = MakeLabel("\U0001F514", 14, ColorWhite);
            bellCenter.AddChild(bellLbl);
            bellPanel.AddChild(bellCenter);
            rightHBox.AddChild(bellPanel);

            var avatarPanel = MakeCirclePanel(32f, ColorSunsetPeach, 16);
            var avatarCenter = new CenterContainer();
            avatarCenter.CustomMinimumSize = new Vector2(32f, 32f);
            var avatarLbl = MakeLabel("\U0001F33F", 14, ColorWhite);
            avatarCenter.AddChild(avatarLbl);
            avatarPanel.AddChild(avatarCenter);
            rightHBox.AddChild(avatarPanel);
        }

        // ── MOOD CHECK-IN ────────────────────────────────────────────────
        private void BuildMoodCheckIn(VBoxContainer parent)
        {
            var margin = new MarginContainer();
            margin.AddThemeConstantOverride("margin_left",   16);
            margin.AddThemeConstantOverride("margin_right",  16);
            margin.AddThemeConstantOverride("margin_top",    16);
            margin.AddThemeConstantOverride("margin_bottom", 0);
            parent.AddChild(margin);

            var card = MakePanel(358f, 0f, ColorSurface, 16, ColorBorder, 1);
            card.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            margin.AddChild(card);

            var cardMargin = new MarginContainer();
            cardMargin.AddThemeConstantOverride("margin_left",   16);
            cardMargin.AddThemeConstantOverride("margin_right",  16);
            cardMargin.AddThemeConstantOverride("margin_top",    16);
            cardMargin.AddThemeConstantOverride("margin_bottom", 16);
            card.AddChild(cardMargin);

            var cardVBox = new VBoxContainer();
            cardVBox.AddThemeConstantOverride("separation", 12);
            cardMargin.AddChild(cardVBox);

            var questionLbl = MakeLabel("How are you feeling today?", 16, ColorTextPrimary, bold: true);
            questionLbl.HorizontalAlignment = HorizontalAlignment.Center;
            questionLbl.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            cardVBox.AddChild(questionLbl);

            // Mood emoji buttons row
            var moodRow = new HBoxContainer();
            moodRow.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            moodRow.AddThemeConstantOverride("separation", 4);
            cardVBox.AddChild(moodRow);

            foreach (var (level, label, emoji) in WellnessData.MoodLevels)
            {
                int capturedLevel = level;
                var moodVBox = new VBoxContainer();
                moodVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                moodVBox.AddThemeConstantOverride("separation", 4);

                var emojiBtn = new Button();
                emojiBtn.Text = emoji;
                emojiBtn.CustomMinimumSize = new Vector2(56f, 52f);
                emojiBtn.AddThemeFontSizeOverride("font_size", 28);
                var normalStyle = new StyleBoxFlat
                {
                    BgColor = new Color(ColorHavenSage.R, ColorHavenSage.G, ColorHavenSage.B, 0.08f),
                    CornerRadiusTopLeft = 12, CornerRadiusTopRight = 12,
                    CornerRadiusBottomLeft = 12, CornerRadiusBottomRight = 12,
                };
                var hoverStyle = new StyleBoxFlat
                {
                    BgColor = new Color(ColorHavenSage.R, ColorHavenSage.G, ColorHavenSage.B, 0.15f),
                    CornerRadiusTopLeft = 12, CornerRadiusTopRight = 12,
                    CornerRadiusBottomLeft = 12, CornerRadiusBottomRight = 12,
                };
                emojiBtn.AddThemeStyleboxOverride("normal",  normalStyle);
                emojiBtn.AddThemeStyleboxOverride("hover",   hoverStyle);
                emojiBtn.AddThemeStyleboxOverride("pressed", hoverStyle);
                emojiBtn.AddThemeStyleboxOverride("focus",   normalStyle);
                emojiBtn.Pressed += () =>
                {
                    AppState.Instance?.LogMood(capturedLevel, "");
                };

                moodVBox.AddChild(emojiBtn);

                var moodLabel = MakeLabel(label, 9, ColorTextTertiary);
                moodLabel.HorizontalAlignment = HorizontalAlignment.Center;
                moodVBox.AddChild(moodLabel);

                moodRow.AddChild(moodVBox);
            }
        }

        // ── WELLNESS STREAK ──────────────────────────────────────────────
        private void BuildStreakBanner(VBoxContainer parent)
        {
            var margin = new MarginContainer();
            margin.AddThemeConstantOverride("margin_left",   16);
            margin.AddThemeConstantOverride("margin_right",  16);
            margin.AddThemeConstantOverride("margin_top",    12);
            margin.AddThemeConstantOverride("margin_bottom", 0);
            parent.AddChild(margin);

            var streakBg = new Color(ColorSunsetPeach.R, ColorSunsetPeach.G, ColorSunsetPeach.B, 0.15f);
            var streakPanel = MakePanel(358f, 48f, streakBg, 12);
            streakPanel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            margin.AddChild(streakPanel);

            var innerMargin = new MarginContainer();
            innerMargin.AddThemeConstantOverride("margin_left",  16);
            innerMargin.AddThemeConstantOverride("margin_right", 16);
            streakPanel.AddChild(innerMargin);

            var streakHBox = new HBoxContainer();
            streakHBox.AddThemeConstantOverride("separation", 8);
            innerMargin.AddChild(streakHBox);

            int streak = AppState.Instance?.WellnessStreak ?? 3;
            var streakLbl = MakeLabel($"\U0001F525 {streak} day streak", 14, ColorSunsetPeach, bold: true);
            streakHBox.AddChild(streakLbl);

            var streakSpacer = new Control();
            streakSpacer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            streakHBox.AddChild(streakSpacer);

            var keepItUp = MakeLabel("Keep it up!", 12, ColorTextTertiary);
            streakHBox.AddChild(keepItUp);
        }

        // ── COPING TOOLS ─────────────────────────────────────────────────
        private void BuildCopingTools(VBoxContainer parent)
        {
            var margin = new MarginContainer();
            margin.AddThemeConstantOverride("margin_left",   16);
            margin.AddThemeConstantOverride("margin_right",  16);
            margin.AddThemeConstantOverride("margin_top",    8);
            margin.AddThemeConstantOverride("margin_bottom", 0);
            parent.AddChild(margin);

            var toolsRow = new HBoxContainer();
            toolsRow.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            toolsRow.AddThemeConstantOverride("separation", 12);
            margin.AddChild(toolsRow);

            var tools = new (string label, string emoji, Color color)[]
            {
                ("Breathe", "\U0001F32C\uFE0F", ColorSoftLavender),
                ("Ground",  "\U0001F33F",        ColorHavenSage),
                ("Journal", "\U0001F4DD",        ColorSunsetPeach),
            };

            for (int i = 0; i < tools.Length; i++)
            {
                int capturedIndex = i;
                var (label, emoji, color) = tools[i];

                var toolCard = MakePanel(0f, 90f, ColorSurface, 16, ColorBorder, 1);
                toolCard.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;

                var toolCenter = new CenterContainer();
                toolCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                toolCard.AddChild(toolCenter);

                var toolVBox = new VBoxContainer();
                toolVBox.AddThemeConstantOverride("separation", 6);
                toolCenter.AddChild(toolVBox);

                var emojiLbl = MakeLabel(emoji, 28, color);
                emojiLbl.HorizontalAlignment = HorizontalAlignment.Center;
                toolVBox.AddChild(emojiLbl);

                var labelLbl = MakeLabel(label, 12, ColorTextPrimary);
                labelLbl.HorizontalAlignment = HorizontalAlignment.Center;
                toolVBox.AddChild(labelLbl);

                // Button overlay
                var toolBtn = new Button();
                toolBtn.Flat = true;
                toolBtn.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                toolBtn.Text = "";
                var invisStyle = new StyleBoxFlat { BgColor = new Color(0f, 0f, 0f, 0f) };
                toolBtn.AddThemeStyleboxOverride("normal",  invisStyle);
                toolBtn.AddThemeStyleboxOverride("hover",   invisStyle);
                toolBtn.AddThemeStyleboxOverride("pressed", invisStyle);
                toolBtn.AddThemeStyleboxOverride("focus",   invisStyle);
                toolCard.AddChild(toolBtn);

                toolBtn.Pressed += () =>
                {
                    if (capturedIndex == 0)
                        AppState.Instance?.EmitSignal(AppState.SignalName.BreathingRequested, 0);
                    else if (capturedIndex == 2)
                        AppState.Instance?.SelectTab(3); // Journal tab
                };

                toolsRow.AddChild(toolCard);
            }
        }

        // ── MOOD CHART ───────────────────────────────────────────────────
        private void BuildMoodChart(VBoxContainer parent)
        {
            var margin = new MarginContainer();
            margin.AddThemeConstantOverride("margin_left",   16);
            margin.AddThemeConstantOverride("margin_right",  16);
            margin.AddThemeConstantOverride("margin_top",    8);
            margin.AddThemeConstantOverride("margin_bottom", 0);
            parent.AddChild(margin);

            var chartCard = MakePanel(358f, 160f, ColorSurface, 16, ColorBorder, 1);
            chartCard.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            margin.AddChild(chartCard);

            var chartMargin = new MarginContainer();
            chartMargin.AddThemeConstantOverride("margin_left",   16);
            chartMargin.AddThemeConstantOverride("margin_right",  16);
            chartMargin.AddThemeConstantOverride("margin_top",    16);
            chartMargin.AddThemeConstantOverride("margin_bottom", 16);
            chartCard.AddChild(chartMargin);

            var chartVBox = new VBoxContainer();
            chartVBox.AddThemeConstantOverride("separation", 8);
            chartMargin.AddChild(chartVBox);

            // Simple dot chart using HBox
            var dotsRow = new HBoxContainer();
            dotsRow.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            dotsRow.AddThemeConstantOverride("separation", 0);
            dotsRow.CustomMinimumSize = new Vector2(0f, 80f);
            chartVBox.AddChild(dotsRow);

            var moodHistory = AppState.Instance?.MoodHistory;
            int count = moodHistory?.Count ?? 0;
            int start = count > 7 ? count - 7 : 0;

            for (int i = start; i < count; i++)
            {
                int level = (int)moodHistory![i]["level"];
                float normalizedY = 1.0f - ((level - 1) / 4.0f); // 0=top (great), 1=bottom (struggling)

                var dayVBox = new VBoxContainer();
                dayVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                dayVBox.AddThemeConstantOverride("separation", 4);

                // Top spacer to position dot vertically
                var topSpacer = new Control();
                topSpacer.CustomMinimumSize = new Vector2(0f, normalizedY * 50f);
                dayVBox.AddChild(topSpacer);

                // Dot
                var dotCenter = new CenterContainer();
                var dot = MakePanel(12f, 12f, ColorHavenSage, 6);
                dotCenter.AddChild(dot);
                dayVBox.AddChild(dotCenter);

                // Bottom spacer
                var bottomSpacer = new Control();
                bottomSpacer.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
                dayVBox.AddChild(bottomSpacer);

                // Day label
                string dateStr = moodHistory[i].ContainsKey("date") ? (string)moodHistory[i]["date"] : "";
                string shortDate = dateStr.Length > 4 ? dateStr.Substring(dateStr.Length - 2) : dateStr;
                var dayLabel = MakeLabel(shortDate, 9, ColorTextTertiary);
                dayLabel.HorizontalAlignment = HorizontalAlignment.Center;
                dayVBox.AddChild(dayLabel);

                dotsRow.AddChild(dayVBox);
            }

            // Mood level labels on right
            var legendRow = new HBoxContainer();
            legendRow.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            legendRow.AddThemeConstantOverride("separation", 0);
            chartVBox.AddChild(legendRow);

            var legendLabels = new[] { "\U0001F60A Great", "\U0001F642 Good", "\U0001F610 Okay", "\U0001F615 Low", "\U0001F614 Low" };
            // Show simplified legend
            var greatLbl = MakeLabel("\U0001F60A Great", 10, ColorTextTertiary);
            legendRow.AddChild(greatLbl);
            var legendSpacer = new Control();
            legendSpacer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            legendRow.AddChild(legendSpacer);
            var lowLbl = MakeLabel("Struggling \U0001F614", 10, ColorTextTertiary);
            legendRow.AddChild(lowLbl);
        }

        // ── RECOMMENDED CARDS ────────────────────────────────────────────
        private void BuildRecommendedCards(VBoxContainer parent)
        {
            var recommendations = new (string title, string subtitle, string emoji, Color accent)[]
            {
                ("Box Breathing",        "4 min calm exercise",        "\U0001F32C\uFE0F", ColorSoftLavender),
                ("Managing Exam Stress", "Tips for academic pressure", "\U0001F4DA",        ColorHavenSage),
                ("Sleep Better Tonight", "Improve your sleep habits",  "\U0001F319",        ColorSkyBlue),
            };

            foreach (var (title, subtitle, emoji, accent) in recommendations)
            {
                var margin = new MarginContainer();
                margin.AddThemeConstantOverride("margin_left",   16);
                margin.AddThemeConstantOverride("margin_right",  16);
                margin.AddThemeConstantOverride("margin_top",    0);
                margin.AddThemeConstantOverride("margin_bottom", 8);
                parent.AddChild(margin);

                var card = MakePanel(358f, 72f, ColorSurface, 16, ColorBorder, 1);
                card.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                margin.AddChild(card);

                var innerMargin = new MarginContainer();
                innerMargin.AddThemeConstantOverride("margin_left",   12);
                innerMargin.AddThemeConstantOverride("margin_right",  12);
                innerMargin.AddThemeConstantOverride("margin_top",    12);
                innerMargin.AddThemeConstantOverride("margin_bottom", 12);
                card.AddChild(innerMargin);

                var hBox = new HBoxContainer();
                hBox.AddThemeConstantOverride("separation", 12);
                innerMargin.AddChild(hBox);

                // Icon circle
                var iconPanel = MakePanel(48f, 48f, new Color(accent.R, accent.G, accent.B, 0.15f), 12);
                iconPanel.CustomMinimumSize = new Vector2(48f, 48f);
                var iconCenter = new CenterContainer();
                iconCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                iconPanel.AddChild(iconCenter);
                var iconLbl = MakeLabel(emoji, 22, accent);
                iconCenter.AddChild(iconLbl);
                hBox.AddChild(iconPanel);

                // Text
                var textVBox = new VBoxContainer();
                textVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                textVBox.AddThemeConstantOverride("separation", 2);
                hBox.AddChild(textVBox);

                var titleLbl = MakeLabel(title, 14, ColorTextPrimary, bold: true);
                textVBox.AddChild(titleLbl);
                var subLbl = MakeLabel(subtitle, 12, ColorTextTertiary);
                textVBox.AddChild(subLbl);

                // Arrow
                var arrowLbl = MakeLabel("\u2192", 16, ColorTextTertiary);
                hBox.AddChild(arrowLbl);
            }
        }

        // ── SECTION HEADER ───────────────────────────────────────────────
        private void BuildSectionHeader(VBoxContainer parent, string title, int topMargin)
        {
            var margin = new MarginContainer();
            margin.AddThemeConstantOverride("margin_left",   16);
            margin.AddThemeConstantOverride("margin_right",  16);
            margin.AddThemeConstantOverride("margin_top",    topMargin);
            margin.AddThemeConstantOverride("margin_bottom", 0);
            parent.AddChild(margin);

            var row = new HBoxContainer();
            row.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            margin.AddChild(row);

            var titleLbl = MakeLabel(title, 16, ColorTextPrimary, bold: true);
            row.AddChild(titleLbl);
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

        private static PanelContainer MakeCirclePanel(float size, Color color, int radius)
        {
            var panel = MakePanel(size, size, color, radius);
            panel.CustomMinimumSize = new Vector2(size, size);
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
