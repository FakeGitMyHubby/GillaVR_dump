namespace Unity.Scripting;

internal class SortedSubsystemGroup`2
{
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

	private class SubsystemEntry
	{
		private readonly string <Name>k__BackingField; //Field offset: 0x0
		private readonly TResult <InitDelegate>k__BackingField; //Field offset: 0x0
		private readonly T <CleanupDelegate>k__BackingField; //Field offset: 0x0
		private readonly string[] <Dependencies>k__BackingField; //Field offset: 0x0

		public T CleanupDelegate
		{
			 get { } //Length: 8
		}

		public string[] Dependencies
		{
			 get { } //Length: 8
		}

		public TResult InitDelegate
		{
			 get { } //Length: 8
		}

		public string Name
		{
			 get { } //Length: 8
		}

		public SubsystemEntry(string name, TResult initDelegate, T cleanupDelegate, string[] dependencies) { }

		public T get_CleanupDelegate() { }

		public string[] get_Dependencies() { }

		public TResult get_InitDelegate() { }

		public string get_Name() { }

	}

	private readonly Dictionary<string, SubsystemEntry<TInitDelegate, TCleanupDelegate>> m_Subsystems; //Field offset: 0x0
	private TInitDelegate[] m_InitDelegates; //Field offset: 0x0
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

	public void RegisterSubsystem(string name, TInitDelegate initDelegate, TCleanupDelegate cleanupDelegate, string[] dependencies) { }

	private void SortAndFreeze() { }

	private SubsystemEntry<TInitDelegate, TCleanupDelegate>[] TopologicalSort() { }

	private void Visit(SubsystemEntry<TInitDelegate, TCleanupDelegate> subsystem, HashSet<string> visited, List<SubsystemEntry<TInitDelegate, TCleanupDelegate>> sorted, HashSet<string> pendingDependencies) { }

}

