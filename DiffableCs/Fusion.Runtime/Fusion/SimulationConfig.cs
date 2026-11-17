namespace Fusion;

public class SimulationConfig : T
{
	public enum DataConsistency : int
	{
		Full = null,
		Eventual = null,
	}

	public enum InputTransferModes : int
	{
		Redundancy = null,
		RedundancyUncompressed = null,
		LatestState = null,
	}

	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	internal class List : T, Action<Reply>
	{
		[CompilerGenerated]
		private sealed class <get_Connections>d__165 : Action<Panel>, T, Action<Widget>, T, Action<Widget>
		{
			private int <>1__state; //Field offset: 0x10
			private SimulationConnection <>2__current; //Field offset: 0x18
			private int <>l__initialThreadId; //Field offset: 0x20
			public Simulation <>4__this; //Field offset: 0x28
			private Enumerator<int, SimulationConnection> <>s__1; //Field offset: 0x30
			private SimulationConnection <value>5__2; //Field offset: 0x48

			private SimulationConnection System.Collections.Generic.IEnumerator<Fusion.SimulationConnection>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			[DebuggerHidden]
			public <get_Connections>d__165(int <>1__state) { }

			private void <>m__Finally1() { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private IEnumerator<SimulationConnection> System.Collections.Generic.IEnumerable<Fusion.SimulationConnection>.GetEnumerator() { }

			[DebuggerHidden]
			private SimulationConnection System.Collections.Generic.IEnumerator<Fusion.SimulationConnection>.get_Current() { }

			[DebuggerHidden]
			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		private int _count; //Field offset: 0x10
		public SimulationHistoryEntry Head; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsEmpty
		{
			 get { } //Length: 16
		}

		public SimulationHistoryEntry Tail
		{
			 get { } //Length: 24
		}

		public List() { }

		public void AddFirst(SimulationHistoryEntry item) { }

		public void AddLast(SimulationHistoryEntry item) { }

		private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

		public int get_Count() { }

		public bool get_IsEmpty() { }

		public SimulationHistoryEntry get_Tail() { }

		public bool IsInListSlow(SimulationHistoryEntry item) { }

		public SimulationHistoryEntry Next(SimulationHistoryEntry item) { }

		public SimulationHistoryEntry Prev(SimulationHistoryEntry item) { }

		public bool Remove(SimulationHistoryEntry item) { }

		public SimulationHistoryEntry RemoveFirst() { }

		public SimulationHistoryEntry[] ToArray() { }

		public bool TryPeekFirst(out SimulationHistoryEntry result) { }

		public bool TryRemoveFirst(out SimulationHistoryEntry result) { }

		private void ValidateNodeClear(SimulationHistoryEntry item) { }

		private void ValidateNodeSet(SimulationHistoryEntry item) { }

	}

	[HideInInspector]
	[InlineHelp]
	public int InputDataWordCount; //Field offset: 0x10
	[InlineHelp]
	public ReplicationFeatures ReplicationFeatures; //Field offset: 0x14
	[DrawIf("ReplicationFeatures", 2, 0, 0, Hide = True)]
	public InterestManagementConfig InterestManagementConfig; //Field offset: 0x18
	[FormerlySerializedAs("inputTransferMode")]
	[InlineHelp]
	public InputTransferModes InputTransferMode; //Field offset: 0x20
	public DataConsistency ObjectDataConsistency; //Field offset: 0x24
	[InlineHelp]
	public SimulationTimeMode SimulationUpdateTimeMode; //Field offset: 0x28
	[FormerlySerializedAs("DefaultPlayerCount")]
	[FormerlySerializedAs("DefaultPlayers")]
	[FormerlySerializedAs("Players")]
	[InlineHelp]
	[RangeEx(1, 255)]
	[Unit(0)]
	public int PlayerCount; //Field offset: 0x2C
	[InlineHelp]
	public Selection TickRateSelection; //Field offset: 0x30
	public Topologies Topology; //Field offset: 0x40
	public bool HostMigration; //Field offset: 0x44
	internal bool EnableSerializers; //Field offset: 0x45

	public bool AreaOfInterestEnabled
	{
		 get { } //Length: 12
	}

	public int InputTotalWordCount
	{
		 get { } //Length: 12
	}

	public SimulationConfig() { }

	internal SimulationConfig Copy() { }

	public bool get_AreaOfInterestEnabled() { }

	public int get_InputTotalWordCount() { }

	internal SimulationConfig Init(Nullable<int> playerCountOverride, Nullable<int> inputWordCount) { }

	public void SanityCheck() { }

}

