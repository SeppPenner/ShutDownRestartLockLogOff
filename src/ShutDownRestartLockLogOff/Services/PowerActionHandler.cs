// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PowerActionHandler.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A handler that runs a power action and reports a failure instead of letting it escape.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Services;

/// <summary>
/// A handler that runs a power action and reports a failure instead of letting it escape. It exists
/// so that the behaviour behind the four buttons can be tested without ending the session.
/// </summary>
public class PowerActionHandler
{
    /// <summary>
    /// The power service.
    /// </summary>
    private readonly IPowerService powerService;

    /// <summary>
    /// The error reporter.
    /// </summary>
    private readonly IErrorReporter errorReporter;

    /// <summary>
    /// Initializes a new instance of the <see cref="PowerActionHandler"/> class.
    /// </summary>
    /// <param name="powerService">The <see cref="IPowerService"/> that runs the action.</param>
    /// <param name="errorReporter">The <see cref="IErrorReporter"/> that reports a failure.</param>
    public PowerActionHandler(IPowerService powerService, IErrorReporter errorReporter)
    {
        this.powerService = powerService;
        this.errorReporter = errorReporter;
    }

    /// <summary>
    /// Runs the given <see cref="PowerAction"/> and reports a failure to the user.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> to be run.</param>
    public void Handle(PowerAction action)
    {
        try
        {
            this.powerService.Execute(action);
        }
        catch (Exception ex)
        {
            // Every exception is caught on purpose: an unhandled one in a button handler kills the
            // application, and the user would not learn why the machine kept running.
            this.errorReporter.Report(ex);
        }
    }
}
