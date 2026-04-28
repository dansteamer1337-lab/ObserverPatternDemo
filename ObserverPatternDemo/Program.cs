using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ObserverPatternSimple
{

    public class SimpleObservable : IObservable<int>
    {
        private List<IObserver<int>> _observers = new List<IObserver<int>>();

        public IDisposable Subscribe(IObserver<int> observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);

            return new Unsubscriber(_observers, observer);
        }

        public async Task GenerateNumbersAsync()
        {
            for (int i = 1; i <= 5; i++)
            {
                await Task.Delay(500);
                foreach (var observer in _observers)
                    observer.OnNext(i);
            }

            foreach (var observer in _observers)
                observer.OnCompleted();
        }

        private class Unsubscriber : IDisposable
        {
            private List<IObserver<int>> _observers;
            private IObserver<int> _observer;

            public Unsubscriber(List<IObserver<int>> observers, IObserver<int> observer)
            {
                _observers = observers;
                _observer = observer;
            }

            public void Dispose()
            {
                if (_observer != null && _observers.Contains(_observer))
                    _observers.Remove(_observer);
            }
        }
    }

    public class SimpleObserver : IObserver<int>
    {
        private string _name;

        public SimpleObserver(string name = "Observer")
        {
            _name = name;
        }

        public void OnNext(int value)
        {
            Console.WriteLine($"[{_name}] Получено число: {value}");
        }

        public void OnError(Exception error)
        {
            Console.WriteLine($"[{_name}] Ошибка: {error.Message}");
        }

        public void OnCompleted()
        {
            Console.WriteLine($"[{_name}] Генерация завершена");
        }
    }

    class SimpleProgram
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== ПРОСТАЯ ДЕМОНСТРАЦИЯ OBSERVER ===\n");

            var observable = new SimpleObservable();
            var observer = new SimpleObserver("MyObserver");

            using (observable.Subscribe(observer))
            {
                Console.WriteLine("Начинаем генерацию чисел от 1 до 5...\n");
                await observable.GenerateNumbersAsync();
            }

            Console.WriteLine("\nГотово!");
        }
    }
}