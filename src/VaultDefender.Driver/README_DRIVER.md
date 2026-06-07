# VaultDefender.Driver

This folder is a safe placeholder for a future Windows File System Minifilter Driver.

## Intended defensive features

- Block writes in protected folders
- Block deletes in protected folders
- Block renames in protected folders
- Allow trusted processes based on service-managed rules
- Report security events to VaultDefender.Service

## Not included

- Raw pointer adjustment
- Kernel memory patching
- Stack manipulation
- Stealth persistence
- Firmware hooks
