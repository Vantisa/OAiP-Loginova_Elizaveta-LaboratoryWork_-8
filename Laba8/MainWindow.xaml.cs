using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace Laba8
{
    public partial class MainWindow : Window
    {
        private Queue<string> _videoQueue;

        private List<string> _commandHistory;

        public MainWindow()
        {
            InitializeComponent();

            _videoQueue = new Queue<string>();
            _commandHistory = new List<string>();

            UpdateFeedDisplay();

        }

        private void CommandTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string fullCommand = CommandTextBox.Text.Trim();

                if (!string.IsNullOrEmpty(fullCommand))
                {

                    AddToHistory($"> {fullCommand}");

                    ProcessCommand(fullCommand);

                    CommandTextBox.Clear();
                }

                e.Handled = true;
            }
        }

        private void ProcessCommand(string fullCommand)
        {
            string[] parts = fullCommand.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
                return;

            string command = parts[0].ToLower();

            try
            {
                switch (command)
                {
                    case "upload":
                        if (parts.Length >= 2)
                        {
                            string videoName = fullCommand.Substring(command.Length).Trim();

                            if (!string.IsNullOrEmpty(videoName))
                            {
                                _videoQueue.Enqueue(videoName);
                                AddToHistory($"Видео \"{videoName}\" загружено");
                            }
                            else
                            {
                                AddToHistory("Ошибка: название видео не может быть пустым.");
                            }
                        }
                        else
                        {
                            AddToHistory("Ошибка: укажите название видео");
                        }
                        break;

                    case "watch":
                        if (_videoQueue.Count > 0)
                        {
                            string watchedVideo = _videoQueue.Dequeue();
                            AddToHistory($"▶️ Посмотрели видео: \"{watchedVideo}\"");
                        }
                        else
                        {
                            AddToHistory("Ошибка: история пуста.");
                        }
                        break;

                    case "oldest":
                        if (_videoQueue.Count > 0)
                        {
                            string oldestVideo = _videoQueue.Peek();
                            AddToHistory($"Самое старое видео в истории: \"{oldestVideo}\"");
                        }
                        else
                        {
                            AddToHistory("❌ Ошибка: история пуста.");
                        }
                        break;

                    case "clear":
                        _videoQueue.Clear();
                        AddToHistory("История очищена.");
                        break;

                    default:
                        AddToHistory($"Неизвестная команда: \"{command}\". Доступные команды: upload, watch, oldest, clear.");
                        break;
                }
            }
            catch (Exception ex)
            {
                AddToHistory($"Ошибка: {ex.Message}");
            }

            UpdateFeedDisplay();
        }

        private void UpdateFeedDisplay()
        {
            var displayList = new List<string>();

            int index = 1;
            foreach (var video in _videoQueue)
            {
                displayList.Add($"{index}. {video}");
                index++;
            }


            FeedListBox.ItemsSource = displayList;
        }

        private void AddToHistory(string message)
        {
            _commandHistory.Add(message);

            HistoryListBox.ItemsSource = null;
            HistoryListBox.ItemsSource = _commandHistory;
            if (HistoryListBox.Items.Count > 0)
            {
                HistoryListBox.ScrollIntoView(HistoryListBox.Items[HistoryListBox.Items.Count - 1]);
            }

            System.Diagnostics.Debug.WriteLine(message);
        }
    }
}