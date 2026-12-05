# DF_Manager

DF_Manager is a Windows desktop application I developed to help HR teams manage ZKTeco fingerprint terminals and turn attendance logs into daily reports.

## What it does

- Manages employee accounts and transfers fingerprint templates between compatible terminals.
- Reads attendance logs from the terminal and organizes them into daily reports.
- Exports attendance reports to Excel and employee check-in records to DAT.

I built the application with C# and Windows Forms. It connects to terminals through the ZKTeco SDK and can use an existing SQL Server database to look up employee names.

## Build and run

1. On Windows, install Visual Studio with the .NET desktop development workload and the .NET Framework 4.7.2 targeting pack.
2. Install and register the 32-bit ZKTeco SDK (`zkemkeeper`). The project targets x86.
3. Open `DF_Manager.sln`, restore the NuGet packages, and build the Release configuration. The executable is written to `bin/Release`.
4. Run `DF_Manager.exe`, activate the application with a valid license, and configure the terminal connection in Settings. SQL Server is optional.

**Developer** · Osamah Alsamawi
