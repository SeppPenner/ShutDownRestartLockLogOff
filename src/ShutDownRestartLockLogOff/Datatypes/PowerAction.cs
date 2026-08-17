// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PowerAction.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   An enumeration of the ways to end a Windows session.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Datatypes;

/// <summary>
/// An enumeration of the ways to end a Windows session.
/// </summary>
public enum PowerAction
{
    /// <summary>
    /// Shuts the computer down.
    /// </summary>
    ShutDown,

    /// <summary>
    /// Restarts the computer.
    /// </summary>
    Restart,

    /// <summary>
    /// Logs the current user off.
    /// </summary>
    LogOff,

    /// <summary>
    /// Locks the work station.
    /// </summary>
    Lock
}
