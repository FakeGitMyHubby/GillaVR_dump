namespace Unity.Scripting.LifecycleManagement;

internal sealed class StackOrderedAssemblyList : PlayFabRequestEvent<LinkGameCenterAccountRequest>, T, PlayFabRequestEvent<LinkGoogleAccountRequest>, T, PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest>
{
	private sealed class <>c
	{
		public static readonly <>c<T, T> <>9; //Field offset: 0x0
		public static Func<T> <>9__4_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <.ctor>b__4_0() { }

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

	public IEnumerator<Assembly> GetEnumerator() { }

	public void PopStack() { }

	public void PushStack(OrderedAssemblyList assemblies) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetAssembly(string assemblyName, out Assembly assembly) { }

}

