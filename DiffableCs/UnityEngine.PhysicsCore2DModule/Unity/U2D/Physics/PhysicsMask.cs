namespace Unity.U2D.Physics;

public struct PhysicsMask : PlayFabRequestEvent<GetTransactionHistoryRequest>, T
{
	public class LayerNames : PlayFabRequestEvent<GetTelemetryKeyRequest>
	{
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

	public IEnumerator<int> GetEnumerator() { }

	public static ulong op_Implicit(PhysicsMask bitMask) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

}

