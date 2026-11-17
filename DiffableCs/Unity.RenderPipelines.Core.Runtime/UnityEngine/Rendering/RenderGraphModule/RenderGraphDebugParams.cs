namespace UnityEngine.Rendering.RenderGraphModule;

internal class RenderGraphDebugParams : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<ProfilingScopePassData, UnsafeGraphContext> <>9__121_0; //Field offset: 0x8
		public static BaseRenderFunc<ProfilingScopePassData, UnsafeGraphContext> <>9__122_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <BeginProfilingSampler>b__121_0(ProfilingScopePassData data, UnsafeGraphContext ctx) { }

		internal void <EndProfilingSampler>b__122_0(ProfilingScopePassData data, UnsafeGraphContext ctx) { }

	}

	private Widget[] m_DebugItems; //Field offset: 0x10
	private Panel m_DebugPanel; //Field offset: 0x18
	public bool clearRenderTargetsAtCreation; //Field offset: 0x20
	public bool clearRenderTargetsAtRelease; //Field offset: 0x21
	public bool disablePassCulling; //Field offset: 0x22
	public bool disablePassMerging; //Field offset: 0x23

	public bool AreAnySettingsActive
	{
		 get { } //Length: 48
	}

	public RenderGraphDebugParams() { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__8_0() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__8_1(bool value) { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__8_2() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__8_3(bool value) { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__8_4() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__8_5(bool value) { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__8_6() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__8_7(bool value) { }

	public bool get_AreAnySettingsActive() { }

	internal List<Widget> GetWidgetList(string name) { }

	public void RegisterDebug(string name, Panel debugPanel = null) { }

	internal void Reset() { }

	public void UnRegisterDebug(string name) { }

}

