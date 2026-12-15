using System;
using System.Drawing;

namespace MiniOS.Mascot
{
    public class MascotMiniGameManager
    {
        private readonly Random rng = new();

        public MascotMiniGame ActiveGame { get; private set; } = MascotMiniGame.None;
        public int Score { get; private set; }
        public float TimeRemaining { get; private set; }
        public bool ReactionWindowOpen { get; private set; }
        public bool ShowBoopTarget => ActiveGame == MascotMiniGame.BoopChallenge;

        private float stepTimer;

        public void StartGame(MascotMiniGame game, MascotAnimationEngine anim)
        {
            ActiveGame = game;
            Score = 0;
            ReactionWindowOpen = false;
            stepTimer = 0.4f;
            anim.ResetInactivity();

            switch (game)
            {
                case MascotMiniGame.CatchTheSparkle:
                    TimeRemaining = 15f;
                    anim.Mood = MascotMood.Excited;
                    anim.Say("Catch the sparkles! Click them! ✨", MascotMood.Excited, 3.2f);
                    break;

                case MascotMiniGame.BoopChallenge:
                    TimeRemaining = 12f;
                    anim.Mood = MascotMood.Playful;
                    anim.Say("Boop my pink nose as fast as u can!", MascotMood.Playful, 3.2f);
                    break;

                case MascotMiniGame.FollowCursor:
                    TimeRemaining = 14f;
                    anim.Mood = MascotMood.Happy;
                    anim.Say("Move your cursor! I'll chase you~", MascotMood.Happy, 3.2f);
                    break;

                case MascotMiniGame.HideAndSeek:
                    TimeRemaining = 15f;
                    anim.Mood = MascotMood.Shy;
                    anim.Say("Find me & click me! Peekaboo~", MascotMood.Shy, 3.0f);
                    break;

                case MascotMiniGame.ReactionGame:
                    TimeRemaining = 16f;
                    stepTimer = 1.5f;
                    anim.Mood = MascotMood.Curious;
                    anim.Say("Wait for SURPRISE face, then click!", MascotMood.Curious, 3.2f);
                    break;
            }
        }

        public void StopGame(MascotAnimationEngine anim, bool showScore = true)
        {
            if (ActiveGame == MascotMiniGame.None) return;
            MascotMiniGame finished = ActiveGame;
            ActiveGame = MascotMiniGame.None;
            ReactionWindowOpen = false;

            // Remove leftover clickable game sparkles
            anim.Particles.RemoveAll(p => p.Kind == ParticleKind.GameSparkle);

            if (showScore)
            {
                string msg = finished == MascotMiniGame.FollowCursor
                    ? "whew! that was fun! ♡"
                    : $"Time's up! Score: {Score} ✨";
                anim.TriggerDance(msg);
            }
        }

        public void Update(float dt, MascotAnimationEngine anim, Action<int, int> moveBy, Action teleportToRandomSpot, PointF cursorDelta)
        {
            if (ActiveGame == MascotMiniGame.None) return;

            TimeRemaining -= dt;
            if (TimeRemaining <= 0f)
            {
                StopGame(anim, showScore: true);
                return;
            }

            stepTimer -= dt;

            switch (ActiveGame)
            {
                case MascotMiniGame.CatchTheSparkle:
                    if (stepTimer <= 0f)
                    {
                        stepTimer = 1.15f;
                        double angle = rng.NextDouble() * Math.PI * 2;
                        float dist = 48f + (float)rng.NextDouble() * 34f;
                        anim.Particles.Add(new MascotParticle
                        {
                            Kind = ParticleKind.GameSparkle,
                            X = (float)Math.Cos(angle) * dist,
                            Y = (float)Math.Sin(angle) * dist * 0.75f,
                            Vx = 0,
                            Vy = 0,
                            Life = 3.2f,
                            MaxLife = 3.2f,
                            Size = 11f,
                            Color = Color.FromArgb(255, 225, 115),
                            Clickable = true
                        });
                    }
                    break;

                case MascotMiniGame.FollowCursor:
                    float distToCursor = (float)Math.Sqrt(cursorDelta.X * cursorDelta.X + cursorDelta.Y * cursorDelta.Y);
                    if (distToCursor > 36f)
                    {
                        float speed = Math.Min(7f, distToCursor * 0.08f);
                        int dx = (int)Math.Round(cursorDelta.X / distToCursor * speed);
                        int dy = (int)Math.Round(cursorDelta.Y / distToCursor * speed);
                        moveBy(dx, dy);
                    }
                    if (stepTimer <= 0f)
                    {
                        stepTimer = 0.55f;
                        anim.SpawnBurst(ParticleKind.Sparkle, 1, 0, 12);
                    }
                    break;

                case MascotMiniGame.BoopChallenge:
                    if (stepTimer <= 0f)
                    {
                        stepTimer = 1.6f;
                        moveBy(rng.Next(-55, 56), rng.Next(-35, 36));
                        anim.StartAction(MascotSpecialAction.Hop, 0.45f, MascotMood.Playful);
                    }
                    break;

                case MascotMiniGame.HideAndSeek:
                    if (stepTimer <= 0f)
                    {
                        stepTimer = 3.2f;
                        teleportToRandomSpot();
                        anim.StartAction(MascotSpecialAction.Peeking, 1.8f, MascotMood.Shy);
                        anim.Say("peekaboo~ over here!", MascotMood.Shy, 1.8f);
                    }
                    break;

                case MascotMiniGame.ReactionGame:
                    if (stepTimer <= 0f)
                    {
                        if (!ReactionWindowOpen)
                        {
                            ReactionWindowOpen = true;
                            stepTimer = 1.15f;
                            anim.Mood = MascotMood.Surprised;
                            anim.ApplySquish(0.82f, 1.25f);
                            anim.Say("NOW!! CLICK ME!!", MascotMood.Surprised, 1.1f);
                        }
                        else
                        {
                            ReactionWindowOpen = false;
                            stepTimer = 1.4f + (float)rng.NextDouble() * 1.8f;
                            anim.Mood = MascotMood.Curious;
                            anim.Say("wait for it...", MascotMood.Curious, 1.0f);
                        }
                    }
                    break;
            }
        }

        public bool HandleClick(PointF relToCenter, MascotAnimationEngine anim, Action teleportToRandomSpot)
        {
            if (ActiveGame == MascotMiniGame.None) return false;

            if (ActiveGame == MascotMiniGame.CatchTheSparkle)
            {
                for (int i = anim.Particles.Count - 1; i >= 0; i--)
                {
                    var p = anim.Particles[i];
                    if (p.Kind != ParticleKind.GameSparkle) continue;
                    float dx = relToCenter.X - p.X;
                    float dy = relToCenter.Y - p.Y;
                    if (dx * dx + dy * dy <= 24f * 24f)
                    {
                        anim.Particles.RemoveAt(i);
                        Score++;
                        anim.SpawnBurst(ParticleKind.Heart, 4, p.X, p.Y);
                        anim.ApplySquish(1.18f, 0.85f);
                        anim.Say($"Nice! {Score} ✨", MascotMood.Excited, 1.2f);
                        return true;
                    }
                }
                return false;
            }

            if (ActiveGame == MascotMiniGame.BoopChallenge)
            {
                // Nose area is near center (0, 5)
                if (Math.Abs(relToCenter.X) < 18 && Math.Abs(relToCenter.Y - 4) < 18)
                {
                    Score++;
                    anim.ApplySquish(1.3f, 0.72f);
                    anim.SpawnBurst(ParticleKind.Heart, 4, 0, -10);
                    anim.Say($"BOOP! ({Score})", MascotMood.Happy, 1.2f);
                    return true;
                }
                return false;
            }

            if (ActiveGame == MascotMiniGame.HideAndSeek)
            {
                Score++;
                anim.SpawnBurst(ParticleKind.Sparkle, 6, 0, -10);
                anim.Say($"You found me! ({Score})", MascotMood.Happy, 1.4f);
                teleportToRandomSpot();
                return true;
            }

            if (ActiveGame == MascotMiniGame.ReactionGame)
            {
                if (ReactionWindowOpen)
                {
                    Score++;
                    ReactionWindowOpen = false;
                    stepTimer = 1.5f;
                    anim.SpawnBurst(ParticleKind.Sparkle, 6, 0, -12);
                    anim.Say($"Fast!! Score: {Score}", MascotMood.Excited, 1.3f);
                }
                else
                {
                    anim.Say("Too early! Wait for 😮!", MascotMood.Confused, 1.2f);
                }
                return true;
            }

            return false;
        }
    }
}