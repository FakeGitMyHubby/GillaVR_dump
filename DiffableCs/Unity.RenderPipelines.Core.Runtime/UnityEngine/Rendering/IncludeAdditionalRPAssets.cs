namespace UnityEngine.Rendering;

[CategoryInfo(Name = "H: RP Assets Inclusion", Order = 990)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
public class IncludeAdditionalRPAssets : T8
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<SetupData, ComputeGraphContext> <>9__38_0; //Field offset: 0x8
		public static BaseRenderFunc<PreTaaData, ComputeGraphContext> <>9__38_1; //Field offset: 0x10
		public static BaseRenderFunc<TaaData, ComputeGraphContext> <>9__38_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <Execute>b__38_0(SetupData data, ComputeGraphContext ctx) { }

		internal void <Execute>b__38_1(PreTaaData data, ComputeGraphContext ctx) { }

		internal void <Execute>b__38_2(TaaData data, ComputeGraphContext ctx) { }

	}

	[HideInInspector]
	[SerializeField]
	private Version m_version; //Field offset: 0x10
	[SerializeField]
	private bool m_IncludeReferencedInScenes; //Field offset: 0x14
	[SerializeField]
	private bool m_IncludeAssetsByLabel; //Field offset: 0x15
	[SerializeField]
	private string m_LabelToInclude; //Field offset: 0x18

	public bool includeAssetsByLabel
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool includeReferencedInScenes
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public string labelToInclude
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 8
	}

	public IncludeAdditionalRPAssets() { }

	public bool get_includeAssetsByLabel() { }

	public bool get_includeReferencedInScenes() { }

	public string get_labelToInclude() { }

	public void set_includeAssetsByLabel(bool value) { }

	public void set_includeReferencedInScenes(bool value) { }

	public void set_labelToInclude(string value) { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

