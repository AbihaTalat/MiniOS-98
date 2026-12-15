using System;
using System.Collections.Generic;
using System.Drawing;

namespace MiniOS.Mascot
{
    public class MascotAnimationEngine
    {
        private readonly Random rng = new();

        public MascotMood Mood { get; set; } = MascotMood.Happy;
        public MascotSpecialAction Action { get; private set; } = MascotSpecialAction.StartupEntrance;
        public bool AnimationsEnabled { get; set; } = true;
        public bool IsSleeping => Action == MascotSpecialAction.Sleeping || Action == MascotSpecialAction.FallingAsleep;

        // Time & phase
        public float Time { get; private set; }
        public float ActionTimer { get; private set; }
        public float ActionDuration { get; private set; } = 1.6f;

        // Squash & stretch spring
        public float ScaleX { get; private set; } = 1f;
        public float ScaleY { get; private set; } = 1f;
        private float scaleVx;
        private float scaleVy;

        // Pose offsets
        public float FloatY { get; private set; }
        public float OffsetX { get; private set; }
        public float OffsetY { get; private set; }
        public float RotationDeg { get; private set; }
        public float AntennaSway { get; private set; }
        public float ArmWavePhase { get; private set; }
        public float EntranceScale { get; private set; } = 0.2f;

        // Eyes & blinking
        public float LookX { get; private set; }
        public float LookY { get; private set; }
        private float targetLookX;
        private float targetLookY;
        public float BlinkAmount { get; private set; } // 0 = open, 1 = closed
        private float blinkCooldown = 2.5f;
        private bool doubleBlinkPending;
        private float blinkProgress = -1f;

        // Spontaneous & inactivity timers
        private float idleGlanceTimer = 2.0f;
        private float idleBehaviorTimer = 7.0f;
        private float sparkleTimer = 3.5f;
        public float InactivitySeconds { get; private set; }
        public bool IsDragging { get; set; }
        public bool IsHovered { get; set; }
        public int Happiness { get; set; } = 85;
        public int Energy { get; set; } = 90;

        // Speech bubble
        public string SpeechText { get; private set; } = "";
        public float SpeechTimer { get; private set; }
        public MascotMood SpeechMood { get; private set; } = MascotMood.Happy;

        // Particles
        public List<MascotParticle> Particles { get; } = new();

        // Callback for spontaneous events
        public event Action<string, MascotMood>? OnSpontaneousSpeak;

        public void TriggerStartup(string greeting, MascotMood startMood, bool sleepy)
        {
            Mood = startMood;
            Action = MascotSpecialAction.StartupEntrance;
            ActionTimer = 0f;
            ActionDuration = 1.6f;
            EntranceScale = 0.1f;
            ApplySquish(0.75f, 1.35f);
            SpawnBurst(ParticleKind.Sparkle, 8, 0, 0);
            Say(greeting, startMood, 4.2f);

            if (sleepy)
                Energy = 45;
        }

        public void Say(string text, MascotMood mood, float duration = 3.2f)
        {
            SpeechText = text;
            SpeechMood = mood;
            SpeechTimer = duration;
        }

        public void ResetInactivity() => InactivitySeconds = 0f;

        public void ApplySquish(float sx, float sy)
        {
            ScaleX = sx;
            ScaleY = sy;
            scaleVx = 0f;
            scaleVy = 0f;
        }

        public void StartAction(MascotSpecialAction action, float duration, MascotMood? mood = null)
        {
            Action = action;
            ActionTimer = 0f;
            ActionDuration = duration;
            if (mood.HasValue) Mood = mood.Value;
        }

        public void PutToSleep(string line)
        {
            StartAction(MascotSpecialAction.FallingAsleep, 1.4f, MascotMood.Sleepy);
            Say(line, MascotMood.Sleepy, 3.0f);
        }

        public void WakeUp(string line, bool startled = false)
        {
            ResetInactivity();
            Energy = Math.Min(100, Energy + 30);
            StartAction(startled ? MascotSpecialAction.WakingUp : MascotSpecialAction.Wave, 1.5f,
                startled ? MascotMood.Surprised : MascotMood.Happy);
            ApplySquish(0.8f, 1.32f);
            SpawnBurst(ParticleKind.Sparkle, 6, 0, -10);
            Say(line, startled ? MascotMood.Surprised : MascotMood.Happy, 3.2f);
        }

        public void TriggerPet(string line)
        {
            ResetInactivity();
            Happiness = Math.Min(100, Happiness + 12);
            StartAction(MascotSpecialAction.Petting, 2.2f, MascotMood.Happy);
            ApplySquish(1.18f, 0.85f);
            SpawnBurst(ParticleKind.Heart, 6, 0, -16);
            Say(line, MascotMood.Happy, 3.2f);
        }

        public void TriggerFeed(string line)
        {
            ResetInactivity();
            Happiness = Math.Min(100, Happiness + 15);
            Energy = Math.Min(100, Energy + 15);
            StartAction(MascotSpecialAction.Eating, 2.4f, MascotMood.Excited);
            Particles.Add(new MascotParticle
            {
                Kind = ParticleKind.Treat,
                X = 48f,
                Y = -12f,
                Vx = -24f,
                Vy = 4f,
                Life = 1.1f,
                MaxLife = 1.1f,
                Size = 14f,
                Color = Color.FromArgb(255, 160, 195)
            });
            Say(line, MascotMood.Excited, 3.4f);
        }

        public void TriggerDance(string line)
        {
            ResetInactivity();
            Happiness = Math.Min(100, Happiness + 10);
            StartAction(MascotSpecialAction.Dance, 3.4f, MascotMood.Excited);
            SpawnBurst(ParticleKind.MusicNote, 5, 0, -15);
            Say(line, MascotMood.Excited, 3.2f);
        }

        public void TriggerSneeze(string line)
        {
            StartAction(MascotSpecialAction.Sneeze, 1.6f, MascotMood.Surprised);
            Say(line, MascotMood.Surprised, 2.8f);
        }

        public void TriggerHyperCelebration(string line)
        {
            ResetInactivity();
            Happiness = 100;
            StartAction(MascotSpecialAction.HyperCelebration, 3.0f, MascotMood.Excited);
            SpawnBurst(ParticleKind.Sparkle, 12, 0, -10);
            SpawnBurst(ParticleKind.Heart, 6, 0, -15);
            Say(line, MascotMood.Excited, 3.4f);
        }

        public void TriggerLandingBounce()
        {
            ApplySquish(1.28f, 0.74f);
            SpawnBurst(ParticleKind.Puff, 4, 0, 26);
        }

        public void SpawnBurst(ParticleKind kind, int count, float cx, float cy)
        {
            Color[] colors =
            {
                Color.FromArgb(255, 175, 215),
                Color.FromArgb(195, 180, 255),
                Color.FromArgb(165, 225, 255),
                Color.FromArgb(255, 232, 150)
            };

            for (int i = 0; i < count; i++)
            {
                double angle = rng.NextDouble() * Math.PI * 2;
                float speed = 18f + (float)rng.NextDouble() * 36f;
                Particles.Add(new MascotParticle
                {
                    Kind = kind,
                    X = cx + (float)(rng.NextDouble() * 14 - 7),
                    Y = cy + (float)(rng.NextDouble() * 14 - 7),
                    Vx = (float)Math.Cos(angle) * speed,
                    Vy = (float)Math.Sin(angle) * speed - 18f,
                    Life = 0.9f + (float)rng.NextDouble() * 0.6f,
                    MaxLife = 1.5f,
                    Size = 6f + (float)rng.NextDouble() * 5f,
                    Color = colors[rng.Next(colors.Length)]
                });
            }
        }

        public void Update(float dt, PointF cursorDeltaFromCenter, bool gameActive)
        {
            if (!AnimationsEnabled)
            {
                if (SpeechTimer > 0) SpeechTimer -= dt;
                return;
            }

            Time += dt;
            if (SpeechTimer > 0)
            {
                SpeechTimer -= dt;
                if (SpeechTimer <= 0) SpeechText = "";
            }

            // Track inactivity for auto-sleep
            if (!IsDragging && !IsHovered && !gameActive && !IsSleeping)
            {
                InactivitySeconds += dt;
                if (InactivitySeconds > 55f)
                {
                    Mood = MascotMood.Sleepy;
                }
                if (InactivitySeconds > 80f)
                {
                    StartAction(MascotSpecialAction.FallingAsleep, 1.5f, MascotMood.Sleepy);
                    OnSpontaneousSpeak?.Invoke("I think I need a nap...", MascotMood.Sleepy);
                }
            }

            // Spring physics back to (1,1) + subtle breathing
            float breath = (float)Math.Sin(Time * (IsSleeping ? 1.8f : 3.2f)) * 0.035f;
            float targetSx = 1f + breath;
            float targetSy = 1f - breath;

            if (IsDragging)
            {
                targetSx = 0.88f + (float)Math.Sin(Time * 18f) * 0.06f;
                targetSy = 1.16f - (float)Math.Sin(Time * 18f) * 0.05f;
            }

            const float stiffness = 140f;
            const float damping = 11f;
            scaleVx += ((targetSx - ScaleX) * stiffness - scaleVx * damping) * dt;
            scaleVy += ((targetSy - ScaleY) * stiffness - scaleVy * damping) * dt;
            ScaleX = Math.Clamp(ScaleX + scaleVx * dt, 0.62f, 1.45f);
            ScaleY = Math.Clamp(ScaleY + scaleVy * dt, 0.62f, 1.45f);

            // Continuous gentle float
            float floatSpeed = IsSleeping ? 1.4f : (Mood == MascotMood.Excited ? 5.2f : 2.5f);
            float floatAmp = IsSleeping ? 3.5f : (Mood == MascotMood.Sad ? 2.5f : 6.0f);
            FloatY = (float)Math.Sin(Time * floatSpeed) * floatAmp;
            AntennaSway = (float)Math.Sin(Time * 3.4f) * 5f + (IsDragging ? (float)Math.Sin(Time * 20f) * 8f : 0f);
            ArmWavePhase = Time * 5f;

            // Reset per-frame pose modifiers
            OffsetX = 0f;
            OffsetY = 0f;
            RotationDeg = IsDragging ? (float)Math.Sin(Time * 16f) * 10f : (float)Math.Sin(Time * 1.5f) * 2.5f;
            EntranceScale = 1f;

            // Mood baseline motion
            if (Action == MascotSpecialAction.None && !IsDragging)
            {
                switch (Mood)
                {
                    case MascotMood.Happy:
                        OffsetY = -Math.Abs((float)Math.Sin(Time * 4.2f)) * 4f;
                        break;
                    case MascotMood.Curious:
                        RotationDeg = 10f * (float)Math.Sin(Time * 1.4f);
                        break;
                    case MascotMood.Confused:
                        RotationDeg = 14f;
                        break;
                    case MascotMood.Excited:
                        OffsetY = -Math.Abs((float)Math.Sin(Time * 8.5f)) * 9f;
                        break;
                    case MascotMood.Playful:
                        RotationDeg = (float)Math.Sin(Time * 7.5f) * 8f;
                        OffsetX = (float)Math.Sin(Time * 4.5f) * 4f;
                        break;
                    case MascotMood.Sad:
                        OffsetY = 4f;
                        RotationDeg = -4f;
                        break;
                }
            }

            // Special action choreography
            UpdateSpecialAction(dt);

            // Blinking (natural + random double blinks)
            UpdateBlink(dt);

            // Eye tracking (follows cursor when nearby or hovered, otherwise looks around)
            UpdateEyeTracking(dt, cursorDeltaFromCenter);

            // Spontaneous sparkles & quirky idle behaviors
            UpdateSpontaneous(dt, gameActive);

            // Update particles
            UpdateParticles(dt);
        }

        private void UpdateSpecialAction(float dt)
        {
            if (Action == MascotSpecialAction.None) return;

            ActionTimer += dt;
            float t = Math.Clamp(ActionTimer / Math.Max(0.01f, ActionDuration), 0f, 1f);

            switch (Action)
            {
                case MascotSpecialAction.StartupEntrance:
                    EntranceScale = Math.Min(1f, 0.15f + t * 1.15f);
                    OffsetY = -Math.Abs((float)Math.Sin(t * Math.PI * 2.5f)) * (1f - t) * 26f;
                    ArmWavePhase = Time * 14f;
                    if (t >= 1f) Action = MascotSpecialAction.None;
                    break;

                case MascotSpecialAction.Hop:
                    OffsetY = -(float)Math.Sin(t * Math.PI) * 22f;
                    if (t >= 1f)
                    {
                        ApplySquish(1.22f, 0.8f);
                        Action = MascotSpecialAction.None;
                    }
                    break;

                case MascotSpecialAction.Spin:
                    RotationDeg = t * 360f;
                    OffsetY = -(float)Math.Sin(t * Math.PI) * 14f;
                    if (t >= 1f) Action = MascotSpecialAction.None;
                    break;

                case MascotSpecialAction.Dance:
                    OffsetY = -Math.Abs((float)Math.Sin(ActionTimer * 9f)) * 16f;
                    OffsetX = (float)Math.Sin(ActionTimer * 4.5f) * 12f;
                    RotationDeg = (float)Math.Sin(ActionTimer * 9f) * 18f + (t > 0.45f && t < 0.72f ? (t - 0.45f) / 0.27f * 360f : 0f);
                    ArmWavePhase = ActionTimer * 18f;
                    if (rng.NextDouble() < dt * 4.0)
                        SpawnBurst(rng.Next(2) == 0 ? ParticleKind.Sparkle : ParticleKind.MusicNote, 1, OffsetX, OffsetY - 12);
                    if (t >= 1f) Action = MascotSpecialAction.None;
                    break;

                case MascotSpecialAction.HyperCelebration:
                    OffsetY = -Math.Abs((float)Math.Sin(ActionTimer * 13f)) * 22f;
                    RotationDeg = ActionTimer * 420f;
                    if (rng.NextDouble() < dt * 7.0)
                        SpawnBurst(ParticleKind.Sparkle, 1, 0, -14);
                    if (t >= 1f)
                    {
                        Mood = MascotMood.Happy;
                        Action = MascotSpecialAction.None;
                    }
                    break;

                case MascotSpecialAction.Sneeze:
                    if (t < 0.45f)
                    {
                        // Inhale squash
                        ScaleX = 1.18f;
                        ScaleY = 0.82f;
                        OffsetY = 4f;
                    }
                    else if (t < 0.65f)
                    {
                        // ACHOO!
                        ScaleX = 0.78f;
                        ScaleY = 1.3f;
                        OffsetY = -12f;
                        RotationDeg = (float)Math.Sin(ActionTimer * 50f) * 16f;
                        if (Math.Abs(t - 0.48f) < dt)
                            SpawnBurst(ParticleKind.Puff, 5, 16, 4);
                    }
                    else
                    {
                        RotationDeg = (float)Math.Sin(ActionTimer * 28f) * 8f * (1f - t);
                    }
                    if (t >= 1f)
                    {
                        Mood = MascotMood.Shy;
                        Action = MascotSpecialAction.None;
                    }
                    break;

                case MascotSpecialAction.Petting:
                    RotationDeg = (float)Math.Sin(ActionTimer * 6f) * 6f;
                    if (rng.NextDouble() < dt * 2.5)
                        SpawnBurst(ParticleKind.Heart, 1, 0, -22);
                    if (t >= 1f) Action = MascotSpecialAction.None;
                    break;

                case MascotSpecialAction.Eating:
                    if (t > 0.35f)
                    {
                        float chomp = (float)Math.Sin(ActionTimer * 18f) * 0.1f;
                        ScaleX = 1f + chomp;
                        ScaleY = 1f - chomp;
                    }
                    if (t >= 1f)
                    {
                        SpawnBurst(ParticleKind.Heart, 5, 0, -14);
                        Mood = MascotMood.Happy;
                        Action = MascotSpecialAction.None;
                    }
                    break;

                case MascotSpecialAction.Wave:
                    ArmWavePhase = ActionTimer * 16f;
                    RotationDeg = (float)Math.Sin(ActionTimer * 8f) * 7f;
                    if (t >= 1f) Action = MascotSpecialAction.None;
                    break;

                case MascotSpecialAction.FallingAsleep:
                    RotationDeg = t * 8f;
                    if (t >= 1f)
                    {
                        Action = MascotSpecialAction.Sleeping;
                        ActionTimer = 0f;
                    }
                    break;

                case MascotSpecialAction.Sleeping:
                    RotationDeg = 6f + (float)Math.Sin(Time * 1.2f) * 3f;
                    if (rng.NextDouble() < dt * 0.9)
                    {
                        Particles.Add(new MascotParticle
                        {
                            Kind = ParticleKind.Zzz,
                            X = 18f,
                            Y = -20f,
                            Vx = 10f,
                            Vy = -18f,
                            Life = 1.8f,
                            MaxLife = 1.8f,
                            Size = 11f,
                            Color = Color.FromArgb(140, 120, 195)
                        });
                    }
                    break;

                case MascotSpecialAction.WakingUp:
                    OffsetY = -(float)Math.Sin(Math.Min(1f, t * 2f) * Math.PI) * 20f;
                    ArmWavePhase = ActionTimer * 16f;
                    if (t >= 1f)
                    {
                        Mood = MascotMood.Happy;
                        Action = MascotSpecialAction.None;
                    }
                    break;

                case MascotSpecialAction.Peeking:
                    OffsetY = 14f * (float)Math.Sin(t * Math.PI);
                    if (t >= 1f) Action = MascotSpecialAction.None;
                    break;
            }
        }

        private void UpdateBlink(float dt)
        {
            if (IsSleeping || Action == MascotSpecialAction.Petting)
            {
                BlinkAmount = 1f;
                return;
            }

            if (blinkProgress >= 0f)
            {
                blinkProgress += dt * 7.5f;
                BlinkAmount = (float)Math.Sin(Math.Min(1f, blinkProgress) * Math.PI);
                if (blinkProgress >= 1f)
                {
                    blinkProgress = -1f;
                    BlinkAmount = 0f;
                    if (doubleBlinkPending)
                    {
                        doubleBlinkPending = false;
                        blinkCooldown = 0.14f;
                    }
                    else
                    {
                        blinkCooldown = 2.2f + (float)rng.NextDouble() * 3.8f;
                    }
                }
            }
            else
            {
                BlinkAmount = Mood == MascotMood.Sleepy ? 0.55f : 0f;
                blinkCooldown -= dt;
                if (blinkCooldown <= 0f)
                {
                    blinkProgress = 0f;
                    doubleBlinkPending = rng.NextDouble() < 0.25;
                }
            }
        }

        private void UpdateEyeTracking(float dt, PointF cursorDelta)
        {
            if (IsSleeping)
            {
                targetLookX = 0f;
                targetLookY = 0.2f;
            }
            else if (Mood == MascotMood.Shy)
            {
                targetLookX = -0.8f;
                targetLookY = 0.35f;
            }
            else
            {
                float dist = (float)Math.Sqrt(cursorDelta.X * cursorDelta.X + cursorDelta.Y * cursorDelta.Y);
                if (IsHovered || dist < 340f)
                {
                    float norm = Math.Max(40f, dist);
                    targetLookX = Math.Clamp(cursorDelta.X / norm, -1f, 1f);
                    targetLookY = Math.Clamp(cursorDelta.Y / norm, -1f, 1f);
                }
                else
                {
                    idleGlanceTimer -= dt;
                    if (idleGlanceTimer <= 0f)
                    {
                        idleGlanceTimer = 1.8f + (float)rng.NextDouble() * 2.5f;
                        targetLookX = (float)(rng.NextDouble() * 1.4 - 0.7);
                        targetLookY = (float)(rng.NextDouble() * 0.8 - 0.4);
                    }
                }
            }

            LookX += (targetLookX - LookX) * Math.Min(1f, dt * 10f);
            LookY += (targetLookY - LookY) * Math.Min(1f, dt * 10f);
        }

        private void UpdateSpontaneous(float dt, bool gameActive)
        {
            // Ambient sparkles
            sparkleTimer -= dt;
            if (sparkleTimer <= 0f && !IsSleeping)
            {
                sparkleTimer = 2.8f + (float)rng.NextDouble() * 3.5f;
                SpawnBurst(ParticleKind.Sparkle, 1, (float)(rng.NextDouble() * 50 - 25), (float)(rng.NextDouble() * 30 - 25));
            }

            if (IsSleeping || IsDragging || gameActive || Action != MascotSpecialAction.None) return;

            idleBehaviorTimer -= dt;
            if (idleBehaviorTimer > 0f) return;

            idleBehaviorTimer = 9f + (float)rng.NextDouble() * 9f;
            int roll = rng.Next(100);

            if (roll < 14)
            {
                TriggerSneeze("achoo!! ...excuse me!");
            }
            else if (roll < 28)
            {
                StartAction(MascotSpecialAction.Wave, 1.6f, MascotMood.Happy);
                OnSpontaneousSpeak?.Invoke("hiii!", MascotMood.Happy);
            }
            else if (roll < 42)
            {
                StartAction(MascotSpecialAction.Dance, 2.4f, MascotMood.Playful);
            }
            else if (roll < 56)
            {
                StartAction(MascotSpecialAction.Peeking, 2.2f, MascotMood.Shy);
                OnSpontaneousSpeak?.Invoke("hehe, you found me.", MascotMood.Shy);
            }
            else if (roll < 72)
            {
                // Distracted by a floating sparkle
                Mood = MascotMood.Curious;
                SpawnBurst(ParticleKind.Sparkle, 3, 28, -24);
                OnSpontaneousSpeak?.Invoke("ooh, shiny pixel~", MascotMood.Curious);
            }
            else if (roll < 86)
            {
                StartAction(MascotSpecialAction.Spin, 0.9f, MascotMood.Playful);
            }
            else
            {
                // Spontaneous speech without click
                OnSpontaneousSpeak?.Invoke("", Mood);
            }
        }

        private void UpdateParticles(float dt)
        {
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                var p = Particles[i];
                p.Life -= dt;
                if (p.Life <= 0f)
                {
                    Particles.RemoveAt(i);
                    continue;
                }

                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;

                if (p.Kind == ParticleKind.Treat)
                {
                    // Curve toward mouth
                    p.Vx *= 0.94f;
                    p.Vy *= 0.94f;
                }
                else if (p.Kind == ParticleKind.GameSparkle)
                {
                    p.Vy = (float)Math.Sin(Time * 4f + i) * 14f;
                }
                else
                {
                    p.Vx *= 0.96f;
                    p.Vy -= 6f * dt;
                }
            }
        }
    }
}