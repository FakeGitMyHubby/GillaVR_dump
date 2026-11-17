namespace Fusion;

public abstract class FusionGlobalScriptableObject`1 : FusionGlobalScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FusionGlobalScriptableObjectSourceAttribute, int> <>9__7_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal FusionGlobalScriptableObjectSourceAttribute[] <.cctor>b__7_0() { }

		internal int <.cctor>b__7_1(FusionGlobalScriptableObjectSourceAttribute x) { }

	}

	[CompilerGenerated]
	private sealed class <GetGlobalAsyncInternal>d__18 : IEnumerator<TResult>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		private T <instance>5__1; //Field offset: 0x0
		private T <>s__2; //Field offset: 0x0
		private TaskAwaiter<T> <>u__1; //Field offset: 0x0

		public <GetGlobalAsyncInternal>d__18() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static T s_instance; //Field offset: 0x0
	private static FusionGlobalScriptableObjectUnloadDelegate s_unloadHandler; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <IsGlobal>k__BackingField; //Field offset: 0x0

	protected static T GlobalInternal
	{
		 get { } //Length: 228
		 set { } //Length: 188
	}

	public bool IsGlobal
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected static bool IsGlobalLoadedInternal
	{
		 get { } //Length: 128
	}

	private static string LogPrefix
	{
		 get { } //Length: 192
	}

	protected FusionGlobalScriptableObject`1() { }

	private static string AsId(FusionGlobalScriptableObject<T> obj) { }

	protected static T get_GlobalInternal() { }

	[CompilerGenerated]
	public bool get_IsGlobal() { }

	protected static bool get_IsGlobalLoadedInternal() { }

	private static string get_LogPrefix() { }

	[AsyncStateMachine(typeof(<GetGlobalAsyncInternal>d__18))]
	[DebuggerStepThrough]
	protected static Task<T> GetGlobalAsyncInternal() { }

	private static T GetOrLoadGlobalInstance() { }

	[AsyncStateMachine(typeof(<GetOrLoadGlobalInstanceAsync>d__21))]
	[DebuggerStepThrough]
	private static Task<T> GetOrLoadGlobalInstanceAsync() { }

	protected virtual void OnDisable() { }

	protected virtual void OnLoadedAsGlobal() { }

	protected virtual void OnUnloadedAsGlobal(bool destroyed) { }

	protected static void set_GlobalInternal(T value) { }

	[CompilerGenerated]
	private void set_IsGlobal(bool value) { }

	private static void SetGlobalInternal(T value, FusionGlobalScriptableObjectUnloadDelegate unloadHandler) { }

	protected static bool TryGetGlobalInternal(out T global) { }

	protected static bool UnloadGlobalInternal() { }

}

