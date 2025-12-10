// TaskItem.cs
using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp3
{
    // partial + ObservableObject, żeby binding działał ładnie
    public partial class TaskItem : ObservableObject
    {
        [ObservableProperty] string title = "";
        [ObservableProperty] string description = "";
        [ObservableProperty] TaskStatus status = TaskStatus.Planned;
        [ObservableProperty] System.DateTime? dueDate;
    }
}