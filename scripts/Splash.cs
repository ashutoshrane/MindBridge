using Godot;

namespace MindBridge
{
    public partial class Splash : Control
    {
        [Signal] public delegate void SplashCompletedEventHandler();

        // ── Color palette ────────────────────────────────────────────────
        private static readonly Color ColorHavenSage    = new Color(0.420f, 0.561f, 0.443f);
        private static readonly Color ColorSunsetPeach  = new Color(0.910f, 0.659f, 0.486f);
        private static readonly Color ColorWarmWhite    = new Color(0.984f, 0.976f, 0.961f);

        public override void _Ready()
        {
            // ── Root: full-rect Haven Sage background ──────────────────
            SetAnchorsPreset(Control.LayoutPreset.FullRect);
            ClipContents = true;

            var bg = MakePanel(390f, 844f, ColorHavenSage, 0);
            bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            bg.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            bg.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            AddChild(bg);

            // ── Subtle top accent bar (4px, Sunset Peach) ───────────────
            var topBar = MakePanel(390f, 4f, ColorSunsetPeach, 0);
            topBar.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
            topBar.CustomMinimumSize = new Vector2(390f, 4f);
            AddChild(topBar);

            // ── Center content via CenterContainer ──────────────────────
            var centerContainer = new CenterContainer();
            centerContainer.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            centerContainer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            centerContainer.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            AddChild(centerContainer);

            var centerVBox = new VBoxContainer();
            centerVBox.Alignment = BoxContainer.AlignmentMode.Center;
            centerVBox.AddThemeConstantOverride("separation", 16);
            centerContainer.AddChild(centerVBox);

            // Leaf icon circle: 90x90 warm white with opacity, leaf emoji
            var iconColor = new Color(ColorWarmWhite.R, ColorWarmWhite.G, ColorWarmWhite.B, 0.20f);
            var iconPanel = MakePanel(90f, 90f, iconColor, 45);
            iconPanel.CustomMinimumSize = new Vector2(90f, 90f);
            var iconCenter = new CenterContainer();
            iconCenter.CustomMinimumSize = new Vector2(90f, 90f);
            var iconLabel = MakeLabel("\U0001F33F", 42, ColorWarmWhite);
            iconLabel.HorizontalAlignment = HorizontalAlignment.Center;
            iconLabel.VerticalAlignment   = VerticalAlignment.Center;
            iconCenter.AddChild(iconLabel);
            iconPanel.AddChild(iconCenter);

            var iconRow = new CenterContainer();
            iconRow.CustomMinimumSize = new Vector2(0f, 90f);
            iconRow.AddChild(iconPanel);
            centerVBox.AddChild(iconRow);

            // Title: "MindBridge" 30px warm white
            var title = MakeLabel("MindBridge", 30, ColorWarmWhite, bold: true);
            title.HorizontalAlignment = HorizontalAlignment.Center;
            title.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            centerVBox.AddChild(title);

            // Tagline: "Your safe space" in Sunset Peach
            var tagline = MakeLabel("Your safe space", 15, ColorSunsetPeach);
            tagline.HorizontalAlignment = HorizontalAlignment.Center;
            tagline.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            centerVBox.AddChild(tagline);

            // Peach divider: 40x2
            var dividerRow = new CenterContainer();
            var divider = MakePanel(40f, 2f, ColorSunsetPeach, 1);
            dividerRow.AddChild(divider);
            centerVBox.AddChild(dividerRow);

            // Sub-label: "Digital Mental Health Support" 12px warm white 50%
            var subColor = new Color(ColorWarmWhite.R, ColorWarmWhite.G, ColorWarmWhite.B, 0.50f);
            var subLabel = MakeLabel("Digital Mental Health Support", 12, subColor);
            subLabel.HorizontalAlignment = HorizontalAlignment.Center;
            subLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            centerVBox.AddChild(subLabel);

            // Gentle fade-in animation (0.8s ease-out, slower than typical)
            centerContainer.Modulate = new Color(1f, 1f, 1f, 0f);
            var fadeIn = CreateTween();
            fadeIn.TweenProperty(centerContainer, "modulate:a", 1.0f, 0.8f)
                  .SetEase(Tween.EaseType.Out)
                  .SetTrans(Tween.TransitionType.Sine);

            // ── Bottom area: dots + powered-by text ─────────────────────
            var bottomAnchor = new Control();
            bottomAnchor.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
            bottomAnchor.CustomMinimumSize = new Vector2(390f, 80f);
            bottomAnchor.OffsetTop   = -80f;
            bottomAnchor.OffsetBottom = 0f;
            AddChild(bottomAnchor);

            var bottomVBox = new VBoxContainer();
            bottomVBox.Alignment = BoxContainer.AlignmentMode.Center;
            bottomVBox.AddThemeConstantOverride("separation", 8);
            bottomVBox.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            bottomAnchor.AddChild(bottomVBox);

            // 3 pulsing warm white dots
            var dotsRow = new CenterContainer();
            var dotsHBox = new HBoxContainer();
            dotsHBox.AddThemeConstantOverride("separation", 8);
            dotsRow.AddChild(dotsHBox);

            for (int i = 0; i < 3; i++)
            {
                var dotPanel = new PanelContainer();
                dotPanel.CustomMinimumSize = new Vector2(8f, 8f);
                var dotStyle = new StyleBoxFlat
                {
                    BgColor = ColorWarmWhite,
                    CornerRadiusTopLeft    = 4,
                    CornerRadiusTopRight   = 4,
                    CornerRadiusBottomLeft = 4,
                    CornerRadiusBottomRight = 4
                };
                dotPanel.AddThemeStyleboxOverride("panel", dotStyle);
                dotsHBox.AddChild(dotPanel);

                float delay = i * 0.2f;
                var dotTween = CreateTween();
                dotTween.SetLoops();
                dotTween.TweenInterval(delay);
                dotTween.TweenProperty(dotPanel, "modulate:a", 0.3f, 0.4f)
                        .SetEase(Tween.EaseType.InOut)
                        .SetTrans(Tween.TransitionType.Sine);
                dotTween.TweenProperty(dotPanel, "modulate:a", 1.0f, 0.4f)
                        .SetEase(Tween.EaseType.InOut)
                        .SetTrans(Tween.TransitionType.Sine);
            }

            bottomVBox.AddChild(dotsRow);

            // "Powered by SIH25092"
            var poweredColor = new Color(ColorWarmWhite.R, ColorWarmWhite.G, ColorWarmWhite.B, 0.50f);
            var poweredLabel = MakeLabel("Powered by SIH25092", 11, poweredColor);
            poweredLabel.HorizontalAlignment = HorizontalAlignment.Center;
            poweredLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            bottomVBox.AddChild(poweredLabel);

            // ── Timer: emit SplashCompleted after 2.5s ───────────────────
            GetTree().CreateTimer(2.5f).Timeout += () =>
            {
                EmitSignal(SignalName.SplashCompleted);
            };
        }

        // ── Helpers ──────────────────────────────────────────────────────
        private static PanelContainer MakePanel(float w, float h, Color color, int radius = 0)
        {
            var panel = new PanelContainer();
            panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = color,
                CornerRadiusTopLeft     = radius,
                CornerRadiusTopRight    = radius,
                CornerRadiusBottomLeft  = radius,
                CornerRadiusBottomRight = radius
            });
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
