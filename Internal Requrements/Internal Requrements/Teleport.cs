using System;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace AotForms
{
    internal static class Teleport
    {
        private static bool _running;
        private static DateTime _lastTeleport = DateTime.MinValue;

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
                        if (!Config.TeleportAnywhere && !Config.Tele && !Config.directteleport)
                        {
                            await Task.Delay(10, token);
                            continue;
                        }

                        if (Core.LocalPlayer == 0 || !Core.HaveMatrix)
                        {
                            await Task.Delay(10, token);
                            continue;
                        }

                        if (DateTime.Now - _lastTeleport < TimeSpan.FromMilliseconds(100))
                        {
                            await Task.Delay(5, token);
                            continue;
                        }

                        Vector3 targetPos = GetTeleportTarget();
                        if (targetPos == Vector3.Zero) continue;

                        InternalMemory.Write(Core.LocalPlayer + Offsets.LocalPlayerPosition, targetPos);
                        _lastTeleport = DateTime.Now;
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

        private static Vector3 GetTeleportTarget()
        {
            Entity closest = Core.GetClosestEnemy();
            if (closest != null && closest.Address != 0)
                return closest.Head;

            return Vector3.Zero;
        }
    }
}
