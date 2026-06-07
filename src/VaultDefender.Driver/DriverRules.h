#pragma once

#define VAULTDEFENDER_MAX_PATH 260
#define VAULTDEFENDER_MAX_RULES 64

// Rule concept only. Real implementation should use documented WDK APIs.
typedef struct _VAULTDEFENDER_RULE_CONCEPT {
    wchar_t Path[VAULTDEFENDER_MAX_PATH];
    int ProtectWrite;
    int ProtectDelete;
    int ProtectRename;
} VAULTDEFENDER_RULE_CONCEPT;
