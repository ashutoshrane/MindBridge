using Godot;

namespace MindBridge
{
    public partial class ProfileScreen : Control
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
            SetAnchorsPreset(LayoutPreset.FullRect);
            BuildUI();
        }

        private void BuildUI()
        {
            var bg = new Panel();
            bg.SetAnchorsPreset(LayoutPreset.FullRect);
            bg.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = ColorBg });
            AddChild(bg);

            var scroll = new ScrollContainer();
            scroll.SetAnchorsPreset(LayoutPreset.FullRect);
            scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
            AddChild(scroll);

            var vbox = new VBoxContainer();
            vbox.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            vbox.AddThemeConstantOverride("separation", 0);
            scroll.AddChild(vbox);

            // Avatar + name area
            var avatarMargin = new MarginContainer();
            avatarMargin.AddThemeConstantOverride("margin_top",    48);
            avatarMargin.AddThemeConstantOverride("margin_bottom", 8);
            vbox.AddChild(avatarMargin);

            var avatarCenter = new CenterContainer();
            avatarMargin.AddChild(avatarCenter);

            var avatarVBox = new VBoxContainer();
            avatarVBox.AddThemeConstantOverride("separation", 8);
            avatarCenter.AddChild(avatarVBox);

            // Avatar circle in Haven Sage
            var avatarPanel = new Panel();
            avatarPanel.CustomMinimumSize = new Vector2(80, 80);
            avatarPanel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = ColorHavenSage,
                CornerRadiusTopLeft     = 40,
                CornerRadiusTopRight    = 40,
                CornerRadiusBottomLeft  = 40,
                CornerRadiusBottomRight = 40,
            });

            var avatarCenterRow = new CenterContainer();
            avatarCenterRow.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            avatarCenterRow.AddChild(avatarPanel);
            avatarVBox.AddChild(avatarCenterRow);

            var avatarCenter2 = new CenterContainer();
            avatarCenter2.SetAnchorsPreset(LayoutPreset.FullRect);
            avatarPanel.AddChild(avatarCenter2);

            var avatarIcon = new Label { Text = "\U0001F33F" };
            avatarIcon.AddThemeFontSizeOverride("font_size", 36);
            avatarCenter2.AddChild(avatarIcon);

            // Name: "Anonymous Explorer" (emphasize privacy)
            var nameLabel = new Label { Text = "Anonymous Explorer" };
            nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
            nameLabel.AddThemeFontSizeOverride("font_size", 20);
            nameLabel.AddThemeColorOverride("font_color", ColorTextPrimary);
            avatarVBox.AddChild(nameLabel);

            // Privacy note
            var privacyNote = new Label { Text = "\U0001F512 Your identity is private" };
            privacyNote.HorizontalAlignment = HorizontalAlignment.Center;
            privacyNote.AddThemeFontSizeOverride("font_size", 11);
            privacyNote.AddThemeColorOverride("font_color", ColorTextTertiary);
            avatarVBox.AddChild(privacyNote);

            // Stats panel
            var statsMargin = new MarginContainer();
            statsMargin.AddThemeConstantOverride("margin_left",   20);
            statsMargin.AddThemeConstantOverride("margin_right",  20);
            statsMargin.AddThemeConstantOverride("margin_top",    20);
            statsMargin.AddThemeConstantOverride("margin_bottom", 8);
            vbox.AddChild(statsMargin);

            var statsPanel = new Panel();
            statsPanel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = ColorSurface,
                CornerRadiusTopLeft     = 16,
                CornerRadiusTopRight    = 16,
                CornerRadiusBottomLeft  = 16,
                CornerRadiusBottomRight = 16,
                BorderColor = ColorBorder,
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
            });
            statsMargin.AddChild(statsPanel);

            var statsHBox = new HBoxContainer();
            statsHBox.SetAnchorsPreset(LayoutPreset.FullRect);
            statsHBox.AddThemeConstantOverride("separation", 0);
            statsPanel.AddChild(statsHBox);

            int streak    = AppState.Instance?.WellnessStreak ?? 0;
            int checkIns  = AppState.Instance?.TotalCheckIns ?? 0;
            int journals  = AppState.Instance?.JournalEntries.Count ?? 0;
            int resources = AppState.Instance?.ResourcesRead ?? 0;

            AddStatColumn(statsHBox, streak.ToString(), "Streak");
            AddStatDivider(statsHBox);
            AddStatColumn(statsHBox, checkIns.ToString(), "Check-ins");
            AddStatDivider(statsHBox);
            AddStatColumn(statsHBox, journals.ToString(), "Journals");
            AddStatDivider(statsHBox);
            AddStatColumn(statsHBox, resources.ToString(), "Resources");

            // Wellness badges
            var badgesHeaderMargin = new MarginContainer();
            badgesHeaderMargin.AddThemeConstantOverride("margin_left",   20);
            badgesHeaderMargin.AddThemeConstantOverride("margin_right",  20);
            badgesHeaderMargin.AddThemeConstantOverride("margin_top",    24);
            badgesHeaderMargin.AddThemeConstantOverride("margin_bottom", 12);
            vbox.AddChild(badgesHeaderMargin);

            var badgesTitle = new Label { Text = "Wellness Badges" };
            badgesTitle.AddThemeFontSizeOverride("font_size", 18);
            badgesTitle.AddThemeColorOverride("font_color", ColorTextPrimary);
            badgesHeaderMargin.AddChild(badgesTitle);

            var badgesMargin = new MarginContainer();
            badgesMargin.AddThemeConstantOverride("margin_left",   20);
            badgesMargin.AddThemeConstantOverride("margin_right",  20);
            badgesMargin.AddThemeConstantOverride("margin_bottom", 8);
            vbox.AddChild(badgesMargin);

            var badgeGrid = new GridContainer { Columns = 3 };
            badgeGrid.AddThemeConstantOverride("h_separation", 12);
            badgeGrid.AddThemeConstantOverride("v_separation", 12);
            badgesMargin.AddChild(badgeGrid);

            // Determine which badges are "earned" (demo: first_checkin always earned)
            var earnedBadges = new System.Collections.Generic.HashSet<string> { "first_checkin" };
            if (streak >= 7) earnedBadges.Add("week_streak");
            if (journals >= 5) earnedBadges.Add("journal_keeper");
            if ((AppState.Instance?.CompletedAssessments.Count ?? 0) > 0) earnedBadges.Add("self_aware");

            foreach (var (id, name, emoji, description) in WellnessData.WellnessBadges)
            {
                bool earned = earnedBadges.Contains(id);
                badgeGrid.AddChild(BuildBadge(emoji, name, earned));
            }

            // Privacy controls section
            var privacyHeaderMargin = new MarginContainer();
            privacyHeaderMargin.AddThemeConstantOverride("margin_left",   20);
            privacyHeaderMargin.AddThemeConstantOverride("margin_right",  20);
            privacyHeaderMargin.AddThemeConstantOverride("margin_top",    24);
            privacyHeaderMargin.AddThemeConstantOverride("margin_bottom", 12);
            vbox.AddChild(privacyHeaderMargin);

            var privacyTitle = new Label { Text = "Privacy & Data" };
            privacyTitle.AddThemeFontSizeOverride("font_size", 18);
            privacyTitle.AddThemeColorOverride("font_color", ColorTextPrimary);
            privacyHeaderMargin.AddChild(privacyTitle);

            var privacyMargin = new MarginContainer();
            privacyMargin.AddThemeConstantOverride("margin_left",   20);
            privacyMargin.AddThemeConstantOverride("margin_right",  20);
            privacyMargin.AddThemeConstantOverride("margin_bottom", 8);
            vbox.AddChild(privacyMargin);

            var privacyCard = new Panel();
            privacyCard.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            privacyCard.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = ColorSurface,
                CornerRadiusTopLeft = 16, CornerRadiusTopRight = 16,
                CornerRadiusBottomLeft = 16, CornerRadiusBottomRight = 16,
                BorderColor = ColorBorder,
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
            });
            privacyMargin.AddChild(privacyCard);

            var privacyInner = new MarginContainer();
            privacyInner.AddThemeConstantOverride("margin_left",   16);
            privacyInner.AddThemeConstantOverride("margin_right",  16);
            privacyInner.AddThemeConstantOverride("margin_top",    16);
            privacyInner.AddThemeConstantOverride("margin_bottom", 16);
            privacyCard.AddChild(privacyInner);

            var privacyVBox = new VBoxContainer();
            privacyVBox.AddThemeConstantOverride("separation", 8);
            privacyInner.AddChild(privacyVBox);

            var privacyOptions = new[]
            {
                ("\U0001F512", "Data is stored locally on your device"),
                ("\U0001F6E1\uFE0F", "No personal information collected"),
                ("\U0001F5D1\uFE0F", "Delete all data anytime"),
            };

            foreach (var (icon, text) in privacyOptions)
            {
                var optRow = new HBoxContainer();
                optRow.AddThemeConstantOverride("separation", 10);
                privacyVBox.AddChild(optRow);

                var iconLbl = new Label { Text = icon };
                iconLbl.AddThemeFontSizeOverride("font_size", 16);
                optRow.AddChild(iconLbl);

                var textLbl = new Label { Text = text };
                textLbl.AddThemeFontSizeOverride("font_size", 13);
                textLbl.AddThemeColorOverride("font_color", ColorTextSecondary);
                textLbl.AutowrapMode = TextServer.AutowrapMode.Word;
                textLbl.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                optRow.AddChild(textLbl);
            }

            // Reassurance text
            var reassureMargin = new MarginContainer();
            reassureMargin.AddThemeConstantOverride("margin_top",    16);
            reassureMargin.AddThemeConstantOverride("margin_bottom", 24);
            vbox.AddChild(reassureMargin);

            var reassureCenter = new CenterContainer();
            reassureCenter.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            reassureMargin.AddChild(reassureCenter);

            var reassureLbl = new Label { Text = "\U0001F512 Your data is private and encrypted" };
            reassureLbl.HorizontalAlignment = HorizontalAlignment.Center;
            reassureLbl.AddThemeFontSizeOverride("font_size", 12);
            reassureLbl.AddThemeColorOverride("font_color", ColorHavenSage);
            reassureCenter.AddChild(reassureLbl);

            var bottomPad = new Control { CustomMinimumSize = new Vector2(0, 24) };
            vbox.AddChild(bottomPad);
        }

        private void AddStatColumn(HBoxContainer parent, string value, string label)
        {
            var margin = new MarginContainer();
            margin.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            margin.AddThemeConstantOverride("margin_top",    14);
            margin.AddThemeConstantOverride("margin_bottom", 14);
            parent.AddChild(margin);

            var statVBox = new VBoxContainer();
            statVBox.AddThemeConstantOverride("separation", 4);
            margin.AddChild(statVBox);

            var valLabel = new Label { Text = value };
            valLabel.HorizontalAlignment = HorizontalAlignment.Center;
            valLabel.AddThemeFontSizeOverride("font_size", 22);
            valLabel.AddThemeColorOverride("font_color", ColorHavenSage);
            statVBox.AddChild(valLabel);

            var nameLabel = new Label { Text = label };
            nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
            nameLabel.AddThemeFontSizeOverride("font_size", 11);
            nameLabel.AddThemeColorOverride("font_color", ColorTextTertiary);
            statVBox.AddChild(nameLabel);
        }

        private void AddStatDivider(HBoxContainer parent)
        {
            var sep = new Panel();
            sep.CustomMinimumSize = new Vector2(1, 0);
            sep.SizeFlagsVertical = SizeFlags.ExpandFill;
            sep.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = ColorBorder,
            });
            parent.AddChild(sep);
        }

        private Control BuildBadge(string emoji, string name, bool earned)
        {
            var panel = new Panel();
            panel.CustomMinimumSize = new Vector2(0, 90);
            panel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = earned ? new Color(ColorHavenSage.R, ColorHavenSage.G, ColorHavenSage.B, 0.12f) : ColorSurface,
                CornerRadiusTopLeft     = 14,
                CornerRadiusTopRight    = 14,
                CornerRadiusBottomLeft  = 14,
                CornerRadiusBottomRight = 14,
                BorderColor = earned ? ColorHavenSage : ColorBorder,
                BorderWidthTop    = 1,
                BorderWidthBottom = 1,
                BorderWidthLeft   = 1,
                BorderWidthRight  = 1,
            });

            var center = new CenterContainer();
            center.SetAnchorsPreset(LayoutPreset.FullRect);
            panel.AddChild(center);

            var badgeVBox = new VBoxContainer();
            badgeVBox.AddThemeConstantOverride("separation", 6);
            center.AddChild(badgeVBox);

            var emojiLabel = new Label { Text = emoji };
            emojiLabel.HorizontalAlignment = HorizontalAlignment.Center;
            emojiLabel.AddThemeFontSizeOverride("font_size", 28);
            emojiLabel.Modulate = earned ? new Color(1, 1, 1, 1) : new Color(1, 1, 1, 0.35f);
            badgeVBox.AddChild(emojiLabel);

            var nameLabel = new Label { Text = name };
            nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
            nameLabel.AddThemeFontSizeOverride("font_size", 10);
            nameLabel.AddThemeColorOverride("font_color", earned ? ColorHavenSage : ColorTextTertiary);
            nameLabel.AutowrapMode = TextServer.AutowrapMode.Word;
            badgeVBox.AddChild(nameLabel);

            return panel;
        }
    }
}
