namespace Fusion;

[GenerateIntrusiveLinkedList("_node", GenerateAsClass = True)]
public class SimulationInput
{
	public class Buffer
	{
		private readonly int _capacity; //Field offset: 0x10
		private readonly Dictionary<Tick, SimulationInput> _inputs; //Field offset: 0x18
		private readonly Dictionary<Tick, double> _insertTimes; //Field offset: 0x20
		private SimulationInputHeader _lastUsedInputHeader; //Field offset: 0x28

		public int Capacity
		{
			 get { } //Length: 8
		}

		public int Count
		{
			 get { } //Length: 80
		}

		public bool IsFull
		{
			 get { } //Length: 32
		}

		public Buffer(int capacity) { }

		public bool Add(SimulationInput input, Nullable<double> timeInserted = null) { }

		public void Clear() { }

		public bool Contains(Tick tick) { }

		public int CopySortedTo(SimulationInput[] array) { }

		public SimulationInput Get(Tick tick) { }

		public int get_Capacity() { }

		public int get_Count() { }

		public bool get_IsFull() { }

		public SimulationInputHeader GetLastUsedInputHeader() { }

		public bool Remove(Tick tick, out SimulationInput removed) { }

		public bool Remove(Tick tick, out SimulationInput removed, out Nullable<double> timeInserted) { }

		public bool TryGet(Tick tick, out SimulationInput input) { }

		public bool TryGet(Tick tick, out SimulationInput input, out Nullable<double> timeInserted) { }

	}

	private class DebuggerProxy
	{
		[DebuggerBrowsable(3)]
		public readonly SimulationInput[] Items; //Field offset: 0x10

		public DebuggerProxy(List list) { }

	}

	private int _sent; //Field offset: 0x10
	private bool _delayed; //Field offset: 0x14
	private bool _pooled; //Field offset: 0x15
	private PlayerRef _player; //Field offset: 0x16
	internal int* _ptr; //Field offset: 0x20
	private IntrusiveLinkedListNode<SimulationInput> _node; //Field offset: 0x28

	public int* Data
	{
		 get { } //Length: 96
	}

	internal bool Delayed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SimulationInputHeader Header
	{
		 get { } //Length: 92
	}

	public PlayerRef Player
	{
		 get { } //Length: 92
		 set { } //Length: 104
	}

	public int Sent
	{
		 get { } //Length: 92
		 set { } //Length: 104
	}

	public SimulationInput() { }

	public void Clear(int wordCount) { }

	public void CopyFrom(SimulationInput source, int wordCount) { }

	public int* get_Data() { }

	internal bool get_Delayed() { }

	public SimulationInputHeader get_Header() { }

	public PlayerRef get_Player() { }

	public int get_Sent() { }

	internal void PoolInit(Simulation simulation, SimulationConfig config) { }

	internal void PoolReset(Simulation simulation) { }

	internal void Serialize(SimulationInput previous, SimulationConfig config, WriteBuffer writer, ReadBuffer reader) { }

	internal void set_Delayed(bool value) { }

	public void set_Player(PlayerRef value) { }

	public void set_Sent(int value) { }

}

