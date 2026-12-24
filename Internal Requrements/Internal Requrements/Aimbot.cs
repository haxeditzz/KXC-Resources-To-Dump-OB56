using System;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace AotForms
{
    internal static class Aimbot
    {
        private static readonly Vector2 Zero = Vector2.Zero;
        private static bool _running;

        internal static void Start(CancellationToken token)
        {
            if (_running) return;
            _running = true;

            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        if (!Config.AimBot || Core.LocalPlayer == 0 || !Core.HaveMatrix)
                        {
                            await Task.Delay(5, token);
                            continue;
                        }

                        if (!WinAPI.GetAsyncKeyState(Config.AimbotKey).HasFlag((short)0x8000))
                        {
                            await Task.Delay(5, token);
                            continue;
                        }

                        Entity target = SelectTarget();
                        if (target == null) continue;

                        Vector2 aimPoint = CalculateAimPoint(target);
                        if (aimPoint == Zero) continue;

                        ApplyAim(aimPoint);
                    }
                    catch
                    {
                        await Task.Delay(25, token);
                    }
                }
            }, token);
        }

        internal static void Stop()
        {
            _running = false;
        }

        private static Entity SelectTarget()
        {
            Entity best = null;
            float bestScore = float.MaxValue;
            Vector2 screenCenter = new Vector2(Core.Width / 2f, Core.Height / 2f);

            foreach (var entity in Core.GetEntitySnapshot())
            {
                if (entity == null || entity.IsDead || !entity.IsKnown || entity.IsTeam == Bool3.True) continue;

                float dist = Vector3.Distance(Core.LocalMainCamera, entity.Head);
                if (dist > Config.AimBotMaxDistance) continue;

                Vector2 headScreen = W2S.WorldToScreen(Core.CameraMatrix, entity.Head, Core.Width, Core.Height);
                if (headScreen.X < 1 || headScreen.Y < 1) continue;

                float score;
                switch (Config.CurrentTargetingMode)
                {
                    case Config.TargetingModes.ClosestToCrosshair:
                        score = Vector2.Distance(screenCenter, headScreen);
                        break;
                    case Config.TargetingModes.ClosestToPlayer:
                    case Config.TargetingModes.Target360:
                        score = dist;
                        break;
                    case Config.TargetingModes.LowestHealth:
                        score = entity.Health;
                        break;
                    default:
                        score = dist;
                        break;
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    best = entity;
                }
            }

            return best;
        }

        private static Vector2 CalculateAimPoint(Entity target)
        {
            Vector3 aimPos = target.Head;

            if (Config.PredictionEnabled)
            {
                aimPos = PredictPosition(target);
            }

            Vector2 screen = W2S.WorldToScreen(Core.CameraMatrix, aimPos, Core.Width, Core.Height);
            if (screen.X < 1 || screen.Y < 1) return Zero;

            Vector2 center = new Vector2(Core.Width / 2f, Core.Height / 2f);
            Vector2 delta = screen - center;

            float fov = Config.AimFov;
            if (delta.Length() > fov) return Zero;

            return delta;
        }

        private static Vector3 PredictPosition(Entity target)
        {
            Vector3 velocity = Vector3.Zero;
            Vector3 head = target.Head;

            if (InternalMemory.Read<Vector3>(target.Address + Offsets.Velocity, out velocity))
            {
                head += velocity * Config.PredictionFactor;
            }

            return head;
        }

        private static void ApplyAim(Vector2 delta)
        {
            float smooth = Math.Clamp(Config.AimSmoothing, 0.001f, 1f);
            Vector2 smoothed = delta * smooth;

            float yaw = MathF.Atan2(smoothed.Y, smoothed.X);
            float pitch = -MathF.Asin(Math.Clamp(smoothed.Y / Math.Max(smoothed.Length(), 1f), -1f, 1f));

            Vector2 angles = new Vector2(pitch, yaw);

            InternalMemory.Write(Core.LocalPlayer + Offsets.AimAngles, angles);
        }
    }
}
