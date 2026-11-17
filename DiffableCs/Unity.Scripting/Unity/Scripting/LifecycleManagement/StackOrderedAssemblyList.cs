namespace Unity.Scripting.LifecycleManagement;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class StackOrderedAssemblyList : T, IEquatable<T>, T, IEquatable<T>, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TValue, TScope> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<TValue> <>9__4_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TValue <.ctor>b__4_0() { }

	}

	private int _count; //Field offset: 0x10
	private readonly List<OrderedAssemblyList> _assemblyStacks; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 8
	}

	public Assembly Item
	{
		 get { } //Length: 592
	}

	public int StackCount
	{
		 get { } //Length: 72
	}

	public StackOrderedAssemblyList() { }

	public void Clear() { }

	public bool Contains(string assemblyName) { }

	public int get_Count() { }

	public Assembly get_Item(int index) { }

	public int get_StackCount() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__11))]
	public IEnumerator<Assembly> GetEnumerator() { }

	public void PopStack() { }

	public void PushStack(OrderedAssemblyList assemblies) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetAssembly(string assemblyName, out Assembly assembly) { }

}

