# Project rules

Use C# 5 syntax supported by the .NET Framework compiler and Windows PowerShell 5.1 for the build. Keep application source in `src/`, deterministic tests in `tests/`, and generated files in ignored `build/` or `.local/` directories. Write persistent development documentation in English.

Use PascalCase for types and members and camelCase for locals and parameters. Document assumptions near the code that relies on them. Keep Win32 input, foreground detection, and UI behavior outside the modifier state model.

Use [the verification commands](testing.md) before requesting review.
