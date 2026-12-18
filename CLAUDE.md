# Project rules for Claude

## What this is

ShutDownRestartLockLogOff is a Windows Forms example that shows the four ways to end a Windows
session from C#: shut down, restart, log off and lock. It is an executable, **not** a library and
**not** a NuGet package: no `GeneratePackageOnBuild`, no push script, no installer. Readers copy the
call they need out of `Services/PowerService.cs`.

One solution `src/ShutDownRestartLockLogOff.sln` with exactly two projects:

- `src/ShutDownRestartLockLogOff/ShutDownRestartLockLogOff.csproj`, `OutputType` `WinExe`,
  `UseWindowsForms`, no `StartupObject` because `Program.Main` is the only entry point.
- `src/ShutDownRestartLockLogOff.Tests/ShutDownRestartLockLogOff.Tests.csproj`, MSTest, added in
  version 1.0.8.0.

Layout inside `src/ShutDownRestartLockLogOff`:

- `Program.cs`: `Main` with `[STAThread]`, enables visual styles and runs the form.
- `Main.cs`: the form. Four button handlers, each one line, they only name a `PowerAction`.
- `Main.Designer.cs` and `Main.resx`: designer generated, four buttons at fixed positions.
- `Datatypes/PowerAction.cs`: the enumeration of the four actions.
- `Services/IPowerService.cs` plus `Services/PowerService.cs`: the part that ends the session.
  `Execute` dispatches on the `PowerAction`, `GetShutdownArguments` returns the shutdown.exe command
  line, and the two `DllImport` declarations `LockWorkStation` and `ExitWindowsEx` plus their error
  checks live here.
- `Services/PowerActionHandler.cs`: runs one action and hands a failure to the `IErrorReporter`
  instead of letting it escape into the message loop. It has no interface on purpose, nothing needs
  to replace it, and it is the class the tests drive.
- `Services/IErrorReporter.cs` plus `Services/MessageBoxErrorReporter.cs`: the failure dialog,
  message and stack trace as text, `Error` as caption.
- `GlobalUsings.cs`: all usings of the project.

Layout inside `src/ShutDownRestartLockLogOff.Tests`:

- `PowerActionHandlerTests.cs`: the action reaching the service, the reported failure and the silence
  of a successful action.
- `PowerServiceTests.cs`: the shutdown.exe command lines, the refusal for the two actions without a
  command line equivalent and the guard clause against an undefined enumeration value. **No test may
  call `PowerService.Execute` with a defined `PowerAction`**, it would end the session of the machine
  running the tests. That is the reason for the split between `Execute` and the parts around it.
- `Fakes/FakePowerService.cs` and `Fakes/FakeErrorReporter.cs`: they record instead of acting, one so
  that the session survives, the other so that no message box waits for a click nobody gives.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `README.md` (the only user documentation), `Changelog.md`, `License.txt` (MIT),
`.gitattributes`, `.gitignore` and below `src` the `.editorconfig` plus
`ShutDownRestartLockLogOff.sln.DotSettings`. There is no `Updating.md`, no `HowToUse.md`, no
screenshots and no `.github` folder.

## Build

```powershell
dotnet build src/ShutDownRestartLockLogOff.sln -c Release
```

```powershell
dotnet test src/ShutDownRestartLockLogOff.sln -c Release
```

- Single target framework `net11.0-windows` in both projects, no multi-targeting.
  `RuntimeIdentifiers` is `win-x64` in the executable, but nothing in the repository publishes, so
  the property has no effect on a plain build. The test project needs the same `-windows` framework
  and `UseWindowsForms`, because it references a Windows Forms project.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and cannot be
  reached, the audit step reports `NU1900` (`Error occurred while getting package vulnerability
  data`), which `TreatWarningsAsErrors` turns into a build error. Then build with an explicit
  source: `dotnet build src/ShutDownRestartLockLogOff.sln --source https://api.nuget.org/v3/index.json`.
  The same applies to `dotnet list src/ShutDownRestartLockLogOff.sln package --outdated`, where the
  option does not reach the implicit restore, so query nuget.org directly if it fails. `dotnet test`
  has no `--source` option at all, run it with `--no-restore` after a build that restored.
- Tests are MSTest, in the single test project `src/ShutDownRestartLockLogOff.Tests`, which follows
  the same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 11 tests,
  they need no network, touch no file and leave the machine alone. Never claim a test run happened
  without running it.
- Beyond the tests, a behaviour change is verified by starting the built executable. None of the four
  buttons can be clicked during a check without ending the session, so the form itself is judged by
  the start.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members and the `DllImport`
  declarations included, no exceptions.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the existing
  `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is
  German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). The designer file is the exception,
  see below.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Two mechanisms for four actions.** Shut down and restart start `shutdown.exe`
  (`/s /t 0` and `/r /t 0`), log off and lock call user32 directly. That is not an inconsistency to
  be removed, it is what the example demonstrates: `shutdown.exe` can do the first two without any
  privilege handling, while there is no command line equivalent for locking.
- **`ExitWindowsEx` is called with two zeros.** `EWX_LOGOFF` and `SHTDN_REASON_UNKNOWN` are both
  `0x00000000`, so the two constants in `PowerService` look pointless. They are not, they are the
  only place where the call says what it does.
- **Both user32 calls check their return value.** `ExitWindowsEx` and `LockWorkStation` return
  `BOOL` and both `DllImport` declarations set `SetLastError`, a `false` becomes a `Win32Exception`
  built from `Marshal.GetLastWin32Error()`. Up to version 1.0.7.0 the results were dropped and
  `LockWorkStation` was even declared as `void`, so a refused log off or lock was indistinguishable
  from a button that does nothing. Do not drop the checks again.
- **`PowerActionHandler` catches `Exception`, not a specific type.** A `Win32Exception` from
  `Process.Start` is the expected case, but an unhandled exception in a button handler kills the
  application, and the user would never learn why the machine kept running.
- **`Main.Designer.cs` is generated code.** Roslyn treats `*.Designer.cs` as generated, so the
  analyzer rules of the editorconfig do not apply there. That is why `Dispose` accesses
  `components` without `this.` while every other file qualifies. Do not "fix" the designer file to
  match the rest, the designer would write it back.
- **The solution file is old.** Its header still says `Visual Studio Express 2012 for Windows
  Desktop` and it has neither a `VisualStudioVersion` line nor an `ExtensibilityGlobals` section
  with a `SolutionGuid`. It works, and rewriting it produces a diff without a benefit. The entry of
  the test project was appended in that same old format, on purpose.
- **`Company` is the only assembly metadata that is set.** It carries `Hämmer Electronics` with a
  real umlaut, the same single property the sibling application `OneClickShutdown` uses. The
  project file is UTF-8 **without** BOM, which is what XML assumes by default, so the umlaut is
  the byte pair `C3 A4` in there. Check `FileVersionInfo.CompanyName` of the built executable after
  touching the file, an editor saving it as Windows-1252 would turn the company into `HÃ¤mmer
  Electronics`. `Product` stays the assembly name, `Copyright` and `Authors` are empty, and
  `FileVersion` plus `ProductVersion` come from GitVersion.
- **`Program.cs` configures the application by hand.** `Application.EnableVisualStyles()` and
  `Application.SetCompatibleTextRenderingDefault(false)` instead of the source generated
  `ApplicationConfiguration.Initialize()`. The generated variant would additionally need
  `ApplicationHighDpiMode` and friends in the project file, the manual calls are equivalent for
  this form.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build and a Snyk
  report that are configured outside of this repository. There is no pipeline file here.
- **`src/ShutDownRestartLockLogOff.sln.DotSettings`** is tracked and holds nothing but a ReSharper
  user dictionary with the single word `H_00E4mmer`. Leave it alone.
- **`Main.resx`** is the unmodified designer boilerplate, it contains no resource entries. The form
  has no icon.
- **`.gitignore` ignores `*.exe` and `[Bb]in`.** Nothing built is tracked in this repository, so
  there is no `git add -f` anywhere in the release process.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-17)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.7`, `1.0.6`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
