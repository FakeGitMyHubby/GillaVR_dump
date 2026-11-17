namespace UnityEngine.Rendering;

public struct DrawingSettings : T
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_LayerFarCullDistances>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public static readonly int maxShaderPasses; //Field offset: 0x0
	private SortingSettings m_SortingSettings; //Field offset: 0x0
	[FixedBuffer(typeof(int), 16)]
	internal <shaderPassNames>e__FixedBuffer shaderPassNames; //Field offset: 0x60
	private PerObjectData m_PerObjectData; //Field offset: 0xA0
	private DrawRendererFlags m_Flags; //Field offset: 0xA4
	private EntityId m_OverrideShaderID; //Field offset: 0xA8
	private int m_OverrideShaderPassIndex; //Field offset: 0xB0
	private EntityId m_OverrideMaterialEntityId; //Field offset: 0xB8
	private int m_OverrideMaterialPassIndex; //Field offset: 0xC0
	private EntityId m_fallbackMaterialEntityId; //Field offset: 0xC8
	private int m_MainLightIndex; //Field offset: 0xD0
	private int m_UseSrpBatcher; //Field offset: 0xD4
	private int m_LodCrossFadeStencilMask; //Field offset: 0xD8

	[Obsolete("enableDynamicBatching is deprecated and will be removed in a future release. #from(6000.5)", False)]
	public bool enableDynamicBatching
	{
		 set { } //Length: 16
	}

	public bool enableInstancing
	{
		 set { } //Length: 32
	}

	public int lodCrossFadeStencilMask
	{
		 set { } //Length: 8
	}

	public int mainLightIndex
	{
		 set { } //Length: 8
	}

	public Material overrideMaterial
	{
		 set { } //Length: 48
	}

	public int overrideMaterialPassIndex
	{
		 set { } //Length: 8
	}

	public Shader overrideShader
	{
		 set { } //Length: 48
	}

	public int overrideShaderPassIndex
	{
		 set { } //Length: 8
	}

	public PerObjectData perObjectData
	{
		 set { } //Length: 8
	}

	private static DrawingSettings() { }

	public DrawingSettings(ShaderTagId shaderPassName, SortingSettings sortingSettings) { }

	public bool Equals(DrawingSettings other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public ShaderTagId GetShaderPassName(int index) { }

	public static bool op_Equality(DrawingSettings left, DrawingSettings right) { }

	public void set_enableDynamicBatching(bool value) { }

	public void set_enableInstancing(bool value) { }

	public void set_lodCrossFadeStencilMask(int value) { }

	public void set_mainLightIndex(int value) { }

	public void set_overrideMaterial(Material value) { }

	public void set_overrideMaterialPassIndex(int value) { }

	public void set_overrideShader(Shader value) { }

	public void set_overrideShaderPassIndex(int value) { }

	public void set_perObjectData(PerObjectData value) { }

	public void SetShaderPassName(int index, ShaderTagId shaderPassName) { }

}

