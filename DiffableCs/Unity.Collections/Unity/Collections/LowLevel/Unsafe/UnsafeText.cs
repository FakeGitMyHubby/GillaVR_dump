namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeText : List<GillaRecycler>, T, List<GillaSinkPlatform>, T, List<GillaStash>
{
	public const int MaxCapacity = null; //Field offset: 0x0
	internal UntypedUnsafeList m_UntypedListData; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 96
		 set { } //Length: 120
	}

	public bool IsCreated
	{
		 get { } //Length: 100
	}

	public bool IsEmpty
	{
		 get { } //Length: 192
	}

	public byte Item
	{
		 get { } //Length: 68
		 set { } //Length: 80
	}

	public int Length
	{
		 get { } //Length: 96
		 set { } //Length: 176
	}

	public UnsafeText(int capacity, AllocatorHandle allocator) { }

	internal static UnsafeText* Alloc(AllocatorHandle allocator) { }

	private static void CheckCapacityInRange(int value, int length) { }

	private void CheckIndexInRange(int index) { }

	public void Clear() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public byte ElementAt(int index) { }

	internal static void Free(UnsafeText* data) { }

	public int get_Capacity() { }

	public bool get_IsCreated() { }

	public bool get_IsEmpty() { }

	public byte get_Item(int index) { }

	public int get_Length() { }

	public byte* GetUnsafePtr() { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, byte value) { }

	public void set_Length(int value) { }

	private void ThrowCopyError(CopyError error, string source) { }

	public override string ToString() { }

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

}

