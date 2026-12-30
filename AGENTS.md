A game project within the colony sim & management/construction genre. Similar games are Prison Architect, Rimworld, Dwarf Fortress.

C# only.
Unity version: 2022.3.62f3.
Unity Editor path: ~/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.

# Commands
- Compile check: ~/Unity/Hub/Editor/2022.3.62f3/Editor/Unity -batchmode -nographics -quit -projectPath . -logFile -
- Run EditMode tests: ~/Unity/Hub/Editor/2022.3.62f3/Editor/Unity -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults results.xml -logFile -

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
Name certain assets with prefixes/suffixes.
- Animation Clip:         Prefix with 'A_'.
- Animation Controller:   Prefix with 'AC_'.
- Avatar Mask:            Prefix with 'AM_'.
- Audio Clip:             Prefix with 'A_'.
- Material:               Prefix with 'M_'.
- Particle System:        Prefix with 'PS_'.
- Static Mesh:            Prefix with 'SM_'.
- Skeletal Mesh:          Prefix with 'SK_'.
- Texture:                Prefix with 'T_'.

# Code Conventions
- Use 'PascalCase' for types, methods, and properties; 'camelCase' for locals/parameters; private fields use `_camelCase`.
- Use Allman braces, 'I'-prefixed interfaces, and 'Personal.Simulation.*' namespaces.
- Prefer [SerializeField] private fields instead of public fields. 
- Use 'Assert.IsNotNull' for required dependencies.

# Unity Rules
- Never delete or regenerate .meta files. Move or rename an asset together with its .meta.
- Don't hand-edit .unity, .prefab or .asset files. Describe the Editor steps instead.
- When renaming a serialized field, add [FormerlySerializedAs("oldName")].
- Don't touch Library/, Temp/, obj/ or generated .csproj/.sln files.
- Ask before adding packages or new dependencies.

# Workflow
- Propose a plan and the files you'll change before writing code, unless I've already said exactly what to do.
- Work in small steps, and don't commit unless I ask.