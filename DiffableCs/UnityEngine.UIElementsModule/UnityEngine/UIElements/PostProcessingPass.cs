namespace UnityEngine.UIElements;

public struct PostProcessingPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal IMGUIEvent <.cctor>b__0_0() { }

	}

	public delegate ApplyFilterPassSettingsDelegate
	{

		public ApplyFilterPassSettingsDelegate(object object, nint method) { }

		public virtual void Invoke(MaterialPropertyBlock mpb, FilterPassContext context) { }

	}

	[DontCreateProperty]
	[SerializeField]
	private Material m_Material; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private int m_PassIndex; //Field offset: 0x8
	[DontCreateProperty]
	[SerializeField]
	private ParameterBinding[] m_ParameterBindings; //Field offset: 0x10
	[SerializeField]
	private PostProcessingMargins m_ReadMargins; //Field offset: 0x18
	[DontCreateProperty]
	[SerializeField]
	private PostProcessingMargins m_WriteMargins; //Field offset: 0x28
	[CompilerGenerated]
	private ApplyFilterPassSettingsDelegate <applySettingsCallback>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ComputeRequiredMarginsDelegate <computeRequiredReadMarginsCallback>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ComputeRequiredMarginsDelegate <computeRequiredWriteMarginsCallback>k__BackingField; //Field offset: 0x48

	public ApplyFilterPassSettingsDelegate applySettingsCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ComputeRequiredMarginsDelegate computeRequiredReadMarginsCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ComputeRequiredMarginsDelegate computeRequiredWriteMarginsCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CreateProperty]
	public Material material
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[CreateProperty]
	public ParameterBinding[] parameterBindings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[CreateProperty]
	public int passIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal PostProcessingMargins readMargins
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	[CreateProperty]
	public PostProcessingMargins writeMargins
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ApplyFilterPassSettingsDelegate get_applySettingsCallback() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ComputeRequiredMarginsDelegate get_computeRequiredReadMarginsCallback() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ComputeRequiredMarginsDelegate get_computeRequiredWriteMarginsCallback() { }

	public Material get_material() { }

	public ParameterBinding[] get_parameterBindings() { }

	public int get_passIndex() { }

	internal PostProcessingMargins get_readMargins() { }

	public PostProcessingMargins get_writeMargins() { }

	[CompilerGenerated]
	public void set_applySettingsCallback(ApplyFilterPassSettingsDelegate value) { }

	[CompilerGenerated]
	public void set_computeRequiredReadMarginsCallback(ComputeRequiredMarginsDelegate value) { }

	[CompilerGenerated]
	public void set_computeRequiredWriteMarginsCallback(ComputeRequiredMarginsDelegate value) { }

	public void set_material(Material value) { }

	public void set_parameterBindings(ParameterBinding[] value) { }

	public void set_passIndex(int value) { }

	internal void set_readMargins(PostProcessingMargins value) { }

	public void set_writeMargins(PostProcessingMargins value) { }

}

