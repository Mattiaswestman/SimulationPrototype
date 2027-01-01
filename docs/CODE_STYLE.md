# Code Style

## General
- Use `PascalCase` for types, methods, and properties. 
- Use `camelCase` for locals/parameters. 
- Use `_camelCase` for private fields.
- Use Allman braces. 
- Prefix interfaces with `I`. 
- Prefer [SerializeField] private fields instead of public fields. 
- Use `Assert.IsNotNull` for required dependencies.

## Namespaces
- Namespaces follow `Personal.<ProjectName>.<FolderPath>`.
- `<ProjectName>` is defined in the project's `AGENTS.md`.
- `<FolderPath>` is the file's folder relative to `Assets/Scripts/`, with `/` replaced by `.`.
- Files directly in `Assets/Scripts/` use `Personal.<ProjectName>`.
- Code in a submodule keeps the submodule's own project name and namespace rules.
- Don't change existing namespaces to match these rules unless asked.