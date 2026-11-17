namespace Photon.Realtime;

public class SystemConnectionSummary
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10
		public <>c__DisplayClass9_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass9_1() { }

		internal void <RejoinRoomAsync>b__1(OnDisconnectedMsg m) { }

		internal void <RejoinRoomAsync>b__2(OnJoinedRoomMsg m) { }

		internal void <RejoinRoomAsync>b__3(OnJoinRoomFailedMsg m) { }

	}

	private static readonly string[] ProtocolIdToName; //Field offset: 0x0
	private static readonly Dictionary<int, string> UdpSocketErrors; //Field offset: 0x8
	public readonly byte Version; //Field offset: 0x10
	public byte UsedProtocol; //Field offset: 0x11
	public bool AppQuits; //Field offset: 0x12
	public bool AppPause; //Field offset: 0x13
	public bool AppPauseRecent; //Field offset: 0x14
	public bool AppOutOfFocus; //Field offset: 0x15
	public bool AppOutOfFocusRecent; //Field offset: 0x16
	public bool NetworkReachable; //Field offset: 0x17
	public bool ErrorCodeFits; //Field offset: 0x18
	public bool ErrorCodeWinSock; //Field offset: 0x19
	public int SocketErrorCode; //Field offset: 0x1C

	private static SystemConnectionSummary() { }

	public SystemConnectionSummary(RealtimeClient client) { }

	public SystemConnectionSummary(int summary) { }

	internal static bool GetBit(ref int value, int bitpos) { }

	internal static byte GetBits(ref int value, int bitpos, byte mask) { }

	public static int GetErrorCode(int summary) { }

	internal static void SetBit(ref int value, bool bitval, int bitpos) { }

	internal static void SetBits(ref int value, byte bitvals, int bitpos) { }

	public int ToInt() { }

	public override string ToString() { }

}

