namespace System.Net;

internal static class ContextFlagsAdapterPal
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ContextCallback <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Complete>b__17_0(object s) { }

	}

	private static readonly ContextFlagMapping[] s_contextFlagMapping; //Field offset: 0x0

	private static ContextFlagsAdapterPal() { }

	internal static ContextFlagsPal GetContextFlagsPalFromInterop(GssFlags gssFlags, bool isServer) { }

	internal static GssFlags GetInteropFromContextFlagsPal(ContextFlagsPal flags, bool isServer) { }

}

