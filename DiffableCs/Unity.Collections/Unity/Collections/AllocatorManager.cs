namespace Unity.Collections;

[Extension]
public static class AllocatorManager
{
	public struct AllocatorHandle : FixedList64Bytes<T>, T, FixedList64Bytes<T>, T
	{
		public ushort Index; //Field offset: 0x0
		public ushort Version; //Field offset: 0x2

		public TryFunction Function
		{
			 get { } //Length: 8
		}

		public AllocatorHandle Handle
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool IsAutoDispose
		{
			 get { } //Length: 192
		}

		public bool IsCustomAllocator
		{
			 get { } //Length: 16
		}

		internal bool IsInstalled
		{
			 get { } //Length: 192
		}

		internal TableEntry TableEntry
		{
			 get { } //Length: 152
		}

		public Allocator ToAllocator
		{
			 get { } //Length: 8
		}

		public int Value
		{
			 get { } //Length: 8
		}

		public Block AllocateBlock(int items) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private static void CheckAllocatedSuccessfully(int error) { }

		public int CompareTo(AllocatorHandle other) { }

		public void Dispose() { }

		public bool Equals(Allocator other) { }

		public bool Equals(AllocatorHandle other) { }

		public override bool Equals(object obj) { }

		public TryFunction get_Function() { }

		public AllocatorHandle get_Handle() { }

		public bool get_IsAutoDispose() { }

		public bool get_IsCustomAllocator() { }

		internal bool get_IsInstalled() { }

		internal TableEntry get_TableEntry() { }

		public Allocator get_ToAllocator() { }

		public int get_Value() { }

		public override int GetHashCode() { }

		internal void IncrementVersion() { }

		internal void Install(TableEntry tableEntry) { }

		public static bool op_Equality(AllocatorHandle lhs, AllocatorHandle rhs) { }

		public static bool op_GreaterThan(AllocatorHandle lhs, AllocatorHandle rhs) { }

		public static bool op_GreaterThanOrEqual(AllocatorHandle lhs, AllocatorHandle rhs) { }

		public static AllocatorHandle op_Implicit(Allocator a) { }

		public static bool op_Inequality(AllocatorHandle lhs, AllocatorHandle rhs) { }

		public static bool op_LessThan(AllocatorHandle lhs, AllocatorHandle rhs) { }

		public static bool op_LessThanOrEqual(AllocatorHandle lhs, AllocatorHandle rhs) { }

		internal void Rewind() { }

		public void set_Handle(AllocatorHandle value) { }

		public int Try(ref Block block) { }

		public int TryAllocateBlock(out Block block, int items) { }

	}

	internal struct Array16`1
	{
		internal T f0; //Field offset: 0x0
		internal T f1; //Field offset: 0x0
		internal T f2; //Field offset: 0x0
		internal T f3; //Field offset: 0x0
		internal T f4; //Field offset: 0x0
		internal T f5; //Field offset: 0x0
		internal T f6; //Field offset: 0x0
		internal T f7; //Field offset: 0x0
		internal T f8; //Field offset: 0x0
		internal T f9; //Field offset: 0x0
		internal T f10; //Field offset: 0x0
		internal T f11; //Field offset: 0x0
		internal T f12; //Field offset: 0x0
		internal T f13; //Field offset: 0x0
		internal T f14; //Field offset: 0x0
		internal T f15; //Field offset: 0x0

	}

	internal struct Array256`1
	{
		internal Array16<T> f0; //Field offset: 0x0
		internal Array16<T> f1; //Field offset: 0x0
		internal Array16<T> f2; //Field offset: 0x0
		internal Array16<T> f3; //Field offset: 0x0
		internal Array16<T> f4; //Field offset: 0x0
		internal Array16<T> f5; //Field offset: 0x0
		internal Array16<T> f6; //Field offset: 0x0
		internal Array16<T> f7; //Field offset: 0x0
		internal Array16<T> f8; //Field offset: 0x0
		internal Array16<T> f9; //Field offset: 0x0
		internal Array16<T> f10; //Field offset: 0x0
		internal Array16<T> f11; //Field offset: 0x0
		internal Array16<T> f12; //Field offset: 0x0
		internal Array16<T> f13; //Field offset: 0x0
		internal Array16<T> f14; //Field offset: 0x0
		internal Array16<T> f15; //Field offset: 0x0

	}

	internal struct Array32768`1 : T
	{
		internal Array4096<T> f0; //Field offset: 0x0
		internal Array4096<T> f1; //Field offset: 0x0
		internal Array4096<T> f2; //Field offset: 0x0
		internal Array4096<T> f3; //Field offset: 0x0
		internal Array4096<T> f4; //Field offset: 0x0
		internal Array4096<T> f5; //Field offset: 0x0
		internal Array4096<T> f6; //Field offset: 0x0
		internal Array4096<T> f7; //Field offset: 0x0

		public int Length
		{
			 get { } //Length: 8
			 set { } //Length: 4
		}

		public T ElementAt(int index) { }

		public int get_Length() { }

		public void set_Length(int value) { }

	}

	internal struct Array4096`1
	{
		internal Array256<T> f0; //Field offset: 0x0
		internal Array256<T> f1; //Field offset: 0x0
		internal Array256<T> f2; //Field offset: 0x0
		internal Array256<T> f3; //Field offset: 0x0
		internal Array256<T> f4; //Field offset: 0x0
		internal Array256<T> f5; //Field offset: 0x0
		internal Array256<T> f6; //Field offset: 0x0
		internal Array256<T> f7; //Field offset: 0x0
		internal Array256<T> f8; //Field offset: 0x0
		internal Array256<T> f9; //Field offset: 0x0
		internal Array256<T> f10; //Field offset: 0x0
		internal Array256<T> f11; //Field offset: 0x0
		internal Array256<T> f12; //Field offset: 0x0
		internal Array256<T> f13; //Field offset: 0x0
		internal Array256<T> f14; //Field offset: 0x0
		internal Array256<T> f15; //Field offset: 0x0

	}

	public struct Block : T
	{
		public Range Range; //Field offset: 0x0
		public int BytesPerItem; //Field offset: 0x10
		public int AllocatedItems; //Field offset: 0x14
		public byte Log2Alignment; //Field offset: 0x18
		public byte Padding0; //Field offset: 0x19
		public ushort Padding1; //Field offset: 0x1A
		public uint Padding2; //Field offset: 0x1C

		public int Alignment
		{
			 get { } //Length: 16
			 set { } //Length: 60
		}

		public long AllocatedBytes
		{
			 get { } //Length: 12
		}

		public long Bytes
		{
			 get { } //Length: 16
		}

		public void Allocate() { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckFailedToAllocate(int error) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckFailedToFree(int error) { }

		public void Dispose() { }

		public void Free() { }

		public int get_Alignment() { }

		public long get_AllocatedBytes() { }

		public long get_Bytes() { }

		public void set_Alignment(int value) { }

		public int TryAllocate() { }

		public int TryFree() { }

	}

	public struct BlockHandle
	{
		public ushort Value; //Field offset: 0x0

	}

	public interface IAllocator : FixedList64Bytes<T>
	{

		public TryFunction Function
		{
			 get { } //Length: 0
		}

		public AllocatorHandle Handle
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public bool IsAutoDispose
		{
			 get { } //Length: 8
		}

		public bool IsCustomAllocator
		{
			 get { } //Length: 0
		}

		public Allocator ToAllocator
		{
			 get { } //Length: 0
		}

		public TryFunction get_Function() { }

		public AllocatorHandle get_Handle() { }

		public bool get_IsAutoDispose() { }

		public bool get_IsCustomAllocator() { }

		public Allocator get_ToAllocator() { }

		public void set_Handle(AllocatorHandle value) { }

		public int Try(ref Block block) { }

	}

	internal sealed class IsAutoDispose
	{
		internal static readonly SharedStatic<Long1024> Ref; //Field offset: 0x0

		private static IsAutoDispose() { }

		public IsAutoDispose() { }

	}

	internal static class Managed
	{
		internal static TryFunction[] TryFunctionDelegates; //Field offset: 0x0

		private static Managed() { }

		[ExcludeFromBurstCompatTesting("Uses managed delegate")]
		public static void RegisterDelegate(int index, TryFunction function) { }

		[ExcludeFromBurstCompatTesting("Uses managed delegate")]
		public static void UnregisterDelegate(int index) { }

	}

	public struct Range : FixedList64Bytes<T>
	{
		public nint Pointer; //Field offset: 0x0
		public int Items; //Field offset: 0x8
		public AllocatorHandle Allocator; //Field offset: 0xC

		public void Dispose() { }

	}

	internal sealed class SharedStatics
	{
		internal sealed class IsInstalled
		{
			internal static readonly SharedStatic<Long1024> Ref; //Field offset: 0x0

			private static IsInstalled() { }

			public IsInstalled() { }

		}

		internal sealed class TableEntry
		{
			internal static readonly SharedStatic<Array32768<TableEntry>> Ref; //Field offset: 0x0

			private static TableEntry() { }

			public TableEntry() { }

		}

		internal static class Try_000000B9$BurstDirectCall
		{
			private static nint Pointer; //Field offset: 0x0

			private static nint GetFunctionPointer() { }

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

			public static int Invoke(nint allocatorState, ref Block block) { }

		}


		public SharedStatics() { }

	}

	[BurstCompile]
	internal struct SlabAllocator : T, FixedList64Bytes<T>
	{
		internal static class Try_000000AB$BurstDirectCall
		{
			private static nint Pointer; //Field offset: 0x0

			private static nint GetFunctionPointer() { }

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

			public static int Invoke(nint allocatorState, ref Block block) { }

		}

		[UnmanagedFunctionPointer(2)]
		internal delegate Try_000000B9$PostfixBurstDelegate
		{

			public Try_000000B9$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

			public virtual IAsyncResult BeginInvoke(nint allocatorState, ref Block block, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

			public virtual int EndInvoke(IAsyncResult unnamed_param_0) { }

			public virtual int Invoke(nint allocatorState, ref Block block) { }

		}

		internal AllocatorHandle m_handle; //Field offset: 0x0
		internal Block Storage; //Field offset: 0x8
		internal int Log2SlabSizeInBytes; //Field offset: 0x28
		internal FixedList4096Bytes<int> Occupied; //Field offset: 0x30
		internal long budgetInBytes; //Field offset: 0x1030
		internal long allocatedBytes; //Field offset: 0x1038

		public long AllocatedBytes
		{
			 get { } //Length: 8
		}

		public long BudgetInBytes
		{
			 get { } //Length: 8
		}

		public TryFunction Function
		{
			 get { } //Length: 108
		}

		public AllocatorHandle Handle
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool IsCustomAllocator
		{
			 get { } //Length: 16
		}

		internal int Slabs
		{
			 get { } //Length: 24
		}

		internal int SlabSizeInBytes
		{
			 get { } //Length: 16
			 set { } //Length: 64
		}

		public Allocator ToAllocator
		{
			 get { } //Length: 8
		}

		public void Dispose() { }

		public long get_AllocatedBytes() { }

		public long get_BudgetInBytes() { }

		public TryFunction get_Function() { }

		public AllocatorHandle get_Handle() { }

		public bool get_IsCustomAllocator() { }

		internal int get_Slabs() { }

		internal int get_SlabSizeInBytes() { }

		public Allocator get_ToAllocator() { }

		internal void Initialize(Block storage, int slabSizeInBytes, long budget) { }

		public void set_Handle(AllocatorHandle value) { }

		internal void set_SlabSizeInBytes(int value) { }

		public int Try(ref Block block) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(TryFunction))]
		public static int Try(nint allocatorState, ref Block block) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(TryFunction))]
		internal static int Try$BurstManaged(nint allocatorState, ref Block block) { }

	}

	[BurstCompile]
	internal struct StackAllocator : T, FixedList64Bytes<T>
	{
		internal struct JobParallelForDeferProducer`1
		{
			internal struct JobParallelForBatchProducer`1
			{
				internal struct JobFilterProducer`1
				{
					public delegate EarlyInitFunction
					{

						public EarlyInitFunction(object object, nint method) { }

						public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

						public virtual void EndInvoke(IAsyncResult result) { }

						public virtual void Invoke() { }

					}

					public struct JobWrapper
					{
						[NativeDisableParallelForRestriction]
						public NativeList<int> outputIndices; //Field offset: 0x0
						public int appendCount; //Field offset: 0x0
						public T JobData; //Field offset: 0x0

					}

					internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

					private static JobFilterProducer`1() { }

					public static void Execute(ref JobWrapper<T> jobWrapper, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

					public static void ExecuteAppend(ref JobWrapper<T> jobWrapper, nint bufferRangePatchData) { }

					public static void ExecuteFilter(ref JobWrapper<T> jobWrapper, nint bufferRangePatchData) { }

					[BurstDiscard]
					internal static void Initialize() { }

				}

				internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

				private static JobParallelForBatchProducer`1() { }

				public static void Execute(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

				[BurstDiscard]
				internal static void Initialize() { }

			}

			internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

			private static JobParallelForDeferProducer`1() { }

			public static void Execute(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

			[BurstDiscard]
			internal static void Initialize() { }

		}

		[UnmanagedFunctionPointer(2)]
		internal delegate Try_000000AB$PostfixBurstDelegate
		{

			public Try_000000AB$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

			public virtual IAsyncResult BeginInvoke(nint allocatorState, ref Block block, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

			public virtual int EndInvoke(IAsyncResult unnamed_param_0) { }

			public virtual int Invoke(nint allocatorState, ref Block block) { }

		}

		internal AllocatorHandle m_handle; //Field offset: 0x0
		internal Block m_storage; //Field offset: 0x8
		internal long m_top; //Field offset: 0x28

		public TryFunction Function
		{
			 get { } //Length: 108
		}

		public AllocatorHandle Handle
		{
			 get { } //Length: 8
			 set { } //Length: 8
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

		public TryFunction get_Function() { }

		public AllocatorHandle get_Handle() { }

		public bool get_IsCustomAllocator() { }

		public Allocator get_ToAllocator() { }

		public void Initialize(Block storage) { }

		public void set_Handle(AllocatorHandle value) { }

		public int Try(ref Block block) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(TryFunction))]
		public static int Try(nint allocatorState, ref Block block) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(TryFunction))]
		internal static int Try$BurstManaged(nint allocatorState, ref Block block) { }

	}

	internal struct TableEntry
	{
		internal nint function; //Field offset: 0x0
		internal nint state; //Field offset: 0x8

	}

	[UnmanagedFunctionPointer(2)]
	public delegate TryFunction
	{

		public TryFunction(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint allocatorState, ref Block block, AsyncCallback callback, object object) { }

		public virtual int EndInvoke(ref Block block, IAsyncResult result) { }

		public virtual int Invoke(nint allocatorState, ref Block block) { }

	}

	public static readonly AllocatorHandle Invalid; //Field offset: 0x0
	public const int kErrorNone = null; //Field offset: 0x0
	public const int kErrorBufferOverflow = null; //Field offset: 0x0
	public const ushort FirstUserIndex = null; //Field offset: 0x0
	public const ushort MaxNumCustomAllocators = null; //Field offset: 0x0
	public static readonly AllocatorHandle None; //Field offset: 0x4
	public static readonly AllocatorHandle Temp; //Field offset: 0x8
	public static readonly AllocatorHandle TempJob; //Field offset: 0xC
	public static readonly AllocatorHandle Persistent; //Field offset: 0x10
	public static readonly AllocatorHandle AudioKernel; //Field offset: 0x14
	internal static readonly ushort NumGlobalScratchAllocators; //Field offset: 0x18
	internal static readonly ushort MaxNumGlobalAllocators; //Field offset: 0x1A
	internal static readonly uint GlobalAllocatorBaseIndex; //Field offset: 0x1C
	internal static readonly uint FirstGlobalScratchpadAllocatorIndex; //Field offset: 0x20

	private static AllocatorManager() { }

	[Extension]
	public static void* Allocate(ref T t, int sizeOf, int alignOf, int items = null) { }

	[Extension]
	internal static U* Allocate(ref T t, U u, int items) { }

	public static T* Allocate(AllocatorHandle handle, int items = null) { }

	public static void* Allocate(AllocatorHandle handle, int itemSizeInBytes, int alignmentInBytes, int items = null) { }

	private static int allocate_block(ref Block block) { }

	[Extension]
	internal static Block AllocateBlock(ref T t, int sizeOf, int alignOf, int items) { }

	[Extension]
	internal static Block AllocateBlock(ref T t, U u, int items) { }

	[Extension]
	internal static void* AllocateStruct(ref T t, U u, int items) { }

	[BurstDiscard]
	private static void CheckDelegate(ref bool useDelegate) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckFailedToAllocate(int error) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckFailedToFree(int error) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckValid(AllocatorHandle handle) { }

	public static AllocatorHandle ConvertToAllocatorHandle(Allocator a) { }

	[ExcludeFromBurstCompatTesting("Register uses managed delegate")]
	internal static T CreateAllocator(AllocatorHandle backingAllocator, bool isGlobal = null, int globalIndex = null) { }

	[ExcludeFromBurstCompatTesting("Registration uses managed delegates")]
	[Extension]
	internal static void DestroyAllocator(ref T t, AllocatorHandle backingAllocator) { }

	[BurstDiscard]
	private static void forward_mono_allocate_block(ref Block block, ref int error) { }

	[Extension]
	internal static void Free(ref T t, void* pointer, int sizeOf, int alignOf, int items) { }

	[Extension]
	internal static void Free(ref T t, U* pointer, int items) { }

	public static void Free(AllocatorHandle handle, void* pointer, int itemSizeInBytes, int alignmentInBytes, int items = null) { }

	public static void Free(AllocatorHandle handle, T* pointer, int items = null) { }

	public static void Free(AllocatorHandle handle, void* pointer) { }

	[Extension]
	internal static void FreeBlock(ref T t, ref Block block) { }

	public static void Initialize() { }

	internal static void Install(AllocatorHandle handle, nint allocatorState, FunctionPointer<TryFunction> functionPointer, TryFunction function, bool IsAutoDispose = null) { }

	internal static void Install(AllocatorHandle handle, nint allocatorState, TryFunction function) { }

	internal static bool IsCustomAllocator(AllocatorHandle allocator) { }

	internal static Allocator LegacyOf(AllocatorHandle handle) { }

	internal static AllocatorHandle Register(nint allocatorState, FunctionPointer<TryFunction> functionPointer, bool IsAutoDispose = null, bool isGlobal = null, int globalIndex = null) { }

	[ExcludeFromBurstCompatTesting("Uses managed delegate")]
	[Extension]
	public static void Register(ref T t, bool IsAutoDispose = null, bool isGlobal = null, int globalIndex = null) { }

	public static void Shutdown() { }

	public static int Try(ref Block block) { }

	private static int TryLegacy(ref Block block) { }

	[Extension]
	public static void UnmanagedUnregister(ref T t) { }

	[ExcludeFromBurstCompatTesting("Uses managed delegate")]
	[Extension]
	public static void Unregister(ref T t) { }

	private static bool UseDelegate() { }

}

