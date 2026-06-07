# Driver Design

The safe advanced version should use a Windows File System Minifilter Driver.

## Target operations

- IRP_MJ_CREATE
- IRP_MJ_WRITE
- IRP_MJ_SET_INFORMATION

## Defensive behavior

When a process touches a protected vault path:

1. Identify process ID.
2. Resolve process image path in service layer when possible.
3. Match process against trusted-process rules.
4. Allow read operations.
5. Block write/delete/rename/overwrite unless trusted.
6. Report events to the Windows Service.

## No unsafe kernel behavior

This project intentionally avoids raw memory patching, arbitrary pointer adjustment, stack manipulation, firmware hooks, and stealth persistence.
