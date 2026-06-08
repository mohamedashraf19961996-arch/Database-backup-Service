# Database Backup Service

A Windows Service built with C# and .NET Framework for automatically creating scheduled SQL Server database backups.

The service runs in the background, connects to a configured SQL Server database, creates `.bak` backup files at a defined interval, and writes service activity logs to a local log file.

## Features

* Runs as a Windows Service
* Supports console mode for debugging
* Performs scheduled SQL Server database backups
* Configurable backup interval
* Configurable backup folder
* Configurable log folder
* Creates missing backup and log directories automatically
* Writes backup status and errors to a log file

## Technologies Used

* C#
* .NET Framework 4.7.2
* Windows Services
* SQL Server
* ADO.NET
* App.config configuration

## Project Structure

```text
Database Backup Service/
├── App.config
├── Program.cs
├── Service1.cs
├── Service1.Designer.cs
├── Installer1.cs
├── Installer1.Designer.cs
└── Database Backup Service.csproj
```

## Configuration

The service reads its settings from `App.config`.

Example:

```xml
<appSettings>
  <add key="ConnectingString" value="Server=.;Database=Employees;User=sa;Password=your_password"/>
  <add key="LogFolder" value="C:\ServiceLogs"/>
  <add key="BakeUpFolder" value="D:\BackupFolder"/>
  <add key="BakeUpIntervalInMinutes" value="5"/>
</appSettings>
```

### Configuration Keys

| Key                       | Description                                  |
| ------------------------- | -------------------------------------------- |
| `ConnectingString`        | SQL Server connection string                 |
| `LogFolder`               | Folder where service logs are stored         |
| `BakeUpFolder`            | Folder where database backup files are saved |
| `BakeUpIntervalInMinutes` | Backup interval in minutes                   |

> Note: In future versions, `BakeUpFolder` and `BakeUpIntervalInMinutes` should be renamed to `BackupFolder` and `BackupIntervalInMinutes` for cleaner naming.

## How It Works

1. The service starts automatically with Windows.
2. It reads the database connection string and backup settings from `App.config`.
3. It creates the backup and log folders if they do not exist.
4. A timer runs the backup process based on the configured interval.
5. The service executes a SQL Server `BACKUP DATABASE` command.
6. A `.bak` file is created in the backup folder.
7. Success or error messages are written to the log file.

## Running in Console Mode

The project supports console execution for debugging.

When the application is started manually, it runs in console mode instead of Windows Service mode.

This makes it easier to test the backup process before installing the service.

## Installing the Windows Service

Build the project in Release mode, then install it using Developer Command Prompt as Administrator:

```bash
InstallUtil "Database Backup Service.exe"
```

Start the service:

```bash
net start Service1
```

Stop the service:

```bash
net stop Service1
```

Uninstall the service:

```bash
InstallUtil /u "Database Backup Service.exe"
```

## Important Notes

* SQL Server must be installed and running.
* The configured SQL Server user must have permission to back up the database.
* The backup folder must be accessible by the Windows Service account.
* Do not commit real database passwords to GitHub.
* Use a sample connection string in public repositories.

## Recommended Improvements

* Add `.gitignore` to exclude `bin/`, `obj/`, and `.vs/`
* Move sensitive credentials outside `App.config`
* Rename `BakeUp` to `Backup`
* Add backup retention policy to delete old backups
* Add Windows Event Viewer logging
* Add email or notification support when backup fails
* Add unit tests for configuration validation
* Improve service name from `Service1` to a production-ready name such as `DatabaseBackupService`

## Author

Mohamed Ashraf

## License

This project is available for learning and portfolio purposes.
