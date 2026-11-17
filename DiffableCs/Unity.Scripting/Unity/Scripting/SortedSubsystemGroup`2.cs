namespace Unity.Scripting;

[Nullable(0)]
[NullableContext(1)]
internal class SortedSubsystemGroup`2
{
	[IsReadOnly]
	[Nullable(0)]
	[NullableContext(1)]
	public struct ProfilerMarker
	{
		internal readonly nint ptr; //Field offset: 0x0

		public ProfilerMarker(string name) { }

		public ProfilerAuto Auto() { }

		public ProfilerAuto Auto(string param) { }

		public void Begin() { }

		public void Begin(string param) { }

		public void End() { }

	}

	[Nullable(0)]
	private class SubsystemEntry
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[Nullable(2)]
		private readonly TInitDelegate <InitDelegate>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[Nullable(2)]
		private readonly TCleanupDelegate <CleanupDelegate>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string[] <Dependencies>k__BackingField; //Field offset: 0x0

		[Nullable(2)]
		public TCleanupDelegate CleanupDelegate
		{
			[CompilerGenerated]
			[NullableContext(2)]
			 get { } //Length: 8
		}

		public string[] Dependencies
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		[Nullable(2)]
		public TInitDelegate InitDelegate
		{
			[CompilerGenerated]
			[NullableContext(2)]
			 get { } //Length: 8
		}

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public SubsystemEntry(string name, TInitDelegate initDelegate, TCleanupDelegate cleanupDelegate, string[] dependencies) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public TCleanupDelegate get_CleanupDelegate() { }

		[CompilerGenerated]
		public string[] get_Dependencies() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public TInitDelegate get_InitDelegate() { }

		[CompilerGenerated]
		public string get_Name() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 0, 0})]
	private readonly Dictionary<string, SubsystemEntry<TInitDelegate, TCleanupDelegate>> m_Subsystems; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private TInitDelegate[] m_InitDelegates; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private TCleanupDelegate[] m_CleanupDelegates; //Field offset: 0x0

	private bool Frozen
	{
		 get { } //Length: 16
	}

	public TCleanupDelegate[] SortedCleanupCallbacks
	{
		 get { } //Length: 48
	}

	public TInitDelegate[] SortedInitCallbacks
	{
		 get { } //Length: 48
	}

	public SortedSubsystemGroup`2() { }

	private bool get_Frozen() { }

	public TCleanupDelegate[] get_SortedCleanupCallbacks() { }

	public TInitDelegate[] get_SortedInitCallbacks() { }

	[NullableContext(2)]
	public void RegisterSubsystem(string name, TInitDelegate initDelegate, TCleanupDelegate cleanupDelegate, string[] dependencies) { }

	private void SortAndFreeze() { }

	private SubsystemEntry<TInitDelegate, TCleanupDelegate>[] TopologicalSort() { }

	private void Visit(SubsystemEntry<TInitDelegate, TCleanupDelegate> subsystem, HashSet<string> visited, List<SubsystemEntry<TInitDelegate, TCleanupDelegate>> sorted, HashSet<string> pendingDependencies) { }

}

