using Godot;

namespace MindBridge
{
    public partial class ExploreScreen : Control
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

            // Resource categories
            BuildSectionHeader(contentVBox, "Resources", 16);
            BuildResourceCategories(contentVBox);

            // Self-assessment
            BuildSectionHeader(contentVBox, "Self-Assessment Tools", 20);
            BuildAssessmentCards(contentVBox);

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
            headerVBox.AddChild(rowMargin);

            var leftVBox = new VBoxContainer();
            leftVBox.AddThemeConstantOverride("separation", 2);
            rowMargin.AddChild(leftVBox);

            var subtitle = MakeLabel("Browse topics & tools", 11, new Color(1f, 1f, 1f, 0.70f));
            leftVBox.AddChild(subtitle);

            var titleLbl = MakeLabel("Explore", 20, ColorWhite, bold: true);
            leftVBox.AddChild(titleLbl);
        }

        // ── RESOURCE CATEGORIES ──────────────────────────────────────────
        private void BuildResourceCategories(VBoxContainer parent)
        {
            foreach (var (title, description, emoji, resourceCount, accentColor) in WellnessData.ResourceCategories)
            {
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

                var hBox = new HBoxContainer();
                hBox.AddThemeConstantOverride("separation", 12);
                innerMargin.AddChild(hBox);

                // Accent icon panel
                var iconPanel = MakePanel(52f, 52f, new Color(accentColor.R, accentColor.G, accentColor.B, 0.15f), 14);
                iconPanel.CustomMinimumSize = new Vector2(52f, 52f);
                var iconCenter = new CenterContainer();
                iconCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                iconPanel.AddChild(iconCenter);
                var iconLbl = MakeLabel(emoji, 24, accentColor);
                iconCenter.AddChild(iconLbl);
                hBox.AddChild(iconPanel);

                // Text column
                var textVBox = new VBoxContainer();
                textVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                textVBox.AddThemeConstantOverride("separation", 2);
                hBox.AddChild(textVBox);

                var titleLbl = MakeLabel(title, 15, ColorTextPrimary, bold: true);
                textVBox.AddChild(titleLbl);

                var descLbl = MakeLabel(description, 12, ColorTextSecondary);
                descLbl.AutowrapMode = TextServer.AutowrapMode.Word;
                textVBox.AddChild(descLbl);

                var countLbl = MakeLabel($"{resourceCount} resources", 11, accentColor);
                textVBox.AddChild(countLbl);

                // Arrow
                var arrowLbl = MakeLabel("\u2192", 18, ColorTextTertiary);
                hBox.AddChild(arrowLbl);

                // Left accent border (4px colored strip on left side of card)
                // We simulate this with a small colored panel overlay
            }
        }

        // ── ASSESSMENT CARDS ─────────────────────────────────────────────
        private void BuildAssessmentCards(VBoxContainer parent)
        {
            foreach (var (id, name, fullName, description, questionCount, emoji) in WellnessData.Assessments)
            {
                bool completed = AppState.Instance?.CompletedAssessments.Contains(id) ?? false;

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

                var hBox = new HBoxContainer();
                hBox.AddThemeConstantOverride("separation", 12);
                innerMargin.AddChild(hBox);

                // Icon
                var iconPanel = MakePanel(48f, 48f, new Color(ColorSkyBlue.R, ColorSkyBlue.G, ColorSkyBlue.B, 0.15f), 12);
                iconPanel.CustomMinimumSize = new Vector2(48f, 48f);
                var iconCenter = new CenterContainer();
                iconCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                iconPanel.AddChild(iconCenter);
                var iconLbl = MakeLabel(emoji, 22, ColorSkyBlue);
                iconCenter.AddChild(iconLbl);
                hBox.AddChild(iconPanel);

                // Text
                var textVBox = new VBoxContainer();
                textVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                textVBox.AddThemeConstantOverride("separation", 2);
                hBox.AddChild(textVBox);

                var nameRow = new HBoxContainer();
                nameRow.AddThemeConstantOverride("separation", 8);
                textVBox.AddChild(nameRow);

                var nameLbl = MakeLabel(name, 15, ColorTextPrimary, bold: true);
                nameRow.AddChild(nameLbl);

                if (completed)
                {
                    var checkLbl = MakeLabel("\u2713", 14, ColorHavenSage);
                    nameRow.AddChild(checkLbl);
                }

                var fullNameLbl = MakeLabel(fullName, 11, ColorTextTertiary);
                textVBox.AddChild(fullNameLbl);

                var descLbl = MakeLabel(description, 12, ColorTextSecondary);
                textVBox.AddChild(descLbl);

                var qCountLbl = MakeLabel($"{questionCount} questions", 11, ColorSkyBlue);
                textVBox.AddChild(qCountLbl);

                // Start button
                var startBtn = MakeButton(completed ? "Retake" : "Start", ColorSkyBlue, ColorWhite, 12);
                startBtn.CustomMinimumSize = new Vector2(60f, 32f);
                hBox.AddChild(startBtn);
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

            var titleLbl = MakeLabel(title, 16, ColorTextPrimary, bold: true);
            margin.AddChild(titleLbl);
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

        private static Button MakeButton(string text, Color bgColor, Color textColor, int fontSize)
        {
            var btn = new Button { Text = text };
            btn.AddThemeFontSizeOverride("font_size", fontSize);
            btn.AddThemeColorOverride("font_color", textColor);
            btn.AddThemeColorOverride("font_hover_color",   textColor);
            btn.AddThemeColorOverride("font_pressed_color", textColor);
            btn.AddThemeColorOverride("font_focus_color",   textColor);

            var normalStyle = new StyleBoxFlat
            {
                BgColor = bgColor,
                CornerRadiusTopLeft = 10, CornerRadiusTopRight = 10,
                CornerRadiusBottomLeft = 10, CornerRadiusBottomRight = 10,
            };
            var hoverStyle = new StyleBoxFlat
            {
                BgColor = new Color(bgColor.R + 0.05f, bgColor.G + 0.05f, bgColor.B + 0.05f, bgColor.A),
                CornerRadiusTopLeft = 10, CornerRadiusTopRight = 10,
                CornerRadiusBottomLeft = 10, CornerRadiusBottomRight = 10,
            };
            btn.AddThemeStyleboxOverride("normal",  normalStyle);
            btn.AddThemeStyleboxOverride("hover",   hoverStyle);
            btn.AddThemeStyleboxOverride("pressed", hoverStyle);
            btn.AddThemeStyleboxOverride("focus",   normalStyle);
            return btn;
        }
    }
}
