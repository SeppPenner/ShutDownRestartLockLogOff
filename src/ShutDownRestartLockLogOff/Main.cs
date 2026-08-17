// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Main.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The main form.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff;

/// <summary>
/// The main form.
/// </summary>
public partial class Main : Form
{
    /// <summary>
    /// The handler that runs the power actions.
    /// </summary>
    private readonly PowerActionHandler powerActionHandler = new(new PowerService(), new MessageBoxErrorReporter());

    /// <summary>
    /// Initializes a new instance of the <see cref="Main"/> class.
    /// </summary>
    public Main()
    {
        this.InitializeComponent();
    }

    /// <summary>
    /// Handles the shutdown button click.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void ShutdownButtonClick(object sender, EventArgs e)
    {
        this.powerActionHandler.Handle(PowerAction.ShutDown);
    }

    /// <summary>
    /// Handles the restart button click.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void RestartButtonClick(object sender, EventArgs e)
    {
        this.powerActionHandler.Handle(PowerAction.Restart);
    }

    /// <summary>
    /// Handles the log off button click.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void LogOffButtonClick(object sender, EventArgs e)
    {
        this.powerActionHandler.Handle(PowerAction.LogOff);
    }

    /// <summary>
    /// Handles the lock button click.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void LockButtonClick(object sender, EventArgs e)
    {
        this.powerActionHandler.Handle(PowerAction.Lock);
    }
}
