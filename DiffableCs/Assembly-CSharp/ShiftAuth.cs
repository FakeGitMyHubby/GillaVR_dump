//Type is in global namespace

public static class ShiftAuth
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<bool, string> <>9__138_3; //Field offset: 0x8
		public static Action<bool, string> <>9__159_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <AuthenticateOnce>b__138_3(bool ok, string body) { }

		internal void <ReportKick>b__159_0(bool ok, string body) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass133_0
	{
		public string userId; //Field offset: 0x10
		public string userName; //Field offset: 0x18

		public <>c__DisplayClass133_0() { }

		internal void <Startup>b__0(string id) { }

		internal void <Startup>b__1(string name) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass134_0
	{
		public Action<string> setId; //Field offset: 0x10
		public Action<string> setName; //Field offset: 0x18
		public bool finished; //Field offset: 0x20
		public Callback<User> <>9__2; //Field offset: 0x28

		public <>c__DisplayClass134_0() { }

		internal void <FetchMetaUser>b__0() { }

		internal void <FetchMetaUser>b__2(Message<User> msg) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass134_1
	{
		public Action getUser; //Field offset: 0x10
		public <>c__DisplayClass134_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass134_1() { }

		internal void <FetchMetaUser>b__1(Message<PlatformInitialize> init) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass135_0
	{
		public Outcome result; //Field offset: 0x10

		public <>c__DisplayClass135_0() { }

		internal void <Connect>b__0(Outcome o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass136_0
	{
		public Outcome res; //Field offset: 0x10

		public <>c__DisplayClass136_0() { }

		internal void <Authenticate>b__0(Outcome o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass138_0
	{
		public string error; //Field offset: 0x10
		public string category; //Field offset: 0x18
		public string nonce; //Field offset: 0x20
		public string attestation; //Field offset: 0x28
		public string attestError; //Field offset: 0x30
		public bool attested; //Field offset: 0x38
		public LoginReply login; //Field offset: 0x40

		public <>c__DisplayClass138_0() { }

		internal void <AuthenticateOnce>b__0(bool ok, string body) { }

		internal void <AuthenticateOnce>b__1(bool ok, string body) { }

		internal void <AuthenticateOnce>b__2(Message<string> msg) { }

		internal void <AuthenticateOnce>b__4(bool ok, string body) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass146_0
	{
		public int mine; //Field offset: 0x10

		public <>c__DisplayClass146_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass146_1
	{
		public long status; //Field offset: 0x10
		public float serverWait; //Field offset: 0x18
		public string reason; //Field offset: 0x20
		public string category; //Field offset: 0x28
		public string banReason; //Field offset: 0x30
		public bool alive; //Field offset: 0x38
		public bool reattest; //Field offset: 0x39
		public int epoch; //Field offset: 0x3C
		public <>c__DisplayClass146_0 CS$<>8__locals1; //Field offset: 0x40

		public <>c__DisplayClass146_1() { }

		internal void <HeartbeatLoop>b__0(bool ok, string body) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass146_2
	{
		public Outcome renew; //Field offset: 0x10

		public <>c__DisplayClass146_2() { }

		internal void <HeartbeatLoop>b__1(Outcome o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass158_0
	{
		public float serverWait; //Field offset: 0x10
		public bool got; //Field offset: 0x14
		public string fresh; //Field offset: 0x18

		public <>c__DisplayClass158_0() { }

		internal void <RefreshPhotonTicket>b__0(bool ok, string body) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass160_0
	{
		public PeerNote mine; //Field offset: 0x10
		public Action<bool> done; //Field offset: 0x18

		public <>c__DisplayClass160_0() { }

		internal void <VerifyPeer>b__0(bool ok, string body) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass172_0
	{
		public string apkPath; //Field offset: 0x10
		public string fallback; //Field offset: 0x18

		public <>c__DisplayClass172_0() { }

		internal string <Init>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass178_0
	{
		public string hwNonce; //Field offset: 0x10
		public string enrolled; //Field offset: 0x18

		public <>c__DisplayClass178_0() { }

		internal void <EnsureHwKey>b__0(bool ok, string body) { }

		internal void <EnsureHwKey>b__1(bool ok, string body) { }

	}

	[CompilerGenerated]
	private sealed class <Authenticate>d__136 : T, TMapType, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<Outcome> done; //Field offset: 0x20
		public string metaUserId; //Field offset: 0x28
		public string displayName; //Field offset: 0x30
		private <>c__DisplayClass136_0 <>8__1; //Field offset: 0x38
		private long <now>5__2; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Authenticate>d__136(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <AuthenticateOnce>d__138 : MessageType, T, TCallbackArgs
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<Outcome> done; //Field offset: 0x20
		public string metaUserId; //Field offset: 0x28
		public string displayName; //Field offset: 0x30
		private <>c__DisplayClass138_0 <>8__1; //Field offset: 0x38
		private float <t>5__2; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <AuthenticateOnce>d__138(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <CloseRoutine>d__131 : T, U, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float grace; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <CloseRoutine>d__131(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <Connect>d__135 : U, T, TValue
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string metaUserId; //Field offset: 0x20
		public string displayName; //Field offset: 0x28
		public Action<Outcome> done; //Field offset: 0x30
		private <>c__DisplayClass135_0 <>8__1; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Connect>d__135(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <EnsureHwKey>d__178 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private <>c__DisplayClass178_0 <>8__1; //Field offset: 0x20
		public string metaUserId; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <EnsureHwKey>d__178(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <FetchMetaUser>d__134 : T, T, U
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<string> setId; //Field offset: 0x20
		public Action<string> setName; //Field offset: 0x28
		private <>c__DisplayClass134_0 <>8__1; //Field offset: 0x30
		private float <t>5__2; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <FetchMetaUser>d__134(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <HeartbeatLoop>d__146 : T, U, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private <>c__DisplayClass146_0 <>8__1; //Field offset: 0x20
		private <>c__DisplayClass146_1 <>8__2; //Field offset: 0x28
		private <>c__DisplayClass146_2 <>8__3; //Field offset: 0x30
		private int <refusals>5__2; //Field offset: 0x38
		private int <misses>5__3; //Field offset: 0x3C
		private float <lastBeatEnd>5__4; //Field offset: 0x40
		private float <notBefore>5__5; //Field offset: 0x44
		private float <nextBeatAt>5__6; //Field offset: 0x48
		private bool <photonSaidNo>5__7; //Field offset: 0x4C
		private float <until>5__8; //Field offset: 0x50
		private int <tries>5__9; //Field offset: 0x54

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <HeartbeatLoop>d__146(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <PlainPost>d__188 : U, T, U
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string path; //Field offset: 0x20
		public string body; //Field offset: 0x28
		public Action<bool, string> done; //Field offset: 0x30
		private UnityWebRequest <request>5__2; //Field offset: 0x38
		private float <began>5__3; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <PlainPost>d__188(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RefreshPhotonTicket>d__158 : T, U, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<bool, string> done; //Field offset: 0x20
		private <>c__DisplayClass158_0 <>8__1; //Field offset: 0x28
		private string <forSession>5__2; //Field offset: 0x30
		private int <epoch>5__3; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <RefreshPhotonTicket>d__158(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ReportKick>d__159 : U, T, U
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string targetPlayFabId; //Field offset: 0x20
		public string targetName; //Field offset: 0x28
		public string reason; //Field offset: 0x30
		public string details; //Field offset: 0x38
		public string roomName; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <ReportKick>d__159(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SignedPost>d__191 : T, U, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<bool, string> done; //Field offset: 0x20
		public string body; //Field offset: 0x28
		public string path; //Field offset: 0x30
		public bool verifyReply; //Field offset: 0x38
		private string <tokenAsked>5__2; //Field offset: 0x40
		private string <requestNonce>5__3; //Field offset: 0x48
		private string <signingSecret>5__4; //Field offset: 0x50
		private UnityWebRequest <request>5__5; //Field offset: 0x58
		private float <began>5__6; //Field offset: 0x60

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <SignedPost>d__191(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <Startup>d__133 : U, T, U
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private <>c__DisplayClass133_0 <>8__1; //Field offset: 0x20
		public Action<Outcome> done; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Startup>d__133(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <VerifyPeer>d__160 : T, T2, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<bool> done; //Field offset: 0x20
		public string pfid; //Field offset: 0x28
		public string sid; //Field offset: 0x30
		public string sig; //Field offset: 0x38
		private <>c__DisplayClass160_0 <>8__1; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <VerifyPeer>d__160(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <WaitForBuildHash>d__173 : T2, T, T2
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <WaitForBuildHash>d__173(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private enum Beat : int
	{
		Transient = null,
		GoneSoft = null,
		GoneHard = null,
		Banned = null,
		UpdateRequired = null,
		Revoked = null,
	}

	private class ChallengeBody
	{
		public string appId; //Field offset: 0x10
		public string build; //Field offset: 0x18
		public string version; //Field offset: 0x20
		public string manifestHash; //Field offset: 0x28
		public string nonce; //Field offset: 0x30
		public string devKey; //Field offset: 0x38

		public ChallengeBody() { }

	}

	private class ChallengeReply
	{
		public bool ok; //Field offset: 0x10
		public string reason; //Field offset: 0x18
		public string category; //Field offset: 0x20

		public ChallengeReply() { }

	}

	private sealed class Driver : MonoBehaviour
	{

		public Driver() { }

	}

	public enum FailKind : int
	{
		None = null,
		Network = null,
		VersionMismatch = null,
		SecurityViolation = null,
		Banned = null,
		AlreadyIn = null,
		Slow = null,
	}

	private class HeartbeatReply
	{
		public bool ok; //Field offset: 0x10
		public string reason; //Field offset: 0x18
		public string category; //Field offset: 0x20
		public string banReason; //Field offset: 0x28
		public bool alive; //Field offset: 0x30
		public bool rotated; //Field offset: 0x31
		public string token; //Field offset: 0x38
		public string sessionSecret; //Field offset: 0x40
		public string challenge; //Field offset: 0x48
		public bool requiresReAttestation; //Field offset: 0x50

		public HeartbeatReply() { }

	}

	private class HwEnrollBody
	{
		public string appId; //Field offset: 0x10
		public string nonce; //Field offset: 0x18
		public string metaUserId; //Field offset: 0x20
		public string[] chain; //Field offset: 0x28

		public HwEnrollBody() { }

	}

	private class HwEnrollReply
	{
		public bool ok; //Field offset: 0x10
		public string reason; //Field offset: 0x18
		public string keyId; //Field offset: 0x20
		public int securityLevel; //Field offset: 0x28

		public HwEnrollReply() { }

	}

	private class LoginBody
	{
		public string appId; //Field offset: 0x10
		public string clientId; //Field offset: 0x18
		public string metaUserId; //Field offset: 0x20
		public string displayName; //Field offset: 0x28
		public string build; //Field offset: 0x30
		public string platform; //Field offset: 0x38
		public string version; //Field offset: 0x40
		public string nonce; //Field offset: 0x48
		public string attestationToken; //Field offset: 0x50
		public string nativeFlags; //Field offset: 0x58
		public string attestError; //Field offset: 0x60
		public string teePub; //Field offset: 0x68
		public string teeSig; //Field offset: 0x70
		public string teeKeyId; //Field offset: 0x78
		public string teeHwSig; //Field offset: 0x80
		public string pfSessionTicket; //Field offset: 0x88
		public string devKey; //Field offset: 0x90

		public LoginBody() { }

	}

	private class LoginReply
	{
		public bool ok; //Field offset: 0x10
		public string reason; //Field offset: 0x18
		public string category; //Field offset: 0x20
		public string token; //Field offset: 0x28
		public string sessionId; //Field offset: 0x30
		public string sessionSecret; //Field offset: 0x38
		public string challenge; //Field offset: 0x40
		public string playFabId; //Field offset: 0x48
		public string username; //Field offset: 0x50
		public string photonTicket; //Field offset: 0x58
		public string metaSig; //Field offset: 0x60
		public string assetKey; //Field offset: 0x68
		public bool hwReenroll; //Field offset: 0x70

		public LoginReply() { }

	}

	private class NonceBody
	{
		public string appId; //Field offset: 0x10

		public NonceBody() { }

	}

	private class NonceReply
	{
		public bool ok; //Field offset: 0x10
		public string reason; //Field offset: 0x18
		public string category; //Field offset: 0x20
		public string nonce; //Field offset: 0x28

		public NonceReply() { }

	}

	public struct Outcome
	{
		public bool Success; //Field offset: 0x0
		public string Error; //Field offset: 0x8
		public FailKind Kind; //Field offset: 0x10

	}

	private sealed class PeerNote
	{
		public string sid; //Field offset: 0x10
		public string sig; //Field offset: 0x18
		public bool good; //Field offset: 0x20
		public float until; //Field offset: 0x24
		public float askedAt; //Field offset: 0x28

		public PeerNote() { }

	}

	private class ReportBody
	{
		public string appId; //Field offset: 0x10
		public string token; //Field offset: 0x18
		public string kind; //Field offset: 0x20
		public string reason; //Field offset: 0x28
		public string details; //Field offset: 0x30
		public string targetPlayFabId; //Field offset: 0x38
		public string targetName; //Field offset: 0x40
		public string roomName; //Field offset: 0x48

		public ReportBody() { }

	}

	private class SessionBody
	{
		public string appId; //Field offset: 0x10
		public string token; //Field offset: 0x18

		public SessionBody() { }

	}

	public struct Style
	{
		public int scale; //Field offset: 0x0
		public float slant; //Field offset: 0x4
		public bool bold; //Field offset: 0x8
		public Color32[] colours; //Field offset: 0x10
		public bool along; //Field offset: 0x18
		public Color32 shadow; //Field offset: 0x1C

	}

	private class TicketReply
	{
		public bool ok; //Field offset: 0x10
		public string reason; //Field offset: 0x18
		public string photonTicket; //Field offset: 0x20
		public string sessionId; //Field offset: 0x28

		public TicketReply() { }

	}

	private class VerifyBody
	{
		public string appId; //Field offset: 0x10
		public string token; //Field offset: 0x18
		public string pfid; //Field offset: 0x20
		public string sid; //Field offset: 0x28
		public string sig; //Field offset: 0x30

		public VerifyBody() { }

	}

	private class VerifyReply
	{
		public bool ok; //Field offset: 0x10
		public bool valid; //Field offset: 0x11

		public VerifyReply() { }

	}

	public const string AppId = null; //Field offset: 0x0
	private const float RetryBase = null; //Field offset: 0x0
	private const float HeartbeatJitter = null; //Field offset: 0x0
	private const float AskNowGap = null; //Field offset: 0x0
	private const float HeartbeatMinGap = null; //Field offset: 0x0
	private const float AttemptMost = null; //Field offset: 0x0
	private const float StaleSeconds = null; //Field offset: 0x0
	private const float RenewSpread = null; //Field offset: 0x0
	private const float RenewFirst = null; //Field offset: 0x0
	private const float RenewMost = null; //Field offset: 0x0
	private const float TrustEvery = null; //Field offset: 0x0
	private const int HeartbeatTicks = null; //Field offset: 0x0
	public const string NoAnswer = null; //Field offset: 0x0
	private const float RenewScale = null; //Field offset: 0x0
	private const string HwAlias = null; //Field offset: 0x0
	private const string HwIdKey = null; //Field offset: 0x0
	private const float HeartbeatRetryCap = null; //Field offset: 0x0
	private const int HwPurposeSign = null; //Field offset: 0x0
	private const float RetryAfterMost = null; //Field offset: 0x0
	private const float TicketFreshFor = null; //Field offset: 0x0
	private const float ReportDuplicateFor = null; //Field offset: 0x0
	private const float ReportQueueMost = null; //Field offset: 0x0
	private const float ReportSpacing = null; //Field offset: 0x0
	private const int PeerCacheMost = null; //Field offset: 0x0
	private const float PeerHoldSpread = null; //Field offset: 0x0
	private const float PeerHoldMin = null; //Field offset: 0x0
	private const float PeerQueueMost = null; //Field offset: 0x0
	private const float PeerSpacing = null; //Field offset: 0x0
	private const float PeerMinGap = null; //Field offset: 0x0
	private const float PeerBadFor = null; //Field offset: 0x0
	private const float PeerGoodFor = null; //Field offset: 0x0
	private const float TicketRetryCap = null; //Field offset: 0x0
	private const float TicketRetryBase = null; //Field offset: 0x0
	private const float TicketMinGap = null; //Field offset: 0x0
	private const int TicketUsesMost = null; //Field offset: 0x0
	private const float LoginRetryAfterMost = null; //Field offset: 0x0
	private const int ReportSeenMost = null; //Field offset: 0x0
	private const float HwRetryEvery = null; //Field offset: 0x0
	public const string Build = null; //Field offset: 0x0
	private const int LockoutSeconds = null; //Field offset: 0x0
	private const string LockKey = null; //Field offset: 0x0
	public static bool IsLoggedIn; //Field offset: 0x0
	public const string DevKeyPref = null; //Field offset: 0x0
	public static bool IsOffline; //Field offset: 0x1
	public static string PlayerId; //Field offset: 0x8
	public static string Username; //Field offset: 0x10
	public static string MetaUserId; //Field offset: 0x18
	public static string SessionId; //Field offset: 0x20
	public static string PhotonTicket; //Field offset: 0x28
	public static string MetaSig; //Field offset: 0x30
	public static string AssetKey; //Field offset: 0x38
	public static string PlayFabTicket; //Field offset: 0x40
	public static Func<bool, IEnumerator> FreshTicket; //Field offset: 0x48
	private static bool ticketTurnedDown; //Field offset: 0x50
	public static string LastHttp; //Field offset: 0x58
	public static long LastHttpCode; //Field offset: 0x60
	public static string LastHttpError; //Field offset: 0x68
	[CompilerGenerated]
	private static Action OnReady; //Field offset: 0x70
	[CompilerGenerated]
	private static Action OnSessionLost; //Field offset: 0x78
	public static FailKind LostKind; //Field offset: 0x80
	public static string LostReason; //Field offset: 0x88
	private static readonly byte[] cipherKey; //Field offset: 0x90
	private static readonly byte[] hostCipher; //Field offset: 0x98
	private static readonly byte[] hostFingerprint; //Field offset: 0xA0
	private static string baseUrl; //Field offset: 0xA8
	private static bool hostBad; //Field offset: 0xB0
	private static bool started; //Field offset: 0xB1
	private static int heartbeats; //Field offset: 0xB4
	private static int trustState; //Field offset: 0xB8
	private static string token; //Field offset: 0xC0
	private static string secret; //Field offset: 0xC8
	private static string challenge; //Field offset: 0xD0
	private static string deviceId; //Field offset: 0xD8
	private static string deviceHash; //Field offset: 0xE0
	private static string buildHash; //Field offset: 0xE8
	private static string lastDisplayName; //Field offset: 0xF0
	private static long sequence; //Field offset: 0xF8
	private static long nextTry; //Field offset: 0x100
	private static bool authBusy; //Field offset: 0x108
	private static int failStreak; //Field offset: 0x10C
	private static FailKind waitKind; //Field offset: 0x110
	private static bool sending; //Field offset: 0x114
	private static Task<string> buildHashJob; //Field offset: 0x118
	private static MonoBehaviour driver; //Field offset: 0x120
	private static float sendingSince; //Field offset: 0x128
	private static long lastStatus; //Field offset: 0x130
	private static float retryAfter; //Field offset: 0x138
	private static int sessionEpoch; //Field offset: 0x13C
	private static readonly Dictionary<string, PeerNote> peerOk; //Field offset: 0x140
	private static float peerHoldUntil; //Field offset: 0x148
	private static float peerNextSlot; //Field offset: 0x14C
	private static readonly Dictionary<string, float> reportSeen; //Field offset: 0x150
	private static float reportNextSlot; //Field offset: 0x158
	private static long ticketAt; //Field offset: 0x160
	private static float ticketNextTry; //Field offset: 0x168
	private static float ticketLastAsk; //Field offset: 0x16C
	private static float ticketBusySince; //Field offset: 0x170
	private static int ticketUses; //Field offset: 0x174
	private static int ticketFailures; //Field offset: 0x178
	private static bool ticketBusy; //Field offset: 0x17C
	private static string ticketFor; //Field offset: 0x180
	private static float hwRetryAt; //Field offset: 0x188
	private static float lastTried; //Field offset: 0x18C
	private static float attemptSince; //Field offset: 0x190
	private static bool askNow; //Field offset: 0x194
	private static int refusedAlive; //Field offset: 0x198
	private static string hwKeyId; //Field offset: 0x1A0

	public static event Action OnReady
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event Action OnSessionLost
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	private static string DevKey
	{
		 get { } //Length: 64
	}

	public static bool HasDevKey
	{
		 get { } //Length: 140
	}

	public static bool Trusted
	{
		 get { } //Length: 224
	}

	private static ShiftAuth() { }

	[CompilerGenerated]
	public static void add_OnReady(Action value) { }

	[CompilerGenerated]
	public static void add_OnSessionLost(Action value) { }

	[IteratorStateMachine(typeof(<Authenticate>d__136))]
	private static IEnumerator Authenticate(string metaUserId, string displayName, Action<Outcome> done) { }

	[IteratorStateMachine(typeof(<AuthenticateOnce>d__138))]
	private static IEnumerator AuthenticateOnce(string metaUserId, string displayName, Action<Outcome> done) { }

	private static float Backoff(int failures, float baseSeconds, float capSeconds) { }

	private static bool BeatDue(float nextBeatAt, float notBefore, float lastBeatEnd) { }

	private static float BeatInterval() { }

	public static void Begin(Action<Outcome> done = null) { }

	public static void Begin(string metaUserId, string displayName, Action<Outcome> done = null) { }

	private static bool Boot(Action<Outcome> done) { }

	public static FailKind Classify(string reason, string category) { }

	private static void CloseGame(float grace) { }

	[IteratorStateMachine(typeof(<CloseRoutine>d__131))]
	private static IEnumerator CloseRoutine(float grace) { }

	[IteratorStateMachine(typeof(<Connect>d__135))]
	private static IEnumerator Connect(string metaUserId, string displayName, Action<Outcome> done) { }

	private static void EnsureDriver() { }

	[IteratorStateMachine(typeof(<EnsureHwKey>d__178))]
	private static IEnumerator EnsureHwKey(string metaUserId) { }

	private static Outcome Failure(string error, string category) { }

	[IteratorStateMachine(typeof(<FetchMetaUser>d__134))]
	private static IEnumerator FetchMetaUser(Action<string> setId, Action<string> setName) { }

	private static void ForgetHwKey() { }

	private static byte[] FromJava(sbyte[] bytes) { }

	private static T FromJson(string json) { }

	private static string get_DevKey() { }

	public static bool get_HasDevKey() { }

	public static bool get_Trusted() { }

	private static string Hash(string text) { }

	private static bool HasModLoader() { }

	private static bool HasNativeHook() { }

	[IteratorStateMachine(typeof(<HeartbeatLoop>d__146))]
	private static IEnumerator HeartbeatLoop() { }

	private static string Hmac(string key, string message) { }

	private static string HttpSaid(string error) { }

	private static bool HwHeldOff() { }

	private static bool HwKeyExists() { }

	private static string HwPublicKey() { }

	private static string HwSign(string message) { }

	private static void Init() { }

	private static bool IsDebuggableBuild() { }

	private static bool IsLockedOut(out int remaining) { }

	private static Beat JudgeBeat(long status, string reason, string category) { }

	public static string LoadedText(string maps) { }

	public static bool LocalTamper(string error) { }

	private static void LockAndClose() { }

	private static void Logout() { }

	private static string[] MakeHwKey(string nonce) { }

	private static string NativeSignals() { }

	private static void NoteHttp(string path, UnityWebRequest request, float began, bool ok) { }

	private static AndroidJavaObject OpenKeyStore() { }

	[IteratorStateMachine(typeof(<PlainPost>d__188))]
	private static IEnumerator PlainPost(string path, string body, Action<bool, string> done) { }

	public static void RecheckTrust() { }

	[IteratorStateMachine(typeof(<RefreshPhotonTicket>d__158))]
	public static IEnumerator RefreshPhotonTicket(Action<bool, string> done) { }

	[CompilerGenerated]
	public static void remove_OnReady(Action value) { }

	[CompilerGenerated]
	public static void remove_OnSessionLost(Action value) { }

	[IteratorStateMachine(typeof(<ReportKick>d__159))]
	public static IEnumerator ReportKick(string targetPlayFabId, string targetName, string reason, string details, string roomName) { }

	private static float RetryAfterOf(UnityWebRequest request) { }

	private static string Server() { }

	public static void SessionRefused(string why) { }

	[IteratorStateMachine(typeof(<SignedPost>d__191))]
	private static IEnumerator SignedPost(string path, string body, Action<bool, string> done, bool verifyReply = null) { }

	[IteratorStateMachine(typeof(<Startup>d__133))]
	private static IEnumerator Startup(Action<Outcome> done) { }

	private static bool Tampered() { }

	private static bool TicketFresh() { }

	public static bool TicketRefusal(string error) { }

	public static void TicketRefused(string why) { }

	private static string ToHex(byte[] bytes) { }

	private static sbyte[] ToJava(byte[] bytes) { }

	[IteratorStateMachine(typeof(<VerifyPeer>d__160))]
	public static IEnumerator VerifyPeer(string pfid, string sid, string sig, Action<bool> done) { }

	private static int WaitFor(FailKind kind, int n) { }

	[IteratorStateMachine(typeof(<WaitForBuildHash>d__173))]
	private static IEnumerator WaitForBuildHash() { }

	[IteratorStateMachine(typeof(<WaitTrying>d__145))]
	private static IEnumerator WaitTrying(float seconds, int mine) { }

}

