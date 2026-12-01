namespace Unity.Collections;

internal struct Memory
{
	internal struct Array
	{

		internal static T* Allocate(long count, AllocatorHandle allocator) { }

		internal static T* Allocate(long count, MemoryLabel label) { }

		private static void* CustomResize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

		internal static void Free(T* pointer, long count, AllocatorHandle allocator) { }

		internal static void Free(T* pointer, long count, MemoryLabel label) { }

		private static bool IsCustom(AllocatorHandle allocator) { }

		internal static void* Resize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

		internal static void* Resize(void* oldPointer, long oldCount, long newCount, MemoryLabel label, long size, int align) { }

		private static void* Resize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, MemoryLabel label, long size, int align) { }

		internal static T* Resize(T* oldPointer, long oldCount, long newCount, AllocatorHandle allocator) { }

		internal static T* Resize(T* oldPointer, long oldCount, long newCount, MemoryLabel label) { }

	}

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

		internal static T* Allocate(AllocatorHandle allocator) { }

		internal static T* Allocate(MemoryLabel label) { }

		internal static void Free(void* pointer, AllocatorHandle allocator) { }

		internal static void Free(void* pointer, MemoryLabel label) { }

		internal static void Free(T* pointer, AllocatorHandle allocator) { }

		internal static void Free(T* pointer, MemoryLabel label) { }

	}

	internal const long k_MaximumRamSizeInBytes = null; //Field offset: 0x0

	internal static void CheckByteCountIsReasonable(long size) { }

}

