namespace Unity.Collections;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[NativeContainer]
public struct NativeReference`1 : T, Func<TSource, TResult>, T
{
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	[NativeContainer]
	[NativeContainerIsAtomicWriteOnly]
	public struct ParallelWriter
	{
		internal ParallelWriter<T> unsafeWriter; //Field offset: 0x0

		public void Enqueue(T value) { }

		public void Enqueue(T value, int threadIndexOverride) { }

	}

	[NativeDisableUnsafePtrRestriction]
	internal void* m_Data; //Field offset: 0x0
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public T Value
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public NativeReference`1(AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public NativeReference`1(T value, AllocatorHandle allocator) { }

	private static void Allocate(AllocatorHandle allocator, out NativeReference<T> reference) { }

	public ReadOnly<T> AsReadOnly() { }

	public static void Copy(NativeReference<T> dst, NativeReference<T> src) { }

	public void CopyFrom(NativeReference<T> reference) { }

	public void CopyTo(NativeReference<T> reference) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	[ExcludeFromBurstCompatTesting("Equals boxes because Value does not implement IEquatable<T>")]
	public bool Equals(NativeReference<T> other) { }

	[ExcludeFromBurstCompatTesting("Takes managed object")]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	public T get_Value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NativeReference<T> left, NativeReference<T> right) { }

	public static ReadOnly<T> op_Implicit(NativeReference<T> nativeReference) { }

	public static bool op_Inequality(NativeReference<T> left, NativeReference<T> right) { }

	public void set_Value(T value) { }

}

