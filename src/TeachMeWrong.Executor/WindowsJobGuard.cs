using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TeachMeWrong.Executor;

/// <summary>
/// Windows job object used by the opt-in local runner. It caps memory and breaks child processes
/// when a run ends. Docker remains the isolated production mode because a job cannot block network access.
/// </summary>
public sealed class WindowsJobGuard : IDisposable
{
    private const int JobObjectExtendedLimitInformation = 9;
    private const uint JobObjectLimitActiveProcess = 0x0008;
    private const uint JobObjectLimitProcessMemory = 0x0100;
    private const uint JobObjectLimitJobMemory = 0x0200;
    private const uint JobObjectLimitDieOnUnhandledException = 0x0400;

    private IntPtr _handle;

    private WindowsJobGuard(IntPtr handle)
    {
        _handle = handle;
    }

    public static IDisposable? TryAttach(Process process, int memoryMb, int maxProcesses)
    {
        if (!OperatingSystem.IsWindows()) return null;

        var handle = CreateJobObject(IntPtr.Zero, null);
        if (handle == IntPtr.Zero) return null;

        var guard = new WindowsJobGuard(handle);
        var info = new JOBOBJECT_EXTENDED_LIMIT_INFORMATION
        {
            BasicLimitInformation = new JOBOBJECT_BASIC_LIMIT_INFORMATION
            {
                LimitFlags = JobObjectLimitActiveProcess |
                             JobObjectLimitProcessMemory |
                             JobObjectLimitJobMemory |
                             JobObjectLimitDieOnUnhandledException,
                ActiveProcessLimit = (uint)Math.Max(1, maxProcesses),
            },
            ProcessMemoryLimit = new UIntPtr((uint)memoryMb * 1024UL * 1024UL),
            JobMemoryLimit = new UIntPtr((uint)memoryMb * 1024UL * 1024UL),
        };

        var size = Marshal.SizeOf(info);
        var pointer = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(info, pointer, false);
            if (!SetInformationJobObject(handle, JobObjectExtendedLimitInformation, pointer, (uint)size) ||
                !AssignProcessToJobObject(handle, process.Handle))
            {
                guard.Dispose();
                return null;
            }
        }
        catch
        {
            guard.Dispose();
            return null;
        }
        finally
        {
            Marshal.FreeHGlobal(pointer);
        }

        return guard;
    }

    public void Dispose()
    {
        var handle = Interlocked.Exchange(ref _handle, IntPtr.Zero);
        if (handle == IntPtr.Zero) return;

        TerminateJobObject(handle, 1);
        CloseHandle(handle);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct JOBOBJECT_BASIC_LIMIT_INFORMATION
    {
        public long PerProcessUserTimeLimit;
        public long PerJobUserTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSetSize;
        public UIntPtr MaximumWorkingSetSize;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass;
        public uint SchedulingClass;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct IO_COUNTERS
    {
        public ulong ReadOperationCount;
        public ulong WriteOperationCount;
        public ulong OtherOperationCount;
        public ulong ReadTransferCount;
        public ulong WriteTransferCount;
        public ulong OtherTransferCount;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
    {
        public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;
        public IO_COUNTERS IoInfo;
        public UIntPtr ProcessMemoryLimit;
        public UIntPtr JobMemoryLimit;
        public UIntPtr PeakProcessMemoryUsed;
        public UIntPtr PeakJobMemoryUsed;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr CreateJobObject(IntPtr jobAttributes, string? name);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetInformationJobObject(
        IntPtr job,
        int infoClass,
        IntPtr jobObjectInfo,
        uint jobObjectInfoLength);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool TerminateJobObject(IntPtr job, uint exitCode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);
}
