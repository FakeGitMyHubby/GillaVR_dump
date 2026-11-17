namespace Unity.Collections;

[DebuggerDisplay("Length = {Length}, IsCreated = {IsCreated}")]
[GenerateTestsForBurstCompatibility]
[NativeContainer]
public struct NativeBitArray : T, Func<T, string>
{
	public struct NativeArrayStaticId`1
	{
		internal static readonly SharedStatic<int> s_staticSafetyId; //Field offset: 0x0

		private static NativeArrayStaticId`1() { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal UnsafeBitArray* m_BitArray; //Field offset: 0x0
	internal AllocatorHandle m_Allocator; //Field offset: 0x8

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 40
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public NativeBitArray(int numBits, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public NativeArray<T> AsNativeArray() { }

	public ReadOnly AsReadOnly() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[IsReadOnly]
	private void CheckRead() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckReadBounds() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckWrite() { }

	public void Clear() { }

	public void Copy(int dstPos, int srcPos, int numBits) { }

	public void Copy(int dstPos, ref NativeBitArray srcBitArray, int srcPos, int numBits) { }

	public int CountBits(int pos, int numBits = null) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public int Find(int pos, int numBits) { }

	public int Find(int pos, int count, int numBits) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	[IsReadOnly]
	public int get_Length() { }

	public ulong GetBits(int pos, int numBits = null) { }

	public bool IsSet(int pos) { }

	public void Resize(int numBits, NativeArrayOptions options = null) { }

	public void Set(int pos, bool value) { }

	public void SetBits(int pos, ulong value, int numBits = null) { }

	public void SetBits(int pos, bool value, int numBits) { }

	public void SetCapacity(int capacityInBits) { }

	public bool TestAll(int pos, int numBits = null) { }

	public bool TestAny(int pos, int numBits = null) { }

	public bool TestNone(int pos, int numBits = null) { }

	public void TrimExcess() { }

}

