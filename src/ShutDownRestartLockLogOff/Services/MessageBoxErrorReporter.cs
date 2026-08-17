// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MessageBoxErrorReporter.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A service to tell the user about a failed action in a message box.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ShutDownRestartLockLogOff.Services;

/// <inheritdoc cref="IErrorReporter"/>
/// <summary>
/// A service to tell the user about a failed action in a message box.
/// </summary>
/// <seealso cref="IErrorReporter"/>
public class MessageBoxErrorReporter : IErrorReporter
{
    /// <summary>
    /// The caption of the message box.
    /// </summary>
    private const string Caption = "Error";

    /// <inheritdoc cref="IErrorReporter"/>
    /// <summary>
    /// Reports the given <see cref="Exception"/> to the user.
    /// </summary>
    /// <param name="exception">The <see cref="Exception"/> to be reported.</param>
    /// <seealso cref="IErrorReporter"/>
    public void Report(Exception exception)
    {
        var text = $"{exception.Message}{Environment.NewLine}{Environment.NewLine}{exception.StackTrace}";
        MessageBox.Show(text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
