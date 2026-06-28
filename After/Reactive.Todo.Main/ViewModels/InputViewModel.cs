using Prism.Mvvm;
using R3;
using Reactive.Bindings.R3;
using Reactive.Todo.Main.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Reactive.Todo.Main.ViewModels
{
    public class InputViewModel : ViewModelBase
    {
        private readonly TodoApp _todoApp;

        public BindableReactiveProperty<string> Input { get; }

        public ReactiveCommand AddCommand { get; }
        public ReactiveCommand CompleteAllCommand { get; }
        public IReadOnlyBindableReactiveProperty<bool> IsCompletedAllItems => _todoApp.IsCompletedAllItems;

        public InputViewModel(TodoApp todoApp)
        {
            _todoApp = todoApp;

            Input = new BindableReactiveProperty<string>();
            AddCommand = new ReactiveCommand();
            AddCommand.Subscribe(_ => AddTodoItem()).AddTo(ref Disposables);
            Disposables.Add(AddCommand);

            CompleteAllCommand = new ReactiveCommand();
            CompleteAllCommand.Subscribe(_ => _todoApp.CompleteAll()).AddTo(ref Disposables);
            Disposables.Add(CompleteAllCommand);
        }

        private void AddTodoItem()
        {
            if (string.IsNullOrWhiteSpace(Input.Value))
            {
                return;
            }

            _todoApp.AddTodoItem(new TodoItem(Input.Value, false));
            Input.Value = "";
        }
    }
}
