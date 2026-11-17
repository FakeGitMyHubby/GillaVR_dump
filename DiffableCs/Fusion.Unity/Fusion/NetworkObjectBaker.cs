namespace Fusion;

public class NetworkObjectBaker
{
	public struct _Indices
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Comparison<GameObject> <>9__8_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <GetRootGameObjectsInHierarchyOrder>b__8_0(GameObject a, GameObject b) { }

		}

		[FixedBuffer(typeof(ushort), 10)]
		public <Value>e__FixedBuffer Value; //Field offset: 0x0

	}

	[IsReadOnly]
	public struct Result
	{
		[CompilerGenerated]
		private readonly bool <HadChanges>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly int <ObjectCount>k__BackingField; //Field offset: 0x4
		[CompilerGenerated]
		private readonly int <BehaviourCount>k__BackingField; //Field offset: 0x8

		public int BehaviourCount
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public bool HadChanges
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public int ObjectCount
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public Result(bool dirty, int objectCount, int behaviourCount) { }

		[CompilerGenerated]
		public int get_BehaviourCount() { }

		[CompilerGenerated]
		public bool get_HadChanges() { }

		[CompilerGenerated]
		public int get_ObjectCount() { }

	}

	[IsReadOnly]
	public struct TransformPath
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <Value>e__FixedBuffer
		{
			public ushort FixedElementField; //Field offset: 0x0

		}

		public const int MaxDepth = null; //Field offset: 0x0
		public readonly _Indices Indices; //Field offset: 0x0
		public readonly ushort Depth; //Field offset: 0x14
		public readonly ushort Next; //Field offset: 0x16

		internal TransformPath(ushort depth, ushort next, List<ushort> indices, int offset, int count) { }

		public override string ToString() { }

	}

	public sealed class TransformPathCache : T, Func<GillaSplashPool, List<Footprint>>
	{
		private Dictionary<Transform, TransformPath> _cache; //Field offset: 0x10
		private List<ushort> _siblingIndexStack; //Field offset: 0x18
		private List<TransformPath> _nexts; //Field offset: 0x20

		public TransformPathCache() { }

		public void Clear() { }

		public int Compare(TransformPath x, TransformPath y) { }

		private int CompareToDepthUnchecked(in TransformPath x, in TransformPath y, int depth) { }

		public TransformPath Create(Transform transform) { }

		public string Dump(in TransformPath x) { }

		private void Dump(in TransformPath x, StringBuilder builder) { }

		public bool Equals(TransformPath x, TransformPath y) { }

		public int GetHashCode(TransformPath obj) { }

		private int GetHashCode(in TransformPath path, int hash) { }

		public bool IsAncestorOf(in TransformPath x, in TransformPath y) { }

		public bool IsEqualOrAncestorOf(in TransformPath x, in TransformPath y) { }

	}

	private readonly List<NetworkObject> _allNetworkObjects; //Field offset: 0x10
	private readonly List<TransformPath> _networkObjectsPaths; //Field offset: 0x18
	private readonly List<SimulationBehaviour> _allSimulationBehaviours; //Field offset: 0x20
	private readonly TransformPathCache _pathCache; //Field offset: 0x28
	private readonly List<NetworkBehaviour> _arrayBufferNB; //Field offset: 0x30
	private readonly List<NetworkObject> _arrayBufferNO; //Field offset: 0x38

	public NetworkObjectBaker() { }

	public Result Bake(GameObject root) { }

	protected virtual uint GetSortKey(NetworkObject obj) { }

	protected virtual bool PostprocessBehaviour(SimulationBehaviour behaviour) { }

	private bool Set(MonoBehaviour host, ref T field, T value) { }

	private bool Set(MonoBehaviour host, ref T[] field, List<T> value) { }

	protected virtual void SetDirty(MonoBehaviour obj) { }

	protected virtual bool TryGetExecutionOrder(MonoBehaviour obj, out int order) { }

}

