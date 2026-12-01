namespace Fusion;

public static class LogUtils
{
	private sealed class <>c__DisplayClass9_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal void <Log>b__0() { }

	}

	public struct DumpDeferredPtr`1
	{
		private readonly T* <ptr>P; //Field offset: 0x0

		public DumpDeferredPtr`1(T* ptr) { }

		public override string ToString() { }

	}

	public struct DumpDeferredStruct`1
	{
		private readonly T <obj>P; //Field offset: 0x0

		public DumpDeferredStruct`1(T obj) { }

		public override string ToString() { }

	}


	public static DumpDeferredPtr<T> GetDump(T* ptr) { }

	public static DumpDeferredPtr<T> GetDump(in T obj) { }

	public static DumpDeferredClass GetDump(T obj) { }

}

