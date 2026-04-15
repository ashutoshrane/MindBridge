using Godot;

namespace MindBridge
{
    public partial class BreathingScreen : Control
    {
        // ── Color palette ────────────────────────────────────────────────
        private static readonly Color ColorHavenSage    = new Color(0.420f, 0.561f, 0.443f);
        private static readonly Color ColorBg           = new Color(0.961f, 0.949f, 0.929f);
        private static readonly Color ColorSurface      = new Color(0.980f, 0.973f, 0.961f);
        private static readonly Color ColorTextPrimary  = new Color(0.176f, 0.165f, 0.149f);
        private static readonly Color ColorTextSecondary= new Color(0.420f, 0.396f, 0.376f);
        private static readonly Color ColorTextTertiary = new Color(0.639f, 0.620f, 0.596f);
        private static readonly Color ColorBorder       = new Color(0.910f, 0.894f, 0.875f);
        private static readonly Color ColorWhite        = new Color(0.984f, 0.976f, 0.961f);

        public int ExerciseIndex { get; set; } = 0;

        // State
        private Label _instructionLabel;
        private Label _timerLabel;
        private PanelContainer _breathCircle;
        private bool _isRunning = false;
        private int _currentPhase = 0;   // 0=inhale, 1=hold, 2=exhale
        private int _currentCycle = 0;
        private float _phaseTimer = 0f;

        public override void _Ready()
        {
            SetAnchorsPreset(Control.LayoutPreset.FullRect);
            ClipContents = true;

            // Background
            var bgRect = new ColorRect();
            bgRect.Color = ColorBg;
            bgRect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            bgRect.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            bgRect.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            AddChild(bgRect);

            var exercise = WellnessData.BreathingExercises[ExerciseIndex];

            // Root VBox
            var rootVBox = new VBoxContainer();
            rootVBox.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            rootVBox.AddThemeConstantOverride("separation", 0);
            AddChild(rootVBox);

            // Header with back button
            BuildHeader(rootVBox, exercise.name);

            // Main content area
            var contentCenter = new CenterContainer();
            contentCenter.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            contentCenter.SizeFlagsVertical   = Control.SizeFlags.ExpandFill;
            rootVBox.AddChild(contentCenter);

            var contentVBox = new VBoxContainer();
            contentVBox.AddThemeConstantOverride("separation", 24);
            contentCenter.AddChild(contentVBox);

            // Breathing circle (Haven Sage, expands/contracts)
            var circleCenter = new CenterContainer();
            circleCenter.CustomMinimumSize = new Vector2(200f, 200f);
            contentVBox.AddChild(circleCenter);

            _breathCircle = MakePanel(120f, 120f, ColorHavenSage, 60);
            _breathCircle.CustomMinimumSize = new Vector2(120f, 120f);

            var circleInnerCenter = new CenterContainer();
            circleInnerCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            _breathCircle.AddChild(circleInnerCenter);

            var breathEmoji = MakeLabel(exercise.emoji, 36, ColorWhite);
            circleInnerCenter.AddChild(breathEmoji);

            circleCenter.AddChild(_breathCircle);

            // Instruction text
            _instructionLabel = MakeLabel("Tap Start to begin", 20, ColorTextPrimary, bold: true);
            _instructionLabel.HorizontalAlignment = HorizontalAlignment.Center;
            _instructionLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            contentVBox.AddChild(_instructionLabel);

            // Timer text
            _timerLabel = MakeLabel($"{exercise.inhale + exercise.hold + exercise.exhale}s per cycle \u00B7 {exercise.cycles} cycles", 14, ColorTextTertiary);
            _timerLabel.HorizontalAlignment = HorizontalAlignment.Center;
            _timerLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            contentVBox.AddChild(_timerLabel);

            // Description
            var descLbl = MakeLabel(exercise.description, 13, ColorTextSecondary);
            descLbl.HorizontalAlignment = HorizontalAlignment.Center;
            descLbl.AutowrapMode = TextServer.AutowrapMode.Word;
            descLbl.CustomMinimumSize = new Vector2(300f, 0f);
            descLbl.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
            contentVBox.AddChild(descLbl);

            // Start button
            var btnCenter = new CenterContainer();
            btnCenter.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            contentVBox.AddChild(btnCenter);

            var startBtn = MakeButton("Start Breathing", ColorHavenSage, ColorWhite, 16);
            startBtn.CustomMinimumSize = new Vector2(200f, 52f);
            btnCenter.AddChild(startBtn);

            startBtn.Pressed += () =>
            {
                if (!_isRunning)
                {
                    _isRunning = true;
                    _currentPhase = 0;
                    _currentCycle = 0;
                    _phaseTimer = 0f;
                    startBtn.Text = "Pause";
                }
                else
                {
                    _isRunning = false;
                    startBtn.Text = "Resume";
                }
            };

            // Bottom padding
            var bottomPad = new Control();
            bottomPad.CustomMinimumSize = new Vector2(0f, 40f);
            rootVBox.AddChild(bottomPad);
        }

        public override void _Process(double delta)
        {
            if (!_isRunning) return;

            var exercise = WellnessData.BreathingExercises[ExerciseIndex];
            _phaseTimer += (float)delta;

            float phaseDuration;
            string instruction;

            switch (_currentPhase)
            {
                case 0: // Inhale
                    phaseDuration = exercise.inhale;
                    instruction = "Breathe In...";
                    break;
                case 1: // Hold
                    phaseDuration = exercise.hold;
                    instruction = exercise.hold > 0 ? "Hold..." : "Breathe In...";
                    if (exercise.hold == 0) { _currentPhase = 2; return; }
                    break;
                case 2: // Exhale
                    phaseDuration = exercise.exhale;
                    instruction = "Breathe Out...";
                    break;
                default:
                    phaseDuration = 1f;
                    instruction = "";
                    break;
            }

            _instructionLabel.Text = instruction;
            int remaining = Mathf.CeilToInt(phaseDuration - _phaseTimer);
            if (remaining < 0) remaining = 0;
            _timerLabel.Text = $"Cycle {_currentCycle + 1}/{exercise.cycles} \u00B7 {remaining}s";

            // Animate circle scale based on phase
            float progress = _phaseTimer / phaseDuration;
            float scale;
            if (_currentPhase == 0) // Inhale: grow
                scale = Mathf.Lerp(1.0f, 1.6f, Mathf.Clamp(progress, 0f, 1f));
            else if (_currentPhase == 2) // Exhale: shrink
                scale = Mathf.Lerp(1.6f, 1.0f, Mathf.Clamp(progress, 0f, 1f));
            else // Hold: stay expanded
                scale = 1.6f;

            _breathCircle.Scale = new Vector2(scale, scale);
            _breathCircle.PivotOffset = _breathCircle.Size / 2f;

            if (_phaseTimer >= phaseDuration)
            {
                _phaseTimer = 0f;
                _currentPhase++;

                if (_currentPhase > 2)
                {
                    _currentPhase = 0;
                    _currentCycle++;

                    if (_currentCycle >= exercise.cycles)
                    {
                        _isRunning = false;
                        _instructionLabel.Text = "Well done! \U0001F331";
                        _timerLabel.Text = "Exercise complete";
                        _breathCircle.Scale = new Vector2(1f, 1f);
                    }
                }
            }
        }

        // ── HEADER ───────────────────────────────────────────────────────
        private void BuildHeader(VBoxContainer parent, string exerciseName)
        {
            var header = MakePanel(390f, 90f, ColorSurface, 0, ColorBorder, 0);
            header.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            parent.AddChild(header);

            var headerVBox = new VBoxContainer();
            headerVBox.AddThemeConstantOverride("separation", 0);
            header.AddChild(headerVBox);

            var statusPad = new Control();
            statusPad.CustomMinimumSize = new Vector2(390f, 32f);
            headerVBox.AddChild(statusPad);

            var rowMargin = new MarginContainer();
            rowMargin.AddThemeConstantOverride("margin_left",  12);
            rowMargin.AddThemeConstantOverride("margin_right", 16);
            headerVBox.AddChild(rowMargin);

            var row = new HBoxContainer();
            row.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            row.AddThemeConstantOverride("separation", 12);
            rowMargin.AddChild(row);

            // Back button
            var backBtn = MakeButton("\u2190", new Color(0f, 0f, 0f, 0f), ColorTextPrimary, 20);
            backBtn.CustomMinimumSize = new Vector2(40f, 40f);
            var backStyle = new StyleBoxFlat { BgColor = new Color(0f, 0f, 0f, 0f) };
            backBtn.AddThemeStyleboxOverride("normal",  backStyle);
            backBtn.AddThemeStyleboxOverride("hover",   backStyle);
            backBtn.AddThemeStyleboxOverride("pressed", backStyle);
            backBtn.AddThemeStyleboxOverride("focus",   backStyle);
            row.AddChild(backBtn);

            backBtn.Pressed += () =>
            {
                // Find Main and pop this screen
                var main = GetTree().Root.GetNodeOrNull<Main>("Main");
                main?.PopScreen();
            };

            var titleLbl = MakeLabel(exerciseName, 18, ColorTextPrimary, bold: true);
            titleLbl.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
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
                CornerRadiusTopLeft = 16, CornerRadiusTopRight = 16,
                CornerRadiusBottomLeft = 16, CornerRadiusBottomRight = 16,
            };
            var hoverStyle = new StyleBoxFlat
            {
                BgColor = new Color(bgColor.R + 0.05f, bgColor.G + 0.05f, bgColor.B + 0.05f, bgColor.A),
                CornerRadiusTopLeft = 16, CornerRadiusTopRight = 16,
                CornerRadiusBottomLeft = 16, CornerRadiusBottomRight = 16,
            };
            btn.AddThemeStyleboxOverride("normal",  normalStyle);
            btn.AddThemeStyleboxOverride("hover",   hoverStyle);
            btn.AddThemeStyleboxOverride("pressed", hoverStyle);
            btn.AddThemeStyleboxOverride("focus",   normalStyle);
            return btn;
        }
    }
}
