using System;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace AotForms
{
    internal static class AimKill
    {
        private static readonly Vector2 Zero = Vector2.Zero;
        private static bool _running;
        private static DateTime _lastShot = DateTime.MinValue;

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

                        Entity target = Core.GetClosestEnemy();
                        if (target == null || target.Address == 0) continue;

                        Vector2 headScreen = W2S.WorldToScreen(Core.CameraMatrix, target.Head, Core.Width, Core.Height);
                        if (headScreen.X < 1 || headScreen.Y < 1) continue;

                        float dist = Vector3.Distance(Core.LocalMainCamera, target.Head);
                        if (dist > Config.AimBotMaxDistance) continue;

                        Vector2 center = new Vector2(Core.Width / 2f, Core.Height / 2f);
                        if (Vector2.Distance(center, headScreen) > Config.AimFov) continue;

                        if (DateTime.Now - _lastShot < TimeSpan.FromMilliseconds(Config.PullTickMs))
                        {
                            await Task.Delay(1, token);
                            continue;
                        }

                        InternalMemory.Write<bool>(target.Address + Offsets.Player_IsDead, true);
                        _lastShot = DateTime.Now;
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
    }
}
