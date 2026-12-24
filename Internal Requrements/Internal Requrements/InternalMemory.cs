using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Text;

namespace AotForms
{
    internal static class InternalMemory
    {
        [DllImport("AotBst.dll")]
        static extern nint CPU(nint pVM, uint cpuId);

        [DllImport("AotBst.dll")]
        static extern int InternalRead(nint pVM, ulong address, nint buffer, uint size);

        [DllImport("AotBst.dll")]
        static extern int Cast(nint pVCpu, ulong address, out ulong physAddress);

        [DllImport("AotBst.dll")]
        static extern int InternalWrite(nint pVM, ulong address, nint buffer, uint size);

        static nint pVMAddr;
        static nint cpuAddr;
        internal static readonly ConcurrentDictionary<ulong, ulong> Cache = new();

        internal static void Initialize(nint pVM)
        {
            pVMAddr = pVM;
            if (pVMAddr != nint.Zero)
            {
                try
                {
                    cpuAddr = CPU(pVM, 0);
                }
                catch
                {
                    cpuAddr = nint.Zero;
                }
            }
            Cache.Clear();
        }

        internal static bool Convert(ulong address, out ulong phys)
        {
            phys = 0;
            if (address == 0 || pVMAddr == nint.Zero)
                return false;

            if (Cache.TryGetValue(address, out var cachedPhys))
            {
                phys = cachedPhys;
                return true;
            }

            try
            {
                if (cpuAddr == nint.Zero)
                {
                    cpuAddr = CPU(pVMAddr, 0);
                    if (cpuAddr == nint.Zero) return false;
                }

                var status = Cast(cpuAddr, address, out phys);

                if (status == 0 && phys != 0 && !Config.NoCache)
                {
                    Cache[address] = phys;
                    return true;
                }
            }
            catch
            {
                return false;
            }

            return false;
        }

        internal static unsafe bool Read<T>(ulong address, out T data) where T : struct
        {
            data = default;
            if (address == 0 || pVMAddr == nint.Zero)
                return false;

            try
            {
                var result = Convert(address, out address);
                if (!result || address == 0)
                    return false;

                T buffer = default;
                var bufferReference = __makeref(buffer);
                var size = (uint)Marshal.SizeOf<T>();

                var status = InternalRead(pVMAddr, address, *(nint*)&bufferReference, size);
                data = buffer;
                return status == 0;
            }
            catch
            {
                data = default;
                return false;
            }
        }

        internal static unsafe bool ReadArray<T>(ulong address, ref T[] array) where T : struct
        {
            if (address == 0 || array == null || array.Length == 0 || pVMAddr == nint.Zero)
                return false;

            try
            {
                var result = Convert(address, out address);
                if (!result || address == 0)
                    return false;

                var size = (uint)((ulong)Marshal.SizeOf(array[0]) * (ulong)array.Length);
                var typedReference = __makeref(array[0]);

                var status = InternalRead(pVMAddr, address, *(nint*)&typedReference, size);
                return status == 0;
            }
            catch
            {
                return false;
            }
        }

        internal static string ReadString(ulong address, int size, bool unicode = true)
        {
            if (address == 0 || size <= 0) return "";

            try
            {
                var stringBytes = new byte[size];
                var read = ReadArray(address, ref stringBytes);
                if (!read) return "";

                var readString = unicode ? Encoding.Unicode.GetString(stringBytes) : Encoding.Default.GetString(stringBytes);
                if (readString.Contains('\0'))
                    readString = readString.Substring(0, readString.IndexOf('\0'));

                return readString;
            }
            catch
            {
                return "";
            }
        }

        internal static unsafe void Write<T>(ulong address, T value) where T : struct
        {
            if (address == 0 || pVMAddr == nint.Zero)
                return;

            try
            {
                var result = Convert(address, out address);
                if (!result || address == 0)
                    return;

                var size = (uint)Marshal.SizeOf<T>();
                var bufferReference = __makeref(value);

                InternalWrite(pVMAddr, address, *(nint*)&bufferReference, size);
            }
            catch
            {
            }
        }

        internal static void ClearCache()
        {
            try
            {
                Cache.Clear();
            }
            catch
            {
            }
        }
    }
}
