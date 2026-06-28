using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Linq;
using R3;
using Reactive.Bindings.R3.Extensions;

namespace Reactive.Todo.Main.Models
{
    public class TodoApp : IDisposable
    {
        private DisposableBag _disposables = new DisposableBag();
        private readonly ObservableCollection<TodoItem> _todoItems;
        public ReadOnlyObservableCollection<TodoItem> AllTodoItems { get; }
        public IFilteredReadOnlyObservableCollection<TodoItem> ActiveTodoItems { get; }
        public IFilteredReadOnlyObservableCollection<TodoItem> CompletedTodoitems { get; }

        public IReadOnlyBindableReactiveProperty<bool> IsCompletedAllItems { get; }

        public TodoApp()
        {
            _todoItems = new ObservableCollection<TodoItem>();
            AllTodoItems = new ReadOnlyObservableCollection<TodoItem>(_todoItems);
            ActiveTodoItems = AllTodoItems.ToFilteredReadOnlyObservableCollection(x => !x.Completed.Value).AddTo(ref _disposables);
            CompletedTodoitems = AllTodoItems.ToFilteredReadOnlyObservableCollection(x => x.Completed.Value).AddTo(ref _disposables);

            IsCompletedAllItems = AllTodoItems.ObserveElementProperty(x => x.Completed)
                .Select(_ => Unit.Default)
                .Merge(AllTodoItems.CollectionChangedAsObservable().Select(_ => Unit.Default))
                .Debounce(TimeSpan.FromMilliseconds(10))
                .Select(_ => AllTodoItems.Count != 0 && AllTodoItems.All(x => x.Completed.Value))
                .ToReadOnlyBindableReactiveProperty()
                .AddTo(ref _disposables);
        }

        public void AddTodoItem(TodoItem newTodoItem) => _todoItems.Add(newTodoItem);

        public void CompleteAll()
        {
            var status = _todoItems.Any(x => !x.Completed.Value);
            foreach (var item in _todoItems)
            {
                item.Completed.Value = status;
            }
        }

        public void ClearCompletedItems()
        {
            var targets = _todoItems.Where(x => x.Completed.Value).ToArray();
            foreach (var target in targets)
            {
                _todoItems.Remove(target);
            }
        }

        public void Dispose() => _disposables.Dispose();
    }
}
