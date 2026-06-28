using System;
using System.Collections.Generic;
using System.Text;
using Prism.Mvvm;
using R3;

namespace Reactive.Todo.Main.Models
{
    public class TodoItem : BindableBase
    {
        public BindableReactiveProperty<string> Text { get; }
        public BindableReactiveProperty<bool> Completed { get; }

        public TodoItem() : this(null, false)
        {
        }

        public TodoItem(string text, bool completed)
        {
            Text = new BindableReactiveProperty<string>(text);
            Completed = new BindableReactiveProperty<bool>(completed);
            Text.Subscribe(_ => RaisePropertyChanged(nameof(Text)));
            Completed.Subscribe(_ => RaisePropertyChanged(nameof(Completed)));
        }
    }
}
