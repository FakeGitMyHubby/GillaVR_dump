namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility]
public struct UnsafeText : T, Func<Face, int>, T, Func<FilterFunction, UnmanagedFilterFunction>, T
{
	public const int MaxCapacity = null; //Field offset: 0x0
	internal UntypedUnsafeList m_UntypedListData; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 120
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 100
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 192
	}

	public byte Item
	{
		 get { } //Length: 68
		 set { } //Length: 80
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 176
	}

	public UnsafeText(int capacity, AllocatorHandle allocator) { }

	internal static UnsafeText* Alloc(AllocatorHandle allocator) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckCapacityInRange(int value, int length) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckIndexInRange(int index) { }

	public void Clear() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public byte ElementAt(int index) { }

	internal static void Free(UnsafeText* data) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public byte get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	public byte* GetUnsafePtr() { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, byte value) { }

	public void set_Length(int value) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void ThrowCopyError(CopyError error, string source) { }

	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public override string ToString() { }

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

}

