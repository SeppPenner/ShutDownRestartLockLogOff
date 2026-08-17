// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PowerServiceTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="PowerService" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Tests;

/// <summary>
/// A class to test the <see cref="PowerService"/> class. Only the parts that do not touch the session
/// are covered: no test may call <see cref="PowerService.Execute"/> with a defined
/// <see cref="PowerAction"/>, that would shut down, restart, log off or lock the machine running the
/// test. The command line and the guard clause are what is left, and they are what a reader copies.
/// </summary>
[TestClass]
public class PowerServiceTests
{
    /// <summary>
    /// Checks whether the actions handed to shutdown.exe keep their command line. `/t 0` is the part
    /// that skips the one minute delay of the tool.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> to get the command line for.</param>
    /// <param name="expectedArguments">The expected arguments of shutdown.exe.</param>
    [TestMethod]
    [DataRow(PowerAction.ShutDown, "/s /t 0")]
    [DataRow(PowerAction.Restart, "/r /t 0")]
    public void GetShutdownArgumentsReturnsTheCommandLineOfTheAction(PowerAction action, string expectedArguments)
    {
        Assert.AreEqual(expectedArguments, PowerService.GetShutdownArguments(action));
    }

    /// <summary>
    /// Checks whether the two actions without a command line equivalent are refused instead of being
    /// answered with the command line of another action.
    /// </summary>
    /// <param name="action">The <see cref="PowerAction"/> that shutdown.exe cannot run.</param>
    [TestMethod]
    [DataRow(PowerAction.LogOff)]
    [DataRow(PowerAction.Lock)]
    public void GetShutdownArgumentsThrowsForAnActionThatShutdownExeCannotRun(PowerAction action)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PowerService.GetShutdownArguments(action));
    }

    /// <summary>
    /// Checks whether an undefined enumeration value is refused by the guard clause of the switch. The
    /// value is cast on purpose, a caller can pass any number an <see cref="int"/> holds.
    /// </summary>
    [TestMethod]
    public void ExecuteThrowsForAnUndefinedAction()
    {
        var powerService = new PowerService();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => powerService.Execute((PowerAction)42));
    }
}
