namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ScopedLazy`2 : ClassAutoCleanup
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__21_0(SortNode a, SortNode b) { }

	}

	[Nullable(2)]
	private TValue _data; //Field offset: 0x0
	private readonly Func<TValue> _factory; //Field offset: 0x0
	private readonly bool _checkScopeActive; //Field offset: 0x0

	public TValue Value
	{
		 get { } //Length: 76
	}

	public ScopedLazy`2(Func<TValue> factory, bool checkScopeActive = null) { }

	public ScopedLazy`2(bool checkScopeActive = null) { }

	public override void Cleanup() { }

	public TValue get_Value() { }

}

