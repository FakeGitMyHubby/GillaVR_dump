namespace System.Threading;

public struct LockHolder : IConstructor<TContainer>
{
	private Lock _lock; //Field offset: 0x0

	public void Dispose() { }

	public static LockHolder Hold(Lock l) { }

}

