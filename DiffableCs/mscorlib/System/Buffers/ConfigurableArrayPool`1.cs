namespace System.Buffers;

internal sealed class ConfigurableArrayPool`1
{
	internal enum BufferAllocatedReason : int
	{
		Pooled = null,
		OverMaximumSize = null,
		PoolExhausted = null,
	}

	private readonly Bucket<T>[] _buckets; //Field offset: 0x0

	private int Id
	{
		 get { } //Length: 24
	}

	internal ConfigurableArrayPool`1() { }

	internal ConfigurableArrayPool`1(int maxArrayLength, int maxArraysPerBucket) { }

	private int get_Id() { }

	public override T[] Rent(int minimumLength) { }

	public override void Return(T[] array, bool clearArray = null) { }

}

