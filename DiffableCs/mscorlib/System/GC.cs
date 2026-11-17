namespace System;

public static class GC
{
	internal static readonly object EPHEMERON_TOMBSTONE; //Field offset: 0x0

	private static void _ReRegisterForFinalize(object o) { }

	[ReliabilityContract(3, 2)]
	private static void _SuppressFinalize(object o) { }

	private static GC() { }

	public static void Collect(int generation, GCCollectionMode mode, bool blocking) { }

	public static void Collect(int generation, GCCollectionMode mode) { }

	public static void Collect(int generation, GCCollectionMode mode, bool blocking, bool compacting) { }

	public static void Collect(int generation) { }

	[ReliabilityContract(3, 2)]
	public static int CollectionCount(int generation) { }

	private static object get_ephemeron_tombstone() { }

	private static int GetCollectionCount(int generation) { }

	internal static void GetMemoryInfo(out uint highMemLoadThreshold, out ulong totalPhysicalMem, out uint lastRecordedMemLoad, out nuint lastRecordedHeapSize, out nuint lastRecordedFragmentation) { }

	public static long GetTotalMemory(bool forceFullCollection) { }

	private static void InternalCollect(int generation) { }

	[ReliabilityContract(3, 2)]
	public static void KeepAlive(object obj) { }

	internal static void register_ephemeron_array(Ephemeron[] array) { }

	public static void ReRegisterForFinalize(object obj) { }

	[ReliabilityContract(3, 2)]
	public static void SuppressFinalize(object obj) { }

}

