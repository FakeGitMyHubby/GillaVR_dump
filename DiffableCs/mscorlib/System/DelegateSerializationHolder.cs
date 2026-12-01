namespace System;

internal class DelegateSerializationHolder : IComparer<TValue>, T
{
	private class WindowsConsole
	{
		public enum SpecialFolderOption : int
		{
			None = null,
			DoNotVerify = null,
			Create = null,
		}

		public static bool ctrlHandlerAdded; //Field offset: 0x0
		private static WindowsCancelHandler cancelHandler; //Field offset: 0x8

		private static WindowsConsole() { }

		private static bool DoWindowsConsoleCancelEvent(int keyCode) { }

		private static int GetConsoleCP() { }

		private static int GetConsoleOutputCP() { }

		public static int GetInputCodePage() { }

		public static int GetOutputCodePage() { }

	}

	private Delegate _delegate; //Field offset: 0x10

	private DelegateSerializationHolder(SerializationInfo info, StreamingContext ctx) { }

	public static void GetDelegateData(Delegate instance, SerializationInfo info, StreamingContext ctx) { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public object GetRealObject(StreamingContext context) { }

}

