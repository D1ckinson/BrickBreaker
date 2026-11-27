using System;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;

namespace Assets.Game.Scripts.UI.Presenters
{
    public abstract class WindowPresenter<T> : IDisposable
        where T : Window
    {
        public T Window { get; private set; }

        public void View(T window)
        {
            window.ThrowIfNull();

            Unsubscribe();

            Window = window;

            Subscribe();
            OnView();
        }

        public void StopView()
        {
            Unsubscribe();

            if (Window == null)
            {
                return;
            }

            OnStopView();

            Window.Disable();
            Window = null;
        }

        public void Dispose()
        {
            Unsubscribe();
            OnDispose();

            Window = null;
        }

        protected virtual void OnView()
        {
        }

        protected virtual void OnStopView()
        {
        }

        protected virtual void OnDispose()
        {
        }

        protected abstract void Subscribe();

        protected abstract void Unsubscribe();
    }
}
