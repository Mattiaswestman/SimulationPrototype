ProjectName: Simulation.
A game project within the colony sim & management/construction genre. Similar games are Prison Architect, Rimworld, Dwarf Fortress.

C# only.
Unity version: 6000.7.1f1.

# Commands
@docs/COMMANDS.md

# Project Layout
Organize assets into folders.
- Assets/Audio/             Audio clips.
- Assets/Prefabs/           Prefabs.
- Assets/Scenes/            Scenes.
- Assets/ScriptableObjects/ ScriptableObject assets.
- Assets/Scripts/           C# scripts.
- Assets/Tests/             Test scripts and test assemblies.
- Assets/Textures/          Textures & images.
- Assets/ThirdParty/        Third-party assets.
- Assets/TilePalettes/      Tile palettes.
- Assets/Tiles/             Tile assets.

# Asset Naming Conventions
@docs/NAMING_CONVENTIONS.md

# Code Style
@docs/CODE_STYLE.md

# Unity Rules
- Never delete or regenerate .meta files. Move or rename an asset together with its .meta.
- Don't hand-edit .unity, .prefab or .asset files. Describe the Editor steps instead.
- When renaming a serialized field, add [FormerlySerializedAs("oldName")].
- Don't touch Library/, Temp/, obj/ or generated .csproj/.sln files.
- Ask before adding packages or new dependencies.

# Workflow
- Propose a plan and the files you'll change before writing code, unless I've already said exactly what to do.
- Work in small steps, and don't commit unless I ask.

## Submodule
- The Services submodule collects packages that can be useful in any project. For example SaveService, AudioService, UIService, etc.
- Prefer using the Services submodule if it has a package that is useful for the task.
- If something is needed for the task that can be useful in other projects too, notify me about this and we can discuss creating a new package for it in the Services submodule instead.