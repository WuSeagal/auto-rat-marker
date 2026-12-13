using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AutoRatMarker.Mod
{
    internal static class EscapeMenuButton
    {
        private const string ButtonName = "AutoRatMarkerSettingsButton";
        private const string OptionButtonName = "ButtonOption";
        private const string OptionHandlerName = nameof(EscapeUIManager.OnOption);

        private static readonly HashSet<string> LoggedFailures = new HashSet<string>();

        public static void OnEscapeMenuOpened(EscapeUIManager escapeMenu)
        {
            try
            {
                EnsureSettingsButton(escapeMenu);
            }
            catch (Exception exception)
            {
                LogFailureOnce("Adding the settings button to the escape menu failed", exception);
            }
        }

        private static void EnsureSettingsButton(EscapeUIManager escapeMenu)
        {
            if (!MarkerRuntime.IsActive)
            {
                return;
            }

            var optionButton = FindOptionButton(escapeMenu.menuPanel);
            if (optionButton == null)
            {
                throw new InvalidOperationException("The escape menu has no options button to copy");
            }

            if (optionButton.transform.parent.Find(ButtonName) != null)
            {
                return;
            }

            AddSettingsButtonBelow(optionButton, () => OpenSettings(escapeMenu));
        }

        private static Button FindOptionButton(GameObject menuPanel)
        {
            var buttons = menuPanel.GetComponentsInChildren<Button>(true);
            foreach (var button in buttons)
            {
                if (CallsOptionHandler(button.onClick))
                {
                    return button;
                }
            }

            foreach (var button in buttons)
            {
                if (button.name == OptionButtonName)
                {
                    return button;
                }
            }

            return null;
        }

        private static bool CallsOptionHandler(Button.ButtonClickedEvent clickEvent)
        {
            for (var index = 0; index < clickEvent.GetPersistentEventCount(); index++)
            {
                if (clickEvent.GetPersistentMethodName(index) == OptionHandlerName)
                {
                    return true;
                }
            }

            return false;
        }

        private static void AddSettingsButtonBelow(Button optionButton, UnityAction onClick)
        {
            var menuRect = optionButton.transform.parent as RectTransform;
            var optionRect = optionButton.transform as RectTransform;
            if (menuRect == null || optionRect == null)
            {
                throw new InvalidOperationException("The escape menu is not laid out with RectTransforms");
            }

            var menuGrowth = optionRect.rect.height + SpacingOf(menuRect);
            var staging = new GameObject(ButtonName + "Staging");
            staging.SetActive(false);
            try
            {
                var copy = Object.Instantiate(optionButton.gameObject, staging.transform);
                copy.name = ButtonName;

                var label = copy.GetComponentInChildren<TextMeshProUGUI>(true);
                if (label == null)
                {
                    throw new InvalidOperationException("The options button has no text label to copy");
                }

                RemoveLocalization(label.gameObject);
                label.text = MarkerRuntime.Manifest.Name;

                var button = copy.GetComponent<Button>();
                button.onClick = new Button.ButtonClickedEvent();
                button.onClick.AddListener(onClick);

                copy.transform.SetParent(menuRect, false);
                copy.transform.SetSiblingIndex(optionRect.GetSiblingIndex() + 1);
                menuRect.sizeDelta += new Vector2(0f, menuGrowth);
            }
            finally
            {
                Object.Destroy(staging);
            }
        }

        private static float SpacingOf(RectTransform menuRect)
        {
            var layout = menuRect.GetComponent<VerticalLayoutGroup>();
            return layout != null ? layout.spacing : 0f;
        }

        private static void RemoveLocalization(GameObject label)
        {
            var localizer = label.GetComponent<TMPLocalizer>();
            if (localizer != null)
            {
                Object.DestroyImmediate(localizer);
            }

            var localizeEvent = label.GetComponent<LocalizeStringEvent>();
            if (localizeEvent != null)
            {
                Object.DestroyImmediate(localizeEvent);
            }
        }

        private static void OpenSettings(EscapeUIManager escapeMenu)
        {
            try
            {
                escapeMenu.CloseEscapeMenu();
                ModConfigWindow.Open(new LoadedMod { Manifest = MarkerRuntime.Manifest });
                escapeMenu.OnAnyClick();
            }
            catch (Exception exception)
            {
                LogFailureOnce("Opening the settings from the escape menu failed", exception);
            }
        }

        private static void LogFailureOnce(string context, Exception exception)
        {
            if (!LoggedFailures.Add(context + " | " + exception.GetType().FullName + ": " + exception.Message))
            {
                return;
            }

            Debug.LogError($"[{MarkerRuntime.ModId}] {context}: {exception}");
        }
    }
}
