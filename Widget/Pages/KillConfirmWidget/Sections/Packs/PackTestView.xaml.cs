using System;
using System.Collections.Generic;
using System.Linq;
using KillConfirmGameBar.Services;
using Windows.UI.Xaml.Automation;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace KillConfirmGameBar
{
    public sealed partial class PackTestView : UserControl
    {
        public PackTestView()
        {
            InitializeComponent();
        }

        public event SelectionChangedEventHandler VoicePackSelectionChanged;
        public event SelectionChangedEventHandler IconPackSelectionChanged;
        public event RoutedEventHandler AdvancedEffectsRequested;
        public event SelectionChangedEventHandler AudioVolumeSelectionChanged;
        public event RoutedEventHandler TestEventRequested;
        public event RoutedEventHandler RepeatTestRequested;
        public event RoutedEventHandler ReloadAudioRequested;

        internal void ApplyVoicePackSearchLanguage(bool chinese)
        {
            string label = chinese ? "搜索语音包与图标包" : "Search audio & icon packs";
            ToolTipService.SetToolTip(VoicePackSearchButton, label);
            AutomationProperties.SetName(VoicePackSearchButton, label);
            AutomationProperties.SetName(VoicePackSearchBox, label);
            VoicePackSearchBox.PlaceholderText = label;
        }

        private void OnVoicePackSearchOpening(object sender, object e)
        {
            VoicePackSearchBox.Text = string.Empty;
        }

        private void OnVoicePackSearchOpened(object sender, object e)
        {
            VoicePackSearchBox.Focus(FocusState.Programmatic);
        }

        private void OnVoicePackSearchClosed(object sender, object e)
        {
            VoicePackSearchBox.ItemsSource = null;
        }

        // One search entry covers both selectors. The type tag keeps results
        // distinguishable and drives which selector receives the selection.
        private sealed class PackSearchResult
        {
            public string Name { get; set; }
            public string Key { get; set; }
            public bool IsVoice { get; set; }
            public string TypeLabel { get; set; }
            public override string ToString() => TypeLabel + " · " + Name;
        }

        private void OnVoicePackSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs e)
        {
            if (e.Reason != AutoSuggestionBoxTextChangeReason.UserInput) return;

            string query = sender.Text.Trim();
            if (query.Length == 0)
            {
                sender.ItemsSource = null;
                return;
            }

            bool chinese = LocalizationManager.Current == UiLanguage.SimplifiedChinese;
            string voiceLabel = chinese ? "语音包" : "Audio";
            string iconLabel = chinese ? "图标包" : "Icon";
            var results = new List<PackSearchResult>();
            AddPackSearchResults(VoicePackSelector.Items, true, voiceLabel, query, results);
            AddPackSearchResults(IconPackSelector.Items, false, iconLabel, query, results);
            sender.ItemsSource = results;
        }

        private static void AddPackSearchResults(
            System.Collections.IEnumerable items,
            bool isVoice,
            string typeLabel,
            string query,
            List<PackSearchResult> results)
        {
            foreach (var item in items.OfType<ComboBoxItem>())
            {
                if (!(item.Tag is string key)
                    || string.Equals(key, PackLibraryNavigation.AddMoreTag, StringComparison.Ordinal))
                {
                    continue;
                }
                string name = item.Content as string ?? AutomationProperties.GetName(item) ?? string.Empty;
                if (name.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) < 0)
                {
                    continue;
                }
                results.Add(new PackSearchResult
                {
                    Name = name,
                    Key = key,
                    IsVoice = isVoice,
                    TypeLabel = typeLabel
                });
            }
        }

        private void OnVoicePackSearchSubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs e)
        {
            var result = e.ChosenSuggestion as PackSearchResult;
            if (result == null && sender.ItemsSource is List<PackSearchResult> matches
                && matches.Count == 1)
            {
                result = matches[0];
            }
            if (result == null) return;

            // Route to the matching selector so the existing SelectionChanged
            // switch logic runs (save setting + service sync / icon pack apply).
            var selector = result.IsVoice ? VoicePackSelector : IconPackSelector;
            var item = selector.Items.OfType<ComboBoxItem>()
                .FirstOrDefault(option => Equals(option.Tag, result.Key));
            if (item == null) return;

            selector.SelectedItem = item;
            VoicePackSearchFlyout.Hide();
        }

        private void OnVoicePackSelectionChanged(object sender, SelectionChangedEventArgs e)
            => VoicePackSelectionChanged?.Invoke(sender, e);

        private void OnIconPackSelectionChanged(object sender, SelectionChangedEventArgs e)
            => IconPackSelectionChanged?.Invoke(sender, e);

        private void OnAdvancedEffectsButtonClick(object sender, RoutedEventArgs e)
            => AdvancedEffectsRequested?.Invoke(sender, e);

        private void OnAudioVolumeSelectionChanged(object sender, SelectionChangedEventArgs e)
            => AudioVolumeSelectionChanged?.Invoke(sender, e);

        private void OnTestEventClick(object sender, RoutedEventArgs e)
            => TestEventRequested?.Invoke(sender, e);

        private void OnRepeatTestClick(object sender, RoutedEventArgs e)
            => RepeatTestRequested?.Invoke(sender, e);

        private void OnDanmakuTestClick(object sender, RoutedEventArgs e)
        {
            KillConfirmGameBar.Danmaku.DanmakuSettingsStore.RequestTest();
        }

        private void OnReloadAudioClick(object sender, RoutedEventArgs e)
            => ReloadAudioRequested?.Invoke(sender, e);
    }
}
