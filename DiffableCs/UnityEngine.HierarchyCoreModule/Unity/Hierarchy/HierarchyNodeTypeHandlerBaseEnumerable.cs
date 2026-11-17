namespace Unity.Hierarchy;

[IsReadOnly]
public struct HierarchyNodeTypeHandlerBaseEnumerable
{
	private struct ConstructorScope : IEquatable<DepthState>
	{
		[NoAutoStaticsCleanup]
		[ThreadStatic]
		private static nint m_Ptr; //Field offset: 0x80000000
		[NoAutoStaticsCleanup]
		[ThreadStatic]
		private static Hierarchy m_Hierarchy; //Field offset: 0x80000008
		[NoAutoStaticsCleanup]
		[ThreadStatic]
		private static HierarchyCommandList m_CommandList; //Field offset: 0x80000010

		private static HierarchyCommandList CommandList
		{
			 set { } //Length: 96
		}

		private static Hierarchy Hierarchy
		{
			 set { } //Length: 96
		}

		private static nint Ptr
		{
			 set { } //Length: 76
		}

		public ConstructorScope(nint nativePtr, Hierarchy hierarchy, HierarchyCommandList cmdList) { }

		public void Dispose() { }

		private static void set_CommandList(HierarchyCommandList value) { }

		private static void set_Hierarchy(Hierarchy value) { }

		private static void set_Ptr(nint value) { }

	}

	private readonly Hierarchy m_Hierarchy; //Field offset: 0x0

	internal HierarchyNodeTypeHandlerBaseEnumerable(Hierarchy hierarchy) { }

	public Enumerator GetEnumerator() { }

}

