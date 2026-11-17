namespace System.Threading;

[ComVisible(False)]
public sealed class Semaphore : WaitHandle
{

	private static nint CreateSemaphore_icall(int initialCount, int maximumCount, char* name, int name_length, out int errorCode) { }

	internal static nint CreateSemaphore_internal(int initialCount, int maximumCount, string name, out int errorCode) { }

	internal static bool ReleaseSemaphore_internal(nint handle, int releaseCount, out int previousCount) { }

}

