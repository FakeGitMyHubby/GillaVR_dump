namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class RenderGraphDebugSession : T9
{
	private static class Strings
	{
		public static readonly NameAndTooltip ClearRenderTargetsAtCreation; //Field offset: 0x0
		public static readonly NameAndTooltip ClearRenderTargetsAtFree; //Field offset: 0x10
		public static readonly NameAndTooltip DisablePassCulling; //Field offset: 0x20
		public static readonly NameAndTooltip DisablePassMerging; //Field offset: 0x30

		private static Strings() { }

	}

	[CompilerGenerated]
	private static Action onRegisteredGraphsChanged; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<string, EntityId> onDebugDataUpdated; //Field offset: 0x8
	private static RenderGraphDebugSession s_CurrentDebugSession; //Field offset: 0x10
	public static List<string> s_EmptyRegisteredGraphs; //Field offset: 0x18
	public static List<DebugExecutionItem> s_EmptyExecutions; //Field offset: 0x20
	[CompilerGenerated]
	private string <connectionName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DebugDataContainer <debugDataContainer>k__BackingField; //Field offset: 0x18

	public static event Action<string, EntityId> onDebugDataUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Action onRegisteredGraphsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 216
		[CompilerGenerated]
		 remove { } //Length: 216
	}

	public string connectionName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public static RenderGraphDebugSession currentDebugSession
	{
		 get { } //Length: 88
	}

	private DebugDataContainer debugDataContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static bool hasActiveDebugSession
	{
		 get { } //Length: 112
	}

	public abstract bool isActive
	{
		 get { } //Length: 0
	}

	private static RenderGraphDebugSession() { }

	protected RenderGraphDebugSession() { }

	[CompilerGenerated]
	public static void add_onDebugDataUpdated(Action<string, EntityId> value) { }

	[CompilerGenerated]
	public static void add_onRegisteredGraphsChanged(Action value) { }

	internal static void Create(Type sessionType) { }

	public static void Create() { }

	public static void DeleteExecutionIds(string renderGraph, List<EntityId> executionIds) { }

	public virtual void Dispose() { }

	public static void EndSession() { }

	[CompilerGenerated]
	public string get_connectionName() { }

	public static RenderGraphDebugSession get_currentDebugSession() { }

	[CompilerGenerated]
	private DebugDataContainer get_debugDataContainer() { }

	public static bool get_hasActiveDebugSession() { }

	public abstract bool get_isActive() { }

	public static DebugData GetDebugData(string renderGraph, EntityId executionId) { }

	public static List<DebugExecutionItem> GetExecutions(string graphName) { }

	public static List<string> GetRegisteredGraphs() { }

	protected void InvalidateData() { }

	protected void RegisterAllLocallyKnownGraphsAndExecutions() { }

	protected void RegisterExecution(string graphName, EntityId executionId, string executionName) { }

	protected void RegisterGraph(string graphName) { }

	[CompilerGenerated]
	public static void remove_onDebugDataUpdated(Action<string, EntityId> value) { }

	[CompilerGenerated]
	public static void remove_onRegisteredGraphsChanged(Action value) { }

	[CompilerGenerated]
	public void set_connectionName(string value) { }

	public static void SetDebugData(string renderGraph, EntityId executionId, DebugData data) { }

	protected void UnregisterGraph(string graphName) { }

}

