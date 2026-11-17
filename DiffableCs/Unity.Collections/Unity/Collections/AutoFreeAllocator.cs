namespace Unity.Collections;

[BurstCompile]
internal struct AutoFreeAllocator : FixedList512Bytes<T>, T
{
	private static class AllocatorCache`1
	{
		public static FunctionPointer<TryFunction> TryFunction; //Field offset: 0x0
		public static TryFunction CachedFunction; //Field offset: 0x0

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate Try_000000E3$PostfixBurstDelegate
	{

		public Try_000000E3$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(nint state, ref Block block, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

		public virtual int EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual int Invoke(nint state, ref Block block) { }

	}

	private ArrayOfArrays<nint> m_allocated; //Field offset: 0x0
	private ArrayOfArrays<nint> m_tofree; //Field offset: 0x20
	private AllocatorHandle m_handle; //Field offset: 0x40
	private AllocatorHandle m_backingAllocatorHandle; //Field offset: 0x44

	public TryFunction Function
	{
		 get { } //Length: 108
	}

	public AllocatorHandle Handle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsAutoDispose
	{
		 get { } //Length: 8
	}

	public bool IsCustomAllocator
	{
		 get { } //Length: 16
	}

	public Allocator ToAllocator
	{
		 get { } //Length: 8
	}

	public void Dispose() { }

	public void FreeAll() { }

	public TryFunction get_Function() { }

	public AllocatorHandle get_Handle() { }

	public bool get_IsAutoDispose() { }

	public bool get_IsCustomAllocator() { }

	public Allocator get_ToAllocator() { }

	public void Initialize(AllocatorHandle backingAllocatorHandle) { }

	public void set_Handle(AllocatorHandle value) { }

	public int Try(ref Block block) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(TryFunction))]
	internal static int Try(nint state, ref Block block) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(TryFunction))]
	internal static int Try$BurstManaged(nint state, ref Block block) { }

	public void Update() { }

}

