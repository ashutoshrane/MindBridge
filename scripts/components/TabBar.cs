using Godot;

namespace MindBridge
{
    /// <summary>
    /// Bottom tab bar component for 5-tab navigation.
    /// Note: The tab bar is built programmatically in Main.cs (same as Vanyatra pattern).
    /// This script exists as a standalone component reference if needed.
    /// </summary>
    public partial class TabBar : Control
    {
        // ── Color palette ────────────────────────────────────────────────
        private static readonly Color ColorHavenSage    = new Color(0.420f, 0.561f, 0.443f);
        private static readonly Color ColorSurface      = new Color(0.980f, 0.973f, 0.961f);
        private static readonly Color ColorTextSecondary= new Color(0.420f, 0.396f, 0.376f);
        private static readonly Color ColorBorder       = new Color(0.910f, 0.894f, 0.875f);

        private static readonly string[] TabLabels = { "Home", "Explore", "Talk", "Journal", "Profile" };
        private static readonly string[] TabEmoji  = { "\U0001F3E0", "\U0001F9ED", "\U0001F4AC", "\U0001F4D4", "\U0001F464" };

        private int _activeTab = 0;

        public override void _Ready()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);
            CustomMinimumSize = new Vector2(0, 72);

            var bar = new Panel();
            bar.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            bar.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = ColorSurface,
                BorderColor = ColorBorder,
                BorderWidthTop = 1,
            });
            AddChild(bar);

            var hbox = new HBoxContainer();
            hbox.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            hbox.AddThemeConstantOverride("separation", 0);
            bar.AddChild(hbox);

            for (int i = 0; i < TabLabels.Length; i++)
            {
                int idx = i;
                var btn = new Button();
                btn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                btn.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
                btn.FocusMode = Control.FocusModeEnum.None;

                var normalStyle  = new StyleBoxFlat { BgColor = new Color(0, 0, 0, 0) };
                btn.AddThemeStyleboxOverride("normal",  normalStyle);
                btn.AddThemeStyleboxOverride("hover",   normalStyle);
                btn.AddThemeStyleboxOverride("pressed", normalStyle);
                btn.AddThemeStyleboxOverride("focus",   normalStyle);

                var vbox = new VBoxContainer();
                vbox.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                vbox.AddThemeConstantOverride("separation", 2);
                vbox.Alignment = BoxContainer.AlignmentMode.Center;
                btn.AddChild(vbox);

                var emoji = new Label { Text = TabEmoji[i] };
                emoji.HorizontalAlignment = HorizontalAlignment.Center;
                emoji.AddThemeFontSizeOverride("font_size", 22);
                vbox.AddChild(emoji);

                var label = new Label { Text = TabLabels[i] };
                label.HorizontalAlignment = HorizontalAlignment.Center;
                label.AddThemeFontSizeOverride("font_size", 10);
                label.AddThemeColorOverride("font_color", ColorTextSecondary);
                vbox.AddChild(label);

                btn.Pressed += () =>
                {
                    AppState.Instance?.SelectTab(idx);
                };

                hbox.AddChild(btn);
            }
        }
    }
}
