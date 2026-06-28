using Prism.Mvvm;
using R3;
using Reactive.Bindings.R3.Notifiers;
using Reactive.Todo.Main.Events;
using Reactive.Todo.Main.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Reactive.Todo.Main.ViewModels
{
    public class TodoItemsViewModel : ViewModelBase
    {
        private readonly TodoApp _todoApp;
        private readonly IMessageBroker _messageBroker;

        public IReadOnlyBindableReactiveProperty<IEnumerable<TodoItem>> TodoItems { get; }
        public TodoItemsViewModel(TodoApp todoApp, IMessageBroker messageBroker)
        {
            _todoApp = todoApp;
            _messageBroker = messageBroker;
            TodoItems = _messageBroker.ToObservable<TargetViewChangedEvent>()
                .Select(x => x.TargetViewType)
                .Select(x => (IEnumerable<TodoItem>)(x switch
                {
                    TargetViewType.All => _todoApp.AllTodoItems,
                    TargetViewType.Active => _todoApp.ActiveTodoItems,
                    TargetViewType.Completed => _todoApp.CompletedTodoitems,
                    _ => throw new InvalidOperationException(),
                }))
                .ObserveOn(SynchronizationContext.Current!)
                .ToReadOnlyBindableReactiveProperty(_todoApp.AllTodoItems)
                .AddTo(ref Disposables);
        }
    }
}
