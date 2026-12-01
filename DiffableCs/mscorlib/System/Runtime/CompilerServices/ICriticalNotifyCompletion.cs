namespace System.Runtime.CompilerServices;

public interface ICriticalNotifyCompletion : IElementReaderWriter<T>
{

	public void UnsafeOnCompleted(Action continuation) { }

}

