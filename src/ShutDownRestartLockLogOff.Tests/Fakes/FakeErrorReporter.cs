// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FakeErrorReporter.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   An <see cref="IErrorReporter" /> that records the exceptions instead of showing a message box.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Tests.Fakes;

/// <inheritdoc cref="IErrorReporter"/>
/// <summary>
/// An <see cref="IErrorReporter"/> that records the exceptions instead of showing a message box. A
/// message box would wait for a click that never comes in a test run.
/// </summary>
/// <seealso cref="IErrorReporter"/>
public class FakeErrorReporter : IErrorReporter
{
    /// <summary>
    /// Gets the exceptions passed to <see cref="Report"/>, in the order they arrived.
    /// </summary>
    public List<Exception> ReportedExceptions { get; } = [];

    /// <inheritdoc cref="IErrorReporter"/>
    /// <summary>
    /// Records the given <see cref="Exception"/>.
    /// </summary>
    /// <param name="exception">The <see cref="Exception"/> to be recorded.</param>
    /// <seealso cref="IErrorReporter"/>
    public void Report(Exception exception)
    {
        this.ReportedExceptions.Add(exception);
    }
}
