namespace UnityEngine.XR;

public struct MeshId : PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest>
{
	private ulong m_SubId1; //Field offset: 0x0
	private ulong m_SubId2; //Field offset: 0x8

	public override bool Equals(object obj) { }

	public bool Equals(MeshId other) { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

