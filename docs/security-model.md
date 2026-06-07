# Security Model

VaultDefender uses rule-based protection, not memory patching.

## Safe security addresses

- Folder address: protected folder path
- Process address: executable path plus SHA256 hash
- User address: Windows SID
- Rule address: rule ID
- Event address: timestamp, process ID, file path, operation

## Explicitly out of scope

- Raw kernel memory pointers
- Stack editing
- Firmware persistence
- Hidden drivers
- Process hiding
- File hiding
- Bypassing administrators or system owners
