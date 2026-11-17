namespace Unity.Burst;

[IsReadOnly]
public struct SharedStatic`1
{
	private const uint DefaultAlignment = null; //Field offset: 0x0
	private readonly void* _buffer; //Field offset: 0x0

	public T Data
	{
		 get { } //Length: 44
	}

	public void* UnsafeDataPointer
	{
		 get { } //Length: 8
	}

	private SharedStatic`1(void* buffer) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckIf_T_IsUnmanagedOrThrow() { }

	public T get_Data() { }

	public void* get_UnsafeDataPointer() { }

	public static SharedStatic<T> GetOrCreate(uint alignment = null) { }

	public static SharedStatic<T> GetOrCreate(uint alignment = null) { }

	public static SharedStatic<T> GetOrCreate(Type contextType, uint alignment = null) { }

	public static SharedStatic<T> GetOrCreate(Type contextType, Type subContextType, uint alignment = null) { }

	public static SharedStatic<T> GetOrCreatePartiallyUnsafeWithHashCode(uint alignment, long hashCode) { }

	public static SharedStatic<T> GetOrCreatePartiallyUnsafeWithSubHashCode(uint alignment, long subHashCode) { }

	public static SharedStatic<T> GetOrCreateUnsafe(uint alignment, long hashCode, long subHashCode) { }

}

