namespace Unity.Collections;

[BurstCompile]
internal struct NativeHashMapDisposeJob : Func<TValue, TReturn>
{
	internal NativeHashMapDispose Data; //Field offset: 0x0

	public void Execute() { }

}

