namespace Game.Editor
{
    using UnityEditor;
    using UnityEditor.Build;
    using UnityEditor.Build.Reporting;
    using UnityEngine;

    /// <summary>
    /// Guard against shipping a build that still has <see cref="BuildDefines.DebugSymbol"/>
    /// defined, which would leave cheats and debug logging enabled for players.
    /// </summary>
    /// <remarks>
    /// Player scripts are compiled from the defines that were set when the build started, so
    /// rewriting them here cannot fix the build that is already running. An Android App Bundle —
    /// the artefact that goes to the store — therefore switches the defines and then aborts, with
    /// the next build coming out clean. Every other target only asks for confirmation.
    /// </remarks>
    public class BuildDefinesPreprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            NamedBuildTarget target = BuildDefines.FromGroup(report.summary.platformGroup);

            if (!BuildDefines.Contains(target, BuildDefines.DebugSymbol))
                return;

            if (IsStoreBundle(report))
            {
                BuildDefines.SetExclusive(target, BuildDefines.ReleaseSymbol, BuildDefines.DebugSymbol);

                EditorUtility.DisplayDialog(
                    "Debug symbols in a store build",
                    $"{BuildDefines.DebugSymbol} was defined for an app bundle.\n\n" +
                    $"Defines have been switched to {BuildDefines.ReleaseSymbol}. " +
                    "Start the build again to produce a release bundle.",
                    "OK"
                );

                throw new BuildFailedException(
                    $"Build cancelled: {BuildDefines.DebugSymbol} was defined for an app bundle. " +
                    $"Defines are now set to {BuildDefines.ReleaseSymbol}, rebuild to continue.");
            }

            bool proceed = EditorUtility.DisplayDialog(
                "Debug symbols are active",
                $"{BuildDefines.DebugSymbol} is defined — cheats and debug logging will be part of this build.\n\n" +
                "Continue anyway?",
                "Continue",
                "Cancel"
            );

            if (!proceed)
                throw new BuildFailedException($"Build cancelled: {BuildDefines.DebugSymbol} is defined.");
        }

        private static bool IsStoreBundle(BuildReport report) =>
            report.summary.platform == BuildTarget.Android && EditorUserBuildSettings.buildAppBundle;
    }
}
