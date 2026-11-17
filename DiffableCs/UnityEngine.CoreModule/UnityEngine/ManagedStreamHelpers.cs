namespace UnityEngine;

internal static class ManagedStreamHelpers
{

	[RequiredByNativeCode]
	internal static void ManagedStreamLength(Stream stream, nint returnValueAddress) { }

	[RequiredByNativeCode]
	internal static void ManagedStreamRead(Span<byte> buffer, Stream stream, nint returnValueAddress) { }

	[RequiredByNativeCode]
	internal static void ManagedStreamSeek(long offset, uint origin, Stream stream, nint returnValueAddress) { }

	internal static void ValidateLoadFromStream(Stream stream) { }

}

