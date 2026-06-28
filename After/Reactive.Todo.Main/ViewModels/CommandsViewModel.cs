using Prism.Mvvm;
using R3;
using Reactive.Bindings.R3;
using Reactive.Bindings.R3.Extensions;
using Reactive.Bindings.R3.Notifiers;
using Reactive.Todo.Main.Events;
using Reactive.Todo.Main.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Reactive.Todo.Main.ViewModels
{
    public class CommandsViewModel : ViewModelBase
    {
        public IReadOnlyBindableReactiveProperty<TargetViewType> TargetViewType { get; }
        public ReactiveCommand<TargetViewType> ChangeTargetViewTypeCommand { get; }
        public IReadOnlyBindableReactiveProperty<int> CountOfItemsLeft { get; }
        public ReactiveCommand ClearCompletedCommand { get; }
        public CommandsViewModel(TodoApp todoApp, IMessageBroker messageBroker)
        {
            ChangeTargetViewTypeCommand = new ReactiveCommand<TargetViewType>();
            ChangeTargetViewTypeCommand.Subscribe(x => messageBroker.Publish(new TargetViewChangedEvent(x))).AddTo(ref Disposables);
            Disposables.Add(ChangeTargetViewTypeCommand);

            TargetViewType = ChangeTargetViewTypeCommand.ToReadOnlyBindableReactiveProperty()
                .AddTo(ref Disposables);
            CountOfItemsLeft = todoApp.AllTodoItems
                .ObserveElementProperty(x => x.Completed)
                .Select(_ => todoApp.ActiveTodoItems.Count)
                .ToReadOnlyBindableReactiveProperty()
                .AddTo(ref Disposables);

            ClearCompletedCommand = new ReactiveCommand();
            ClearCompletedCommand.Subscribe(_ => todoApp.ClearCompletedItems()).AddTo(ref Disposables);
            Disposables.Add(ClearCompletedCommand);
        }
    }
}
