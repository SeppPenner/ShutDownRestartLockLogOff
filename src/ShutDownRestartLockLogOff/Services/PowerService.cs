// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PowerService.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A service to end the Windows session.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Services;

/// <inheritdoc cref="IPowerService"/>
/// <summary>
/// A service to end the Windows session. Shut down and restart are handed to shutdown.exe, log off
/// and lock are user32 calls because there is no command line equivalent for locking.
/// </summary>
/// <seealso cref="IPowerService"/>
public class PowerService : IPowerService
{
    /// <summary>
    /// The EWX_LOGOFF flag of ExitWindowsEx, it logs the current user off.
    /// </summary>
    private const uint ExitWindowsLogOff = 0x00000000;

    /// <summary>
    /// The SHTDN_REASON_UNKNOWN reason code of ExitWindowsEx, it is the reason written to the event log.
    /// </summary>
    private const uint ShutdownReasonUnknown = 0x00000000;

    /// <summary>
    /// The file name of the command line tool used for shutting down and restarting.
    /// </summary>
    private const string ShutdownFileName = "shutdown";

    /// <summary>
    /// Gets the shutdown.exe command line of the given <see cref="PowerAction"/>.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> to get the command line for.</param>
    /// <returns>The arguments passed to shutdown.exe.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the action is not run by shutdown.exe.</exception>
    public static string GetShutdownArguments(PowerAction action)
    {
        return action switch
        {
            PowerAction.ShutDown => "/s /t 0",
            PowerAction.Restart => "/r /t 0",
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "The action is not run by shutdown.exe.")
        };
    }

    /// <inheritdoc cref="IPowerService"/>
    /// <summary>
    /// Runs the given <see cref="PowerAction"/>.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> to be run.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the action is not a defined <see cref="PowerAction"/>.</exception>
    /// <exception cref="Win32Exception">Thrown if Windows refuses the action.</exception>
    /// <seealso cref="IPowerService"/>
    public void Execute(PowerAction action)
    {
        switch (action)
        {
            case PowerAction.ShutDown:
            case PowerAction.Restart:
                RunShutdownTool(GetShutdownArguments(action));
                break;
            case PowerAction.LogOff:
                LogOff();
                break;
            case PowerAction.Lock:
                Lock();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(action), action, "The action is not a defined PowerAction.");
        }
    }

    /// <summary>
    /// Locks the work station.
    /// </summary>
    /// <returns>A <see cref="bool"/> value indicating whether the work station was locked or not.</returns>
    [DllImport("user32", SetLastError = true)]
    private static extern bool LockWorkStation();

    /// <summary>
    /// Ends the Windows session in the way given by the flags.
    /// </summary>
    /// <param name="uFlags">The flags.</param>
    /// <param name="dwReason">The reason.</param>
    /// <returns>A <see cref="bool"/> value indicating whether the exit process worked or not.</returns>
    [DllImport("user32", SetLastError = true)]
    private static extern bool ExitWindowsEx(uint uFlags, uint dwReason);

    /// <summary>
    /// Starts shutdown.exe with the given arguments.
    /// </summary>
    /// <param name="arguments">The arguments passed to shutdown.exe.</param>
    /// <exception cref="Win32Exception">Thrown if shutdown.exe cannot be started.</exception>
    private static void RunShutdownTool(string arguments)
    {
        using var process = Process.Start(ShutdownFileName, arguments);
    }

    /// <summary>
    /// Logs the current user off.
    /// </summary>
    /// <exception cref="Win32Exception">Thrown if Windows refuses to log the user off.</exception>
    private static void LogOff()
    {
        if (!ExitWindowsEx(ExitWindowsLogOff, ShutdownReasonUnknown))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }

    /// <summary>
    /// Locks the work station.
    /// </summary>
    /// <exception cref="Win32Exception">Thrown if Windows refuses to lock the work station.</exception>
    private static void Lock()
    {
        if (!LockWorkStation())
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }
}
