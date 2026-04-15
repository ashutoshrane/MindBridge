using Godot;

namespace MindBridge
{
    public partial class TalkScreen : Control
    {
        // ── Color palette ────────────────────────────────────────────────
        private static readonly Color ColorHavenSage    = new Color(0.420f, 0.561f, 0.443f);
        private static readonly Color ColorSoftLavender = new Color(0.608f, 0.557f, 0.769f);
        private static readonly Color ColorSkyBlue      = new Color(0.494f, 0.722f, 0.816f);
        private static readonly Color ColorUrgent       = new Color(0.780f, 0.357f, 0.357f);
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

            // Talk option cards
            BuildTalkOptions(contentVBox);

            // Crisis helpline banner
            BuildCrisisBanner(contentVBox);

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

            var subtitle = MakeLabel("Confidential support options", 11, new Color(1f, 1f, 1f, 0.70f));
            leftVBox.AddChild(subtitle);

            var titleLbl = MakeLabel("Talk to Someone", 20, ColorWhite, bold: true);
            leftVBox.AddChild(titleLbl);
        }

        // ── TALK OPTIONS ─────────────────────────────────────────────────
        private void BuildTalkOptions(VBoxContainer parent)
        {
            foreach (var (title, description, emoji, cardColor) in WellnessData.TalkOptions)
            {
                var margin = new MarginContainer();
                margin.AddThemeConstantOverride("margin_left",   16);
                margin.AddThemeConstantOverride("margin_right",  16);
                margin.AddThemeConstantOverride("margin_top",    12);
                margin.AddThemeConstantOverride("margin_bottom", 0);
                parent.AddChild(margin);

                var card = MakePanel(358f, 0f, cardColor, 20);
                card.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                margin.AddChild(card);

                var innerMargin = new MarginContainer();
                innerMargin.AddThemeConstantOverride("margin_left",   20);
                innerMargin.AddThemeConstantOverride("margin_right",  20);
                innerMargin.AddThemeConstantOverride("margin_top",    20);
                innerMargin.AddThemeConstantOverride("margin_bottom", 20);
                card.AddChild(innerMargin);

                var cardHBox = new HBoxContainer();
                cardHBox.AddThemeConstantOverride("separation", 16);
                innerMargin.AddChild(cardHBox);

                // Large emoji icon
                var emojiPanel = MakePanel(64f, 64f, new Color(1f, 1f, 1f, 0.20f), 16);
                emojiPanel.CustomMinimumSize = new Vector2(64f, 64f);
                var emojiCenter = new CenterContainer();
                emojiCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                emojiPanel.AddChild(emojiCenter);
                var emojiLbl = MakeLabel(emoji, 32, ColorWhite);
                emojiCenter.AddChild(emojiLbl);
                cardHBox.AddChild(emojiPanel);

                // Text column
                var textVBox = new VBoxContainer();
                textVBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                textVBox.AddThemeConstantOverride("separation", 6);
                cardHBox.AddChild(textVBox);

                var titleLbl = MakeLabel(title, 17, ColorWhite, bold: true);
                textVBox.AddChild(titleLbl);

                var descLbl = MakeLabel(description, 13, new Color(1f, 1f, 1f, 0.80f));
                descLbl.AutowrapMode = TextServer.AutowrapMode.Word;
                textVBox.AddChild(descLbl);

                // CTA button
                var ctaBtn = MakeButton("Start \u2192", new Color(1f, 1f, 1f, 0.25f), ColorWhite, 13);
                ctaBtn.CustomMinimumSize = new Vector2(90f, 36f);
                ctaBtn.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
                textVBox.AddChild(ctaBtn);

                // Full card button overlay
                var cardBtn = new Button();
                cardBtn.Flat = true;
                cardBtn.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                cardBtn.Text = "";
                var invisStyle = new StyleBoxFlat { BgColor = new Color(0f, 0f, 0f, 0f) };
                cardBtn.AddThemeStyleboxOverride("normal",  invisStyle);
                cardBtn.AddThemeStyleboxOverride("hover",   invisStyle);
                cardBtn.AddThemeStyleboxOverride("pressed", invisStyle);
                cardBtn.AddThemeStyleboxOverride("focus",   invisStyle);
                card.AddChild(cardBtn);
            }
        }

        // ── CRISIS BANNER ────────────────────────────────────────────────
        private void BuildCrisisBanner(VBoxContainer parent)
        {
            var margin = new MarginContainer();
            margin.AddThemeConstantOverride("margin_left",   16);
            margin.AddThemeConstantOverride("margin_right",  16);
            margin.AddThemeConstantOverride("margin_top",    20);
            margin.AddThemeConstantOverride("margin_bottom", 0);
            parent.AddChild(margin);

            var bannerBg = new Color(ColorUrgent.R, ColorUrgent.G, ColorUrgent.B, 0.10f);
            var banner = MakePanel(358f, 0f, bannerBg, 16, new Color(ColorUrgent.R, ColorUrgent.G, ColorUrgent.B, 0.30f), 1);
            banner.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            margin.AddChild(banner);

            var bannerMargin = new MarginContainer();
            bannerMargin.AddThemeConstantOverride("margin_left",   16);
            bannerMargin.AddThemeConstantOverride("margin_right",  16);
            bannerMargin.AddThemeConstantOverride("margin_top",    14);
            bannerMargin.AddThemeConstantOverride("margin_bottom", 14);
            banner.AddChild(bannerMargin);

            var bannerVBox = new VBoxContainer();
            bannerVBox.AddThemeConstantOverride("separation", 8);
            bannerMargin.AddChild(bannerVBox);

            var headerRow = new HBoxContainer();
            headerRow.AddThemeConstantOverride("separation", 8);
            bannerVBox.AddChild(headerRow);

            var alertIcon = MakeLabel("\u26A0\uFE0F", 16, ColorUrgent);
            headerRow.AddChild(alertIcon);

            var alertTitle = MakeLabel("Need immediate help?", 14, ColorUrgent, bold: true);
            headerRow.AddChild(alertTitle);

            var alertSpacer = new Control();
            alertSpacer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            headerRow.AddChild(alertSpacer);

            // Helpline list
            foreach (var (name, number, desc) in WellnessData.CrisisHelplines)
            {
                var lineRow = new HBoxContainer();
                lineRow.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                lineRow.AddThemeConstantOverride("separation", 8);
                bannerVBox.AddChild(lineRow);

                var phoneLbl = MakeLabel("\U0001F4DE", 12, ColorTextSecondary);
                lineRow.AddChild(phoneLbl);

                var nameLbl = MakeLabel(name, 12, ColorTextPrimary);
                lineRow.AddChild(nameLbl);

                var lineSpacer = new Control();
                lineSpacer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                lineRow.AddChild(lineSpacer);

                var numberLbl = MakeLabel(number, 12, ColorUrgent, bold: true);
                lineRow.AddChild(numberLbl);
            }

            var reassure = MakeLabel("All calls are confidential", 10, ColorTextTertiary);
            reassure.HorizontalAlignment = HorizontalAlignment.Center;
            reassure.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            bannerVBox.AddChild(reassure);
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

            var normalStyle = new StyleBoxFlat
            {
                BgColor = bgColor,
                CornerRadiusTopLeft = 10, CornerRadiusTopRight = 10,
                CornerRadiusBottomLeft = 10, CornerRadiusBottomRight = 10,
            };
            btn.AddThemeStyleboxOverride("normal",  normalStyle);
            btn.AddThemeStyleboxOverride("hover",   normalStyle);
            btn.AddThemeStyleboxOverride("pressed", normalStyle);
            btn.AddThemeStyleboxOverride("focus",   normalStyle);
            return btn;
        }
    }
}
