// TodoViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using WpfApp3;

namespace WpfApp3
{
    public partial class TodoViewModel : ObservableObject
    {
        private const string FilePath = "tasks.json";
        private bool _isLoading;

        public ObservableCollection<TaskItem> Tasks { get; } = new();

        [ObservableProperty]
        private TaskItem? selectedTask;

        // dla ComboBoxa ze statusem
        public Array StatusValues => Enum.GetValues(typeof(TaskStatus));

        public TodoViewModel()
        {
            Load();

            if (Tasks.Count == 0)
            {
                AddTask();
            }

            // subskrypcja zmian w już wczytanych zadaniach
            foreach (var t in Tasks)
                t.PropertyChanged += Task_PropertyChanged;
        }

        // --- KOMENDY ---

        [RelayCommand]
        private void AddTask()
        {
            var task = new TaskItem { Title = "Nowe zadanie" };
            task.PropertyChanged += Task_PropertyChanged;
            Tasks.Add(task);
            SelectedTask = task;
            Save();
        }

        [RelayCommand(CanExecute = nameof(CanDeleteTask))]
        private void DeleteTask()
        {
            if (SelectedTask is null) return;
            SelectedTask.PropertyChanged -= Task_PropertyChanged;
            Tasks.Remove(SelectedTask);
            SelectedTask = Tasks.FirstOrDefault();
            Save();
        }

        private bool CanDeleteTask() => SelectedTask != null;

        partial void OnSelectedTaskChanged(TaskItem? oldValue, TaskItem? newValue)
        {
            DeleteTaskCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand]
        private void CloseApp()
        {
            Application.Current.Shutdown();
        }

        // gdy zmieni się tytuł/treść/status/data dowolnego zadania → zapis
        private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (!_isLoading)
                Save();
        }

        // --- ZAPIS / ODCZYT ---

        public void Save()
        {
            if (_isLoading) return;

            var list = Tasks.ToList();
            var json = JsonSerializer.Serialize(
                list,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(FilePath, json);
        }

        public void Load()
        {
            if (!File.Exists(FilePath)) return;

            _isLoading = true;

            var json = File.ReadAllText(FilePath);
            var list = JsonSerializer.Deserialize<TaskItem[]>(json) ?? Array.Empty<TaskItem>();

            Tasks.Clear();
            foreach (var t in list)
                Tasks.Add(t);

            _isLoading = false;
        }
    }
}
