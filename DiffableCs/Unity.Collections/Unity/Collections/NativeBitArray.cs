namespace Unity.Collections;

public struct NativeBitArray : List<ValueTuple<GoreSection, string>>, T
{
	public struct NativeArrayStaticId`1
	{
		internal static readonly SharedStatic<int> s_staticSafetyId; //Field offset: 0x0

		private static NativeArrayStaticId`1() { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	internal UnsafeBitArray* m_BitArray; //Field offset: 0x0
	internal AllocatorHandle m_Allocator; //Field offset: 0x8

	public int Capacity
	{
		 get { } //Length: 24
	}

	public bool IsCreated
	{
		 get { } //Length: 32
	}

	public bool IsEmpty
	{
		 get { } //Length: 40
	}

	public int Length
	{
		 get { } //Length: 24
	}

	public NativeBitArray(int numBits, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public NativeArray<T> AsNativeArray() { }

	public ReadOnly AsReadOnly() { }

	private void CheckRead() { }

	private void CheckReadBounds() { }

	private void CheckWrite() { }

	public void Clear() { }

	public void Copy(int dstPos, int srcPos, int numBits) { }

	public void Copy(int dstPos, ref NativeBitArray srcBitArray, int srcPos, int numBits) { }

	public int CountBits(int pos, int numBits = null) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public int Find(int pos, int numBits) { }

	public int Find(int pos, int count, int numBits) { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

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

