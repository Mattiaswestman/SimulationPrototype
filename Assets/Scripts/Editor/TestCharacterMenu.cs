using Personal.Simulation.Testing;
using UnityEditor;

namespace Personal.Simulation.Editor
{
    /// <summary>
    /// Toggles whether Play Mode spawns the WASD-controlled test character. Read when the level is generated, so
    /// changing it during Play Mode takes effect the next time.
    /// </summary>
    public static class TestCharacterMenu
    {
        private const string MenuPath = "Tools/Simulation/Spawn Test Character";

        private static bool IsEnabled
        {
            get { return EditorPrefs.GetBool(TestCharacterSpawner.EnabledPrefKey, false); }
            set { EditorPrefs.SetBool(TestCharacterSpawner.EnabledPrefKey, value); }
        }

        [MenuItem(MenuPath)]
        private static void ToggleEnabled()
        {
            IsEnabled = !IsEnabled;
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateToggleEnabled()
        {
            Menu.SetChecked(MenuPath, IsEnabled);
            return true;
        }
    }
}
