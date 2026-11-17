namespace System.Threading;

[ReflectionBlocked]
public struct LockHolder : T1
{
	private Lock _lock; //Field offset: 0x0

	public void Dispose() { }

	public static LockHolder Hold(Lock l) { }

}

