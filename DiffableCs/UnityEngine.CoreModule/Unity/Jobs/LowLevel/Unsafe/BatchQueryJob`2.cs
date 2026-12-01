namespace Unity.Jobs.LowLevel.Unsafe;

public struct BatchQueryJob`2
{
	internal NativeArray<T> commands; //Field offset: 0x0
	internal NativeArray<T> results; //Field offset: 0x0

	public BatchQueryJob`2(NativeArray<T> commands, NativeArray<T> results) { }

}

