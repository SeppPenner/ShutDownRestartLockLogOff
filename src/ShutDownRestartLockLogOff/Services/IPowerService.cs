// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IPowerService.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A service to end the Windows session.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Services;

/// <summary>
/// A service to end the Windows session.
/// </summary>
public interface IPowerService
{
    /// <summary>
    /// Runs the given <see cref="PowerAction"/>.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> to be run.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the action is not a defined <see cref="PowerAction"/>.</exception>
    /// <exception cref="Win32Exception">Thrown if Windows refuses the action.</exception>
    void Execute(PowerAction action);
}
