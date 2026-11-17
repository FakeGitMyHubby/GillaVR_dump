namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsMask : T, IEquatable<T>
{
	public class LayerNames : T
	{
		[SerializeField]
		internal string[] m_Names; //Field offset: 0x10
		private Dictionary<string, int> m_NameMap; //Field offset: 0x18

		internal static LayerNames DefaultLayerNames
		{
			 get { } //Length: 220
		}

		private Dictionary<string, int> NameMap
		{
			 get { } //Length: 136
		}

		private string[] Names
		{
			 get { } //Length: 116
		}

		public LayerNames() { }

		internal static LayerNames get_DefaultLayerNames() { }

		private Dictionary<string, int> get_NameMap() { }

		private string[] get_Names() { }

		public void OnAfterDeserialize() { }

		public void OnBeforeSerialize() { }

	}

	public static readonly PhysicsMask None; //Field offset: 0x0
	public static readonly PhysicsMask One; //Field offset: 0x8
	public static readonly PhysicsMask All; //Field offset: 0x10
	public ulong bitMask; //Field offset: 0x0

	private static PhysicsMask() { }

	[IsReadOnly]
	public IEnumerator<int> GetEnumerator() { }

	public static ulong op_Implicit(PhysicsMask bitMask) { }

	[IsReadOnly]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[IsReadOnly]
	public override string ToString() { }

}

