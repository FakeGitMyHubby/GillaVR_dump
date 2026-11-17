namespace UnityEngine;

[NativeHeader("Runtime/Mono/Coroutine.h")]
[RequiredByNativeCode]
public sealed class Coroutine : YieldInstruction
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Awaitable> <>9__77_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ObjectPool<Awaitable> <.cctor>b__77_0() { }

		internal Awaitable <.cctor>b__77_1() { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	private Coroutine() { }

	protected override void Finalize() { }

	[FreeFunction("Coroutine::CleanupCoroutineGC", True)]
	private static void ReleaseCoroutine(nint ptr) { }

}

