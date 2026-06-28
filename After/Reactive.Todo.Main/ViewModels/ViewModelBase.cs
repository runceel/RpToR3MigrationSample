using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Prism.Mvvm;
using R3;

namespace Reactive.Todo.Main.ViewModels
{
    public class ViewModelBase : BindableBase, IDisposable
    {
        protected DisposableBag Disposables = new DisposableBag();
        public void Dispose() => Disposables.Dispose();
    }
}
