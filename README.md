# VaultDefender

VaultDefender is a defensive Windows vault project designed to protect selected folders from unauthorized write, delete, rename, and overwrite operations.

## Goal

Build a layered defensive file-protection system:

1. C# Admin GUI
2. LocalSystem Windows Service
3. Optional Windows File System Minifilter Driver

## Safe scope

This project is for protecting folders owned by the user or organization. It does not include stealth behavior, firmware persistence, raw memory patching, stack manipulation, or bypass logic.

## Architecture

```text
VaultDefender.App
        |
        v
VaultDefender.Service
        |
        v
VaultDefender.Driver
        |
        v
NTFS / Disk
```

## Project phases

### Phase 1
- Admin GUI
- JSON vault rules
- ACL lock/unlock scripts
- Basic folder monitoring

### Phase 2
- Windows Service running as LocalSystem
- Process allowlist
- Event logging
- Ransomware-like behavior thresholds

### Phase 3
- File System Minifilter Driver design
- Block write/delete/rename operations
- Service-driver communication

## Build

```powershell
cd VaultDefender
./scripts/build-all.ps1
```

## GitHub upload

```powershell
git init
git add .
git commit -m "Initial VaultDefender project structure"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/VaultDefender.git
git push -u origin main
```
