namespace Unity.Burst;

public struct SharedStatic`1
{
	private const uint DefaultAlignment = null; //Field offset: 0x0
	private readonly void* _buffer; //Field offset: 0x0

	public TSubContext Data
	{
		 get { } //Length: 44
	}

	public void* UnsafeDataPointer
	{
		 get { } //Length: 8
	}

	private SharedStatic`1(void* buffer) { }

	private static void CheckIf_T_IsUnmanagedOrThrow() { }

	public TSubContext get_Data() { }

	public void* get_UnsafeDataPointer() { }

	public static SharedStatic<TSubContext> GetOrCreate(uint alignment = null) { }

	public static SharedStatic<TSubContext> GetOrCreate(uint alignment = null) { }

	public static SharedStatic<TSubContext> GetOrCreate(Type contextType, uint alignment = null) { }

	public static SharedStatic<TSubContext> GetOrCreate(Type contextType, Type subContextType, uint alignment = null) { }

	public static SharedStatic<TSubContext> GetOrCreatePartiallyUnsafeWithHashCode(uint alignment, long hashCode) { }

	public static SharedStatic<TSubContext> GetOrCreatePartiallyUnsafeWithSubHashCode(uint alignment, long subHashCode) { }

	public static SharedStatic<TSubContext> GetOrCreateUnsafe(uint alignment, long hashCode, long subHashCode) { }

}

