using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using R3;
using Reactive.Bindings.R3.Interactivity;

namespace Reactive.Todo.Main.Converters
{
    public class EnterKeyEventFilter : ReactiveConverter<KeyEventArgs, Unit>
    {
        protected override Observable<Unit> OnConvert(Observable<KeyEventArgs> source) => source
            .Where(x => x.Key == Key.Return)
            .Select(_ => Unit.Default);
    }
}
