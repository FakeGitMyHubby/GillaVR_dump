namespace System.Runtime.CompilerServices;

public interface ICriticalNotifyCompletion : T
{

	public void UnsafeOnCompleted(Action continuation) { }

}

