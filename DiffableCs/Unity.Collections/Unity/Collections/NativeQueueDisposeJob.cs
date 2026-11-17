namespace Unity.Collections;

[BurstCompile]
internal struct NativeQueueDisposeJob : Func<TSource, bool>
{
	public NativeQueueDispose Data; //Field offset: 0x0

	public void Execute() { }

}

