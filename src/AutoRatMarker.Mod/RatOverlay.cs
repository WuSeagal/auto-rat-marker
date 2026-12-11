using System;
using System.Collections.Generic;
using System.Linq;
using AutoRatMarker.Core;
using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal static class RatOverlay
    {
        private const int PruneInterval = 256;

        private static readonly Dictionary<GameItemElement, ElementMarks> Tracked = new Dictionary<GameItemElement, ElementMarks>();
        private static readonly HashSet<string> LoggedFailures = new HashSet<string>();

        public static void OnMarkOverlayUpdated(GameItemElement element, bool hiddenWithBackground, bool fakeVisible)
        {
            if (!element.IsTag(RatReader.AnimalItemTag))
            {
                return;
            }

            var marks = Track(element);
            marks.MainVisible = !hiddenWithBackground;
            marks.FakeVisible = fakeVisible;
            Draw(element, marks);
        }

        public static void Refresh(GameItemElement element)
        {
            if (element != null && Tracked.TryGetValue(element, out var marks))
            {
                Draw(element, marks);
            }
        }

        public static void RefreshAll()
        {
            PruneDestroyed();
            foreach (var pair in Tracked.ToList())
            {
                Draw(pair.Key, pair.Value);
            }
        }

        public static void HideAll()
        {
            PruneDestroyed();
            foreach (var marks in Tracked.Values)
            {
                marks.Main?.Hide();
                marks.Fake?.Hide();
            }
        }

        private static ElementMarks Track(GameItemElement element)
        {
            if (Tracked.TryGetValue(element, out var marks))
            {
                return marks;
            }

            marks = new ElementMarks();
            Tracked[element] = marks;
            if (Tracked.Count % PruneInterval == 0)
            {
                PruneDestroyed();
            }

            return marks;
        }

        private static void PruneDestroyed()
        {
            var destroyed = Tracked.Keys.Where(element => element.middle == null || element.fakeMiddle == null).ToList();
            foreach (var element in destroyed)
            {
                Tracked.Remove(element);
            }
        }

        private static void Draw(GameItemElement element, ElementMarks marks)
        {
            try
            {
                var result = Evaluate(element);
                var unit = Mathf.Max(1, UISettings.current.gridSize / 16);
                marks.Main = MarkNodes.Place(marks.Main, element.middle, result, unit, marks.MainVisible);
                marks.Fake = MarkNodes.Place(marks.Fake, element.fakeMiddle, result, unit, marks.FakeVisible);
            }
            catch (Exception exception)
            {
                LogFailureOnce(exception);
            }
        }

        private static void LogFailureOnce(Exception exception)
        {
            if (!LoggedFailures.Add(exception.GetType().FullName + ": " + exception.Message))
            {
                return;
            }

            Debug.LogError($"[{MarkerRuntime.ModId}] Drawing rat marks failed: {exception}");
        }

        private static MarkResult Evaluate(GameItemElement element)
        {
            if (!MarkerRuntime.IsActive || element.isDebugMenu || !RatReader.TryRead(element, out var rat))
            {
                return MarkResult.None;
            }

            return MarkEvaluator.Evaluate(rat, MarkerRuntime.Current);
        }

        private sealed class ElementMarks
        {
            public MarkNodes Main { get; set; }

            public MarkNodes Fake { get; set; }

            public bool MainVisible { get; set; } = true;

            public bool FakeVisible { get; set; }
        }
    }
}
