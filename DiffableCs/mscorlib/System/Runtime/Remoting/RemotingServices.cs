namespace System.Runtime.Remoting;

[ComVisible(True)]
public static class RemotingServices
{
	[CompilerGenerated]
	private sealed class <get_Claims>d__51 : T, T, T, T, TResult
	{
		private int <>1__state; //Field offset: 0x10
		private Claim <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ClaimsIdentity <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30
		private IEnumerator<Claim> <>7__wrap2; //Field offset: 0x38

		private Claim System.Collections.Generic.IEnumerator<System.Security.Claims.Claim>.Current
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
		public <get_Claims>d__51(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<Claim> System.Collections.Generic.IEnumerable<System.Security.Claims.Claim>.GetEnumerator() { }

		[DebuggerHidden]
		private Claim System.Collections.Generic.IEnumerator<System.Security.Claims.Claim>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static Hashtable uri_hash; //Field offset: 0x0
	private static BinaryFormatter _serializationFormatter; //Field offset: 0x8
	private static BinaryFormatter _deserializationFormatter; //Field offset: 0x10
	private static string app_id; //Field offset: 0x18
	private static readonly object app_id_lock; //Field offset: 0x20
	private static int next_id; //Field offset: 0x28
	private static readonly MethodInfo FieldSetterMethod; //Field offset: 0x30
	private static readonly MethodInfo FieldGetterMethod; //Field offset: 0x38

	private static RemotingServices() { }

	[ComVisible(True)]
	public static object Connect(Type classToProxy, string url, object data) { }

	[ComVisible(True)]
	public static object Connect(Type classToProxy, string url) { }

	internal static ClientActivatedIdentity CreateClientActivatedServerIdentity(MarshalByRefObject realObject, Type objectType, string objectUri) { }

	internal static object CreateClientProxy(WellKnownClientTypeEntry entry) { }

	internal static object CreateClientProxy(ActivatedClientTypeEntry entry, object[] activationAttributes) { }

	internal static object CreateClientProxy(Type objectType, string url, object[] activationAttributes) { }

	internal static object CreateClientProxyForContextBound(Type type, object[] activationAttributes) { }

	internal static ClientActivatedIdentity CreateContextBoundObjectIdentity(Type objectType) { }

	internal static ServerIdentity CreateWellKnownServerIdentity(Type objectType, string objectUri, WellKnownObjectMode mode) { }

	internal static object DeserializeCallData(byte[] array) { }

	internal static void DisposeIdentity(Identity ident) { }

	private static MethodBase FindInterfaceMethod(Type type, string methodName, Type[] signature) { }

	private static IMessageSink GetClientChannelSinkChain(string url, object channelData, out string objectUri) { }

	internal static Identity GetIdentityForUri(string uri) { }

	internal static Identity GetMessageTargetIdentity(IMessage msg) { }

	public static MethodBase GetMethodBaseFromMethodMessage(IMethodMessage msg) { }

	internal static MethodBase GetMethodBaseFromName(Type type, string methodName, Type[] signature) { }

	private static string GetNormalizedUri(string uri) { }

	public static void GetObjectData(object obj, SerializationInfo info, StreamingContext context) { }

	internal static ClientIdentity GetOrCreateClientIdentity(ObjRef objRef, Type proxyType, out object clientProxy) { }

	internal static object GetProxyForRemoteObject(ObjRef objref, Type classToProxy) { }

	[ReliabilityContract(3, 2)]
	public static RealProxy GetRealProxy(object proxy) { }

	internal static object GetRemoteObject(ObjRef objRef, Type proxyType) { }

	public static Type GetServerTypeForUri(string URI) { }

	internal static MethodBase GetVirtualMethod(Type type, MethodBase method) { }

	internal static object InternalExecute(MethodBase method, object obj, object[] parameters, out object[] out_args) { }

	internal static IMethodReturnMessage InternalExecuteMessage(MarshalByRefObject target, IMethodCallMessage reqMsg) { }

	public static bool IsOneWay(MethodBase method) { }

	public static bool IsTransparentProxy(object proxy) { }

	public static ObjRef Marshal(MarshalByRefObject Obj, string ObjURI, Type RequestedType) { }

	public static ObjRef Marshal(MarshalByRefObject Obj) { }

	private static string NewUri() { }

	private static void RegisterInternalChannels() { }

	private static void RegisterServerIdentity(ServerIdentity identity) { }

	private static string RemoveAppNameFromUri(string uri) { }

	internal static byte[] SerializeCallData(object obj) { }

	internal static byte[] SerializeExceptionData(Exception ex) { }

	internal static void SetMessageTargetIdentity(IMessage msg, Identity ident) { }

	public static object Unmarshal(ObjRef objectRef, bool fRefine) { }

	public static object Unmarshal(ObjRef objectRef) { }

	internal static bool UpdateOutArgObject(ParameterInfo pi, object local, object remote) { }

}

