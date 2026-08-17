namespace Game.Editor
{
    using UnityEditor;
    using UnityEditor.Build;
    using UnityEngine;

    /// <summary>
    /// Switches the project between debug and release script defines from the menu bar, so
    /// enabling cheats and verbose logging does not mean editing Player Settings by hand.
    /// </summary>
    public static class BuildConfigMenu
    {
        [MenuItem("BuildConfig/Release")]
        public static void SwitchToRelease() =>
            Switch(BuildDefines.ReleaseSymbol, BuildDefines.DebugSymbol, logsEnabled: false);

        [MenuItem("BuildConfig/Debug")]
        public static void SwitchToDebug() =>
            Switch(BuildDefines.DebugSymbol, BuildDefines.ReleaseSymbol, logsEnabled: true);

        private static void Switch(string symbol, string opposite, bool logsEnabled)
        {
            NamedBuildTarget target = BuildDefines.Selected;

            // Always write, even when the symbol is already present — the opposite one still has
            // to go, which is exactly the case the previous early-out used to skip.
            bool changed = BuildDefines.SetExclusive(target, symbol, opposite);

            Debug.unityLogger.logEnabled = logsEnabled;

            Debug.Log(changed
                ? $"Build config set to {symbol} for {target.TargetName}."
                : $"Build config already was {symbol} for {target.TargetName}.");
        }
    }
}
