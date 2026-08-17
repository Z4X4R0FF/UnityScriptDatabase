#if FIREBASE
using Firebase.Crashlytics;
#endif

namespace Game.Diagnostics
{
#if !UNITY_EDITOR && FIREBASE
    using System.Collections.Generic;
#endif
    using Game.Extensions;
    using UnityEngine;

    /// <summary>
    /// Logging front-end that does two things <see cref="Debug"/> does not: it tags every message
    /// with a coloured source prefix, and it mirrors the message into crash reporting so a crash
    /// report arrives with the breadcrumbs that led to it.
    /// </summary>
    /// <remarks>
    /// Console output is compiled out unless <c>DEBUG_BUILD</c> is defined, so shipping builds pay
    /// nothing for the call. Crash breadcrumbs are kept in every non-editor build.
    /// Set <see cref="CrashReportingReady"/> once the reporter has initialised — messages logged
    /// before that are buffered and flushed afterwards, which is where the interesting startup
    /// failures usually are.
    /// </remarks>
    public static class DebugLogWrapper
    {
        public enum DebugLogType
        {
            Basic,
            Warning,
            Error
        }

#if !UNITY_EDITOR && FIREBASE
        /// <summary>Caps the startup buffer so a reporter that never initialises cannot leak memory.</summary>
        private const int MaxPendingLogs = 256;

        private static readonly List<(string Prefix, string Message)> PendingLogs = new();
#endif

        private static bool _crashReportingReady;

        public static bool CrashReportingReady
        {
            get => _crashReportingReady;
            set
            {
                _crashReportingReady = value;

                if (value)
                    FlushPendingLogs();
            }
        }

        /// <summary>Logs with the caller's type name as the prefix.</summary>
        public static void Log(object context, Color color, string message,
            DebugLogType type = DebugLogType.Basic) =>
            Log(context.GetType().Name, color, message, type);

        public static void Log(string prefix, Color color, string message,
            DebugLogType type = DebugLogType.Basic)
        {
            RecordBreadcrumb(prefix, message);

#if DEBUG_BUILD
            string tagged = $"<color={color.ToHexRgb()}>[{prefix}]</color> {message}";

            switch (type)
            {
                case DebugLogType.Warning:
                    Debug.LogWarning(tagged);
                    break;
                case DebugLogType.Error:
                    Debug.LogError(tagged);
                    break;
                default:
                    Debug.Log(tagged);
                    break;
            }
#endif
        }

        private static void RecordBreadcrumb(string prefix, string message)
        {
#if !UNITY_EDITOR && FIREBASE
            if (!CrashReportingReady)
            {
                if (PendingLogs.Count < MaxPendingLogs)
                    PendingLogs.Add((prefix, message));

                return;
            }

            Crashlytics.Log($"[{prefix}]: {message}");
#endif
        }

        private static void FlushPendingLogs()
        {
#if !UNITY_EDITOR && FIREBASE
            if (PendingLogs.Count == 0)
                return;

            foreach ((string prefix, string message) in PendingLogs)
                Crashlytics.Log($"[{prefix}]: {message}");

            PendingLogs.Clear();
#endif
        }
    }
}
