// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FakePowerService.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   An <see cref="IPowerService" /> that records the actions instead of running them.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Tests.Fakes;

/// <inheritdoc cref="IPowerService"/>
/// <summary>
/// An <see cref="IPowerService"/> that records the actions instead of running them. Without it every
/// test of the calling code would end the session of the machine running the tests.
/// </summary>
/// <seealso cref="IPowerService"/>
public class FakePowerService : IPowerService
{
    /// <summary>
    /// Gets the actions passed to <see cref="Execute"/>, in the order they arrived.
    /// </summary>
    public List<PowerAction> ExecutedActions { get; } = [];

    /// <summary>
    /// Gets or sets the <see cref="Exception"/> thrown by <see cref="Execute"/>, if any.
    /// </summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <inheritdoc cref="IPowerService"/>
    /// <summary>
    /// Records the given <see cref="PowerAction"/> and throws <see cref="ExceptionToThrow"/> if one is set.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> to be recorded.</param>
    /// <seealso cref="IPowerService"/>
    public void Execute(PowerAction action)
    {
        this.ExecutedActions.Add(action);

        if (this.ExceptionToThrow is not null)
        {
            throw this.ExceptionToThrow;
        }
    }
}
