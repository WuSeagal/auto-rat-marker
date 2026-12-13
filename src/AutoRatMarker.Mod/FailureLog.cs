using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal static class FailureLog
    {
        private static readonly HashSet<string> Logged = new HashSet<string>();

        public static void Once(string context, Exception exception)
        {
            if (!Logged.Add(context + " | " + exception.GetType().FullName + ": " + exception.Message))
            {
                return;
            }

            Debug.LogError($"[{MarkerRuntime.ModId}] {context}: {exception}");
        }
    }
}
