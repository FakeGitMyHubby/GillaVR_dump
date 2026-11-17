namespace Unity.Collections;

[BurstCompile]
[GenerateTestsForBurstCompatibility]
internal struct NativeListDisposeJob : Func<T, object>
{
	internal NativeListDispose Data; //Field offset: 0x0

	public void Execute() { }

}

