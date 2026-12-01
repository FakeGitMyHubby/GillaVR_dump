namespace Fusion;

public class NetworkObjectBaker
{
	public struct _Indices
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Comparison<GameObject> <>9__8_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <GetRootGameObjectsInHierarchyOrder>b__8_0(GameObject a, GameObject b) { }

		}

		public <Value>e__FixedBuffer Value; //Field offset: 0x0

	}

	public struct Result
	{
		private readonly bool <HadChanges>k__BackingField; //Field offset: 0x0
		private readonly int <ObjectCount>k__BackingField; //Field offset: 0x4
		private readonly int <BehaviourCount>k__BackingField; //Field offset: 0x8

		public int BehaviourCount
		{
			 get { } //Length: 8
		}

		public bool HadChanges
		{
			 get { } //Length: 8
		}

		public int ObjectCount
		{
			 get { } //Length: 8
		}

		public Result(bool dirty, int objectCount, int behaviourCount) { }

		public int get_BehaviourCount() { }

		public bool get_HadChanges() { }

		public int get_ObjectCount() { }

	}

	public struct TransformPath
	{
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

	public sealed class TransformPathCache : List<GillaWaterBalloon>, T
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

