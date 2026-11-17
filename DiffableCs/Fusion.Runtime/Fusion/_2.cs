namespace Fusion;

[NetworkStructWeaved(2)]
public struct _2 : Action<ListLeaderboardDefinitionsResponse>, T, Action<ListMembershipOpportunitiesResponse>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Bits>e__FixedBuffer
	{
		public ulong FixedElementField; //Field offset: 0x0

	}

	public const int SIZE = null; //Field offset: 0x0
	[FixedBuffer(typeof(uint), 2)]
	public <Data>e__FixedBuffer Data; //Field offset: 0x0
	private uint _data0; //Field offset: 0x0
	private uint _data1; //Field offset: 0x4

	public void Set(ReadOnlySpan<uint> values) { }

}

