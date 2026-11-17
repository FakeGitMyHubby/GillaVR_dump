namespace System;

public interface IObserver`1
{

	public void OnCompleted() { }

	public void OnError(Exception error) { }

	public void OnNext(T value) { }

}

