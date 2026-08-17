// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IErrorReporter.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A service to tell the user about a failed action.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Services;

/// <summary>
/// A service to tell the user about a failed action.
/// </summary>
public interface IErrorReporter
{
    /// <summary>
    /// Reports the given <see cref="Exception"/> to the user.
    /// </summary>
    /// <param name="exception">The <see cref="Exception"/> to be reported.</param>
    void Report(Exception exception);
}
