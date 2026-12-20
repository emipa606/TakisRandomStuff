# GitHub Copilot Instructions for Taki's Random Stuff (Continued) Mod

## Mod Overview and Purpose

**Taki's Random Stuff (Continued)** is an update of Buck Takis' mod for RimWorld. The mod adds various items and features to the game, including new crops, meals, and equipment. It also enhances existing features and integrates with other mods to provide a more comprehensive experience.

## Key Features and Systems

### New Items and Crops
- **Oats**: A fast-growing cereal crop.
- **Barley**: Another new crop added in recent updates.
- **Ale**: A drink made from fermenting barley.
- **Fermentation Jar**: A container for fermenting various items.
- **Shields**: Limited wooden and leather shields.
- **1x1 Stone Tables**: Tables that reduce production efficiency but save space.
- **Stone Weapons**: Basic weapons for the neolithic age.

### Alchemy System
- **Base Herbs**: Basic herbs that can be ground.
- **Grinding**: The process of grinding herbs to their base form.
- **Medicine**: Medicines made from the ground herbs.
- **Pain Relief**: Herbs used for pain relief.

### Updates and Changes
- **Primitive Smelter**: Improved smelter for processing raw materials.
- **Research Tables**: Adjusted research speeds.
- **Oat Crop**: Reduced yield to 10 from 20.
- **Simple FX: Smoke**: Added support for smoke effects.
- **Universal Fermenter Processor Framework**: Replaced the bundled Universal Fermenter.
- **Workgivers**: Overwritten with patches instead of direct replacements.

## Coding Patterns and Conventions

### C# Coding Standards
- **Namespace**: Use a consistent namespace for all mod-related classes and methods.
- **Naming Conventions**: Follow standard naming conventions for classes, methods, variables, and properties. Use PascalCase for class and method names and camelCase for variables and properties.
- **Documentation**: Document all public classes, methods, and properties with XML comments.
- **Error Handling**: Implement error handling in critical sections of the code to prevent crashes.

### XML Integration
- **Defs**: Use the provided XML files to define new items, recipes, and other game elements. Ensure that all XML files are properly formatted and referenced in the mod's `ModMetaData.xml`.
- **Harmony Patching**: Use Harmony patches to modify existing game behavior without replacing original code. Ensure that patches are safe and do not introduce bugs.

## Harmony Patching

Harmony patching is a crucial part of modding RimWorld. This section outlines best practices for implementing Harmony patches in your mod.

### Creating a Harmony Patch
1. **Import Harmony**: Ensure that the Harmony library is included in your mod.
2. **Create a Patch Class**: Define a new class for each patch, following the naming convention `Patch_{ClassName}_{MethodName}`.
3. **Define Prefix, Postfix, or Transpiler**: Use the appropriate attribute (`Prefix`, `Postfix`, or `Transpiler`) to specify where the patch should be applied.
4. **Apply the Patch**: Use the `HarmonyInstance.Patch` method to apply the patch to the target method.

### Example Patch
csharp
using HarmonyLib;
using RimWorld;
using Verse;

namespace TakiRandomStuff.Patches
{
    [HarmonyPatch(typeof(YourTargetClass), nameof(YourTargetMethod))]
    public static class Patch_YourTargetMethod
    {
        [Prefix]
        public static bool Prefix(YourTargetClass __instance, ref YourParameterType param)
        {
            // Your patch logic here
            return true; // Return true to execute the original method
        }
    }
}


### Debugging Patches
- **Logging**: Use `Log.Message` to debug and log information during patch execution.
- **Testing**: Test patches thoroughly to ensure they do not break existing game functionality.

## Suggestions for Copilot

### General Suggestions
- **Use Descriptive Names**: When generating code, use descriptive names for classes, methods, and variables to improve code readability.
- **Document Code**: Include XML comments for all public classes, methods, and properties.
- **Follow Coding Standards**: Adhere to the established coding patterns and conventions to maintain consistency across the mod.

### Specific Suggestions for XML Integration
- **Validate XML**: Ensure that generated XML files are properly formatted and valid according to RimWorld's XML schema.
- **Reference Defs**: Use the `defName` attribute to reference existing game elements in your XML files.

### Harmony Patching Suggestions
- **Test Patches**: Thoroughly test Harmony patches to ensure they work as expected.
- **Avoid Conflicts**: Ensure that patches do not conflict with other mods or existing game code.

By following these guidelines, you can contribute to a high-quality and maintainable mod for RimWorld. If you encounter any issues or have suggestions for improvement, feel free to report them in the mod's GitHub repository or on the designated Discord channel.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

