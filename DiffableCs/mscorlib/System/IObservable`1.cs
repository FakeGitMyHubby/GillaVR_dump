namespace System;

public interface IObservable`1
{

	public IDisposable Subscribe(IObserver<T> observer) { }

}

