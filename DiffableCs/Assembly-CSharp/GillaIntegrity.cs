//Type is in global namespace

public class GillaIntegrity : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<string> <>9__46_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CheckVersion>b__46_0(string s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		public GillaHud <>4__this; //Field offset: 0x10
		public int small; //Field offset: 0x18

		public <>c__DisplayClass73_0() { }

		internal int <Draw>b__0(string l) { }

	}

	[CompilerGenerated]
	private sealed class <CheckVersion>d__46 : T, TKey, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private UnityWebRequest <request>5__2; //Field offset: 0x20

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
		public <CheckVersion>d__46(int <>1__state) { }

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
	private sealed class <Start>d__43 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaIntegrity <>4__this; //Field offset: 0x20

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
		public <Start>d__43(int <>1__state) { }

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

	public class Stamp
	{
		public string identifier; //Field offset: 0x10
		public string version; //Field offset: 0x18
		public string signer; //Field offset: 0x20
		public string commit; //Field offset: 0x28
		public string built; //Field offset: 0x30
		public int code; //Field offset: 0x38
		public int net; //Field offset: 0x3C

		public Stamp() { }

	}

	public enum Verdict : int
	{
		Unchecked = null,
		Checking = null,
		Cleared = null,
		Outdated = null,
		Tampered = null,
	}

	public class VersionFile
	{
		public string latest; //Field offset: 0x10
		public string message; //Field offset: 0x18
		public int minimumBuild; //Field offset: 0x20
		public int netVersion; //Field offset: 0x24
		public string[] signers; //Field offset: 0x28

		public VersionFile() { }

	}

	public const string VersionUrl = null; //Field offset: 0x0
	private const int GetSigningCertificates = null; //Field offset: 0x0
	private const int FlagDebuggable = null; //Field offset: 0x0
	public const string VersionPage = null; //Field offset: 0x0
	public static readonly bool RequireStoreInstall; //Field offset: 0x0
	public static readonly bool EnforceApk; //Field offset: 0x1
	private static readonly string[] StoreInstallers; //Field offset: 0x8
	private static readonly string[] Injected; //Field offset: 0x10
	[CompilerGenerated]
	private static Verdict <Result>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static string <Status>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static string <Codes>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static Stamp <Build>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static string <Latest>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static string <Message>k__BackingField; //Field offset: 0x40
	private static string apkSigner; //Field offset: 0x48
	private static readonly List<string> outdated; //Field offset: 0x50
	private static readonly List<string> tampered; //Field offset: 0x58

	public static Stamp Build
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool Cleared
	{
		 get { } //Length: 200
	}

	public static string Codes
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool Done
	{
		 get { } //Length: 144
	}

	public static string Latest
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string Message
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static Verdict Result
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static string Status
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static GillaIntegrity() { }

	public GillaIntegrity() { }

	public static void Begin() { }

	private void CheckApk() { }

	[IteratorStateMachine(typeof(<CheckVersion>d__46))]
	private IEnumerator CheckVersion() { }

	private static void Fail(List<string> list, char code, string why) { }

	[CompilerGenerated]
	public static Stamp get_Build() { }

	public static bool get_Cleared() { }

	[CompilerGenerated]
	public static string get_Codes() { }

	public static bool get_Done() { }

	[CompilerGenerated]
	public static string get_Latest() { }

	[CompilerGenerated]
	public static string get_Message() { }

	[CompilerGenerated]
	public static Verdict get_Result() { }

	[CompilerGenerated]
	public static string get_Status() { }

	private static Stamp LoadStamp() { }

	[CompilerGenerated]
	private static void set_Build(Stamp value) { }

	[CompilerGenerated]
	private static void set_Codes(string value) { }

	[CompilerGenerated]
	private static void set_Latest(string value) { }

	[CompilerGenerated]
	private static void set_Message(string value) { }

	[CompilerGenerated]
	private static void set_Result(Verdict value) { }

	[CompilerGenerated]
	private static void set_Status(string value) { }

	[IteratorStateMachine(typeof(<Start>d__43))]
	private IEnumerator Start() { }

	private static void TellOwner(List<string> found, bool turnedAway) { }

	[IteratorStateMachine(typeof(<WaitForVerdict>d__41))]
	public static IEnumerator WaitForVerdict() { }

}

