namespace Fusion;

internal static class BehaviourUtils
{
	public struct DeferredJoin
	{
		public IEnumerable _enumerable; //Field offset: 0x0

		[IsReadOnly]
		public override string ToString() { }

	}

	internal class HitboxComparerZ : T
	{

		public HitboxComparerZ() { }

		public int Compare(HitboxRoot a, HitboxRoot b) { }

	}


	public static NameDeferred GetName(Behaviour obj) { }

	[ContractAnnotation("obj:null=>false")]
	public static bool IsAlive(NetworkRunner obj) { }

	[ContractAnnotation("obj:null=>false")]
	public static bool IsAlive(SimulationBehaviour obj) { }

	[ContractAnnotation("obj:null=>false")]
	public static bool IsAlive(NetworkObject obj) { }

	[ContractAnnotation("obj:null=>true")]
	public static bool IsNotAlive(NetworkRunner obj) { }

	[ContractAnnotation("obj:null=>true")]
	public static bool IsNotAlive(SimulationBehaviour obj) { }

	[ContractAnnotation("obj:null=>true")]
	public static bool IsNotAlive(NetworkObject obj) { }

	[ContractAnnotation("obj:null=>false")]
	public static bool IsNotNull(Behaviour obj) { }

	[ContractAnnotation("obj:null=>true")]
	public static bool IsNull(Behaviour obj) { }

	public static bool IsSame(Behaviour a, Behaviour b) { }

	public static bool IsSameNotNull(Behaviour a, Behaviour b) { }

	public static DeferredJoin Join(IEnumerable objects) { }

}

