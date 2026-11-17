namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
internal struct Memory
{
	[GenerateTestsForBurstCompatibility]
	internal struct Array
	{

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static T* Allocate(long count, AllocatorHandle allocator) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static T* Allocate(long count, MemoryLabel label) { }

		private static void* CustomResize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static void Free(T* pointer, long count, AllocatorHandle allocator) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static void Free(T* pointer, long count, MemoryLabel label) { }

		private static bool IsCustom(AllocatorHandle allocator) { }

		internal static void* Resize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

		internal static void* Resize(void* oldPointer, long oldCount, long newCount, MemoryLabel label, long size, int align) { }

		private static void* Resize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, MemoryLabel label, long size, int align) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static T* Resize(T* oldPointer, long oldCount, long newCount, AllocatorHandle allocator) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static T* Resize(T* oldPointer, long oldCount, long newCount, MemoryLabel label) { }

	}

	[GenerateTestsForBurstCompatibility]
	internal struct Unmanaged
	{
		public enum BurstCompatibleCompileTarget : int
		{
			Player = null,
			Editor = null,
			PlayerAndEditor = null,
		}


		internal static void* Allocate(long size, int align, AllocatorHandle allocator) { }

		internal static void* Allocate(long size, int align, MemoryLabel label) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static T* Allocate(AllocatorHandle allocator) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static T* Allocate(MemoryLabel label) { }

		internal static void Free(void* pointer, AllocatorHandle allocator) { }

		internal static void Free(void* pointer, MemoryLabel label) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static void Free(T* pointer, AllocatorHandle allocator) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static void Free(T* pointer, MemoryLabel label) { }

	}

	internal const long k_MaximumRamSizeInBytes = null; //Field offset: 0x0

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	internal static void CheckByteCountIsReasonable(long size) { }

}

