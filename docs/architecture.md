# Architecture

VaultDefender uses a layered defensive model.

```text
C# GUI -> Windows Service -> Optional Minifilter Driver -> NTFS
```

## VaultDefender.App

The user-facing control panel. It should run as Administrator and manage vault paths, trusted processes, and logs.

## VaultDefender.Service

A Windows Service running as LocalSystem. It loads rules, validates trusted processes, monitors vault activity, and communicates with the optional kernel driver.

## VaultDefender.Driver

A Windows File System Minifilter Driver design placeholder. The driver is intended to block write, delete, rename, and overwrite operations inside protected folders.
