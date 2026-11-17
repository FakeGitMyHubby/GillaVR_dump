namespace Unity.Collections;

[BurstCompile]
internal struct NativeReferenceDisposeJob : Func<TSource, TResult>
{
	internal NativeReferenceDispose Data; //Field offset: 0x0

	public void Execute() { }

}

