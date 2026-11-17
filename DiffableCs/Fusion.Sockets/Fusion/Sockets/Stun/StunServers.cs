namespace Fusion.Sockets.Stun;

internal static class StunServers
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, string> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <SetupStunServers>b__6_0(string s) { }

	}

	[CompilerGenerated]
	private sealed class <ResolveStunServerInfo>d__7 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<StunServer> <>t__builder; //Field offset: 0x18
		public string stunServerAddress; //Field offset: 0x30
		private string <ipOrName>5__1; //Field offset: 0x38
		private string[] <addressParts>5__2; //Field offset: 0x40
		private ushort <port>5__3; //Field offset: 0x48
		private StunServer <stunServer>5__4; //Field offset: 0x50
		private IPAddress <address>5__5; //Field offset: 0x58
		private NetAddress <netAddress>5__6; //Field offset: 0x60
		private IPAddress[] <addressList>5__7; //Field offset: 0x78
		private IPAddress[] <>s__8; //Field offset: 0x80
		private IPAddress[] <>s__9; //Field offset: 0x88
		private int <>s__10; //Field offset: 0x90
		private IPAddress <serverAddress>5__11; //Field offset: 0x98
		private TaskAwaiter<IPAddress[]> <>u__1; //Field offset: 0xA0

		public <ResolveStunServerInfo>d__7() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class Pv4AddrEqualityComparer : IEnumerable<Assembly>
	{

		public Pv4AddrEqualityComparer() { }

		public bool Equals(StunServer x, StunServer y) { }

		public int GetHashCode(StunServer obj) { }

	}

	public class StunServer
	{
		private enum IPFamily : int
		{
			IPv4 = null,
			IPv6 = null,
		}

		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private static readonly IEqualityComparer<StunServer> <StunServerEqualityComparer>k__BackingField; //Field offset: 0x0
		public NetAddress IPv4Addr; //Field offset: 0x10
		public NetAddress IPv6Addr; //Field offset: 0x28

		public bool HasIPv4Support
		{
			 get { } //Length: 88
		}

		public bool HasIPv6Support
		{
			 get { } //Length: 88
		}

		public static IEqualityComparer<StunServer> StunServerEqualityComparer
		{
			[CompilerGenerated]
			 get { } //Length: 88
		}

		private static StunServer() { }

		public StunServer() { }

		public bool get_HasIPv4Support() { }

		public bool get_HasIPv6Support() { }

		[CompilerGenerated]
		public static IEqualityComparer<StunServer> get_StunServerEqualityComparer() { }

		public override string ToString() { }

	}

	private static readonly string[] DefaultStunServerList; //Field offset: 0x0
	private static StunServer[] _stunServers; //Field offset: 0x8
	private static bool _runningResolution; //Field offset: 0x10

	private static StunServers() { }

	public static List<StunServer> GetStunServer(bool IPv6Support) { }

	[AsyncStateMachine(typeof(<ResolveStunServerInfo>d__7))]
	[DebuggerStepThrough]
	private static Task<StunServer> ResolveStunServerInfo(string stunServerAddress) { }

	[AsyncStateMachine(typeof(<SetupStunServers>d__6))]
	[DebuggerStepThrough]
	public static Task SetupStunServers(string customStunServer = null) { }

}

