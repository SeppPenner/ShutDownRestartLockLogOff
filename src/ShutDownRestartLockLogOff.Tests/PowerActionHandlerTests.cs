// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PowerActionHandlerTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="PowerActionHandler" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Tests;

/// <summary>
/// A class to test the <see cref="PowerActionHandler"/> class.
/// </summary>
[TestClass]
public class PowerActionHandlerTests
{
    /// <summary>
    /// The power service the handler under test runs the actions on.
    /// </summary>
    private readonly FakePowerService powerService = new();

    /// <summary>
    /// The error reporter the handler under test reports failures to.
    /// </summary>
    private readonly FakeErrorReporter errorReporter = new();

    /// <summary>
    /// The handler under test.
    /// </summary>
    private readonly PowerActionHandler powerActionHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="PowerActionHandlerTests"/> class.
    /// </summary>
    public PowerActionHandlerTests()
    {
        this.powerActionHandler = new PowerActionHandler(this.powerService, this.errorReporter);
    }

    /// <summary>
    /// Checks whether the action of the clicked button reaches the power service unchanged. This is the
    /// wiring the form relies on, its four handlers do nothing but name one of these actions.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> to be handled.</param>
    [TestMethod]
    [DataRow(PowerAction.ShutDown)]
    [DataRow(PowerAction.Restart)]
    [DataRow(PowerAction.LogOff)]
    [DataRow(PowerAction.Lock)]
    public void HandlePassesTheActionToThePowerService(PowerAction action)
    {
        this.powerActionHandler.Handle(action);

        Assert.AreEqual(1, this.powerService.ExecutedActions.Count);
        Assert.AreEqual(action, this.powerService.ExecutedActions[0]);
        Assert.AreEqual(0, this.errorReporter.ReportedExceptions.Count);
    }

    /// <summary>
    /// Checks whether a refused action is reported instead of leaving the handler. An exception escaping
    /// a button handler ends the application, which is what happened up to version 1.0.7.0.
    /// </summary>
    [TestMethod]
    public void HandleReportsAnExceptionThrownByThePowerService()
    {
        // ERROR_ACCESS_DENIED, the code Windows returns for a refused log off.
        var exception = new Win32Exception(5);
        this.powerService.ExceptionToThrow = exception;

        this.powerActionHandler.Handle(PowerAction.LogOff);

        Assert.AreEqual(1, this.errorReporter.ReportedExceptions.Count);
        Assert.AreSame(exception, this.errorReporter.ReportedExceptions[0]);
    }

    /// <summary>
    /// Checks whether a successful action stays silent, so that no dialog appears in front of a machine
    /// that is shutting down.
    /// </summary>
    [TestMethod]
    public void HandleReportsNothingIfThePowerServiceSucceeds()
    {
        this.powerActionHandler.Handle(PowerAction.ShutDown);

        Assert.AreEqual(0, this.errorReporter.ReportedExceptions.Count);
    }
}
