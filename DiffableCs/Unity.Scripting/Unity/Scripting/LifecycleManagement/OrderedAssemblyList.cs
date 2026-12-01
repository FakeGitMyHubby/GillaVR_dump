namespace Unity.Scripting.LifecycleManagement;

internal sealed class OrderedAssemblyList : PlayFabRequestEvent<LinkCustomIDRequest>, T, PlayFabRequestEvent<LinkCustomIDRequest>, T, PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest>
{
	private class OnceInScopeCleanup : ClassAutoCleanup
	{
		private readonly Action _toRun; //Field offset: 0x10
		private object _lock; //Field offset: 0x18
		private bool _hasRun; //Field offset: 0x20

		public OnceInScopeCleanup(Action toRun, Type scopeType) { }

		public override void Cleanup() { }

		public void Run() { }

	}

	private struct SortNode : T
	{
		public string AssemblyName; //Field offset: 0x0
		public Assembly Assembly; //Field offset: 0x8
		public int[] Dependencies; //Field offset: 0x10

		public SortNode() { }

		public int CompareTo(SortNode other) { }

	}

	private static readonly IComparer<SortNode> VersionLessComparer; //Field offset: 0x0
	private Assembly[] _assemblies; //Field offset: 0x10
	private readonly Dictionary<string, int> _assemblyLookup; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 24
	}

	internal bool IsPopulated
	{
		 get { } //Length: 16
	}

	public Assembly Item
	{
		 get { } //Length: 48
	}

	private static OrderedAssemblyList() { }

	public OrderedAssemblyList() { }

	public OrderedAssemblyList(IEnumerable<Assembly> assemblies) { }

	public bool Contains(string assemblyName) { }

	public bool Contains(AssemblyName assemblyName) { }

	public int get_Count() { }

	internal bool get_IsPopulated() { }

	public Assembly get_Item(int index) { }

	public IEnumerator<Assembly> GetEnumerator() { }

	private void Populate(IEnumerable<Assembly> assemblies) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private static void TopologicalSort(ref Assembly[] assemblies) { }

	private static void TopologicalSortRecursive(SortNode[] sortNodes, bool[] visitedNodes, int index, ref Assembly[] sortedNodes, ref int sortedCount) { }

	public bool TryGetAssembly(string assemblyName, out Assembly assembly) { }

	public bool TryGetAssembly(AssemblyName assemblyName, out Assembly assembly) { }

}

