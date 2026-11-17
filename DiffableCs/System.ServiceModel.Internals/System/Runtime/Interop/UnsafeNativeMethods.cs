namespace System.Runtime.Interop;

internal static class UnsafeNativeMethods
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <InitializeTracing>b__8_0() { }

	}

	public struct EventData
	{
		internal ulong DataPointer; //Field offset: 0x0
		internal uint Size; //Field offset: 0x8
		internal int Reserved; //Field offset: 0xC

	}


	internal static uint EventActivityIdControl(in int ControlCode, out Guid ActivityId) { }

	internal static bool EventEnabled(in long registrationHandle, in EventDescriptor eventDescriptor) { }

	internal static uint EventRegister(in Guid providerId, in EtwEnableCallback enableCallback, in void* callbackContext, out long registrationHandle) { }

	internal static uint EventUnregister(in long registrationHandle) { }

	internal static uint EventWrite(in long registrationHandle, in EventDescriptor eventDescriptor, in uint userDataCount, in EventData* userData) { }

	internal static SafeEventLogWriteHandle RegisterEventSource(string uncServerName, string sourceName) { }

	internal static bool ReportEvent(SafeHandle hEventLog, ushort type, ushort category, uint eventID, byte[] userSID, ushort numStrings, uint dataLen, HandleRef strings, byte[] rawData) { }

}

