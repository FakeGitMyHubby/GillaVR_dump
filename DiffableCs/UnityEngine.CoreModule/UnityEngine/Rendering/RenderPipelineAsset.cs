namespace UnityEngine.Rendering;

public abstract class RenderPipelineAsset : ScriptableObject
{
	[CompilerGenerated]
	private readonly bool <requiresCompatibleRenderPipelineGlobalSettings>k__BackingField; //Field offset: 0x18

	public virtual Shader autodeskInteractiveMaskedShader
	{
		 get { } //Length: 8
	}

	public virtual Shader autodeskInteractiveShader
	{
		 get { } //Length: 8
	}

	public virtual Shader autodeskInteractiveTransparentShader
	{
		 get { } //Length: 8
	}

	public virtual Material default2DMaskMaterial
	{
		 get { } //Length: 8
	}

	public virtual Material default2DMaterial
	{
		 get { } //Length: 8
	}

	public virtual Material defaultLineMaterial
	{
		 get { } //Length: 8
	}

	public virtual Material defaultMaterial
	{
		 get { } //Length: 8
	}

	public virtual Material defaultParticleMaterial
	{
		 get { } //Length: 8
	}

	public virtual Shader defaultShader
	{
		 get { } //Length: 8
	}

	public virtual Shader defaultSpeedTree7Shader
	{
		 get { } //Length: 8
	}

	public virtual Shader defaultSpeedTree8Shader
	{
		 get { } //Length: 8
	}

	public virtual Shader defaultSpeedTree9Shader
	{
		 get { } //Length: 8
	}

	public virtual Material defaultTerrainMaterial
	{
		 get { } //Length: 8
	}

	public virtual Material defaultUIETC1SupportedMaterial
	{
		 get { } //Length: 8
	}

	public virtual Material defaultUIMaterial
	{
		 get { } //Length: 8
	}

	public virtual Material defaultUIOverdrawMaterial
	{
		 get { } //Length: 8
	}

	public virtual Type pipelineType
	{
		 get { } //Length: 112
	}

	internal string pipelineTypeFullName
	{
		 get { } //Length: 72
	}

	[Obsolete("This property is obsolete. Use RenderingLayerMask API and Tags & Layers project settings instead. #from(23.3)", False)]
	public virtual string[] prefixedRenderingLayerMaskNames
	{
		 get { } //Length: 8
	}

	[Obsolete("This property is obsolete. Use RenderingLayerMask API and Tags & Layers project settings instead. #from(23.3)", False)]
	public virtual string[] renderingLayerMaskNames
	{
		 get { } //Length: 8
	}

	public virtual string renderPipelineShaderTag
	{
		 get { } //Length: 128
	}

	[Obsolete("This property is obsolete. Use pipelineType instead. #from(23.2)", False)]
	protected internal virtual Type renderPipelineType
	{
		 get { } //Length: 112
	}

	protected internal virtual bool requiresCompatibleRenderPipelineGlobalSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual Shader terrainDetailGrassBillboardShader
	{
		 get { } //Length: 8
	}

	public virtual Shader terrainDetailGrassShader
	{
		 get { } //Length: 8
	}

	public virtual Shader terrainDetailLitShader
	{
		 get { } //Length: 8
	}

	protected RenderPipelineAsset() { }

	protected abstract RenderPipeline CreatePipeline() { }

	protected virtual void EnsureGlobalSettings() { }

	public virtual Shader get_autodeskInteractiveMaskedShader() { }

	public virtual Shader get_autodeskInteractiveShader() { }

	public virtual Shader get_autodeskInteractiveTransparentShader() { }

	public virtual Material get_default2DMaskMaterial() { }

	public virtual Material get_default2DMaterial() { }

	public virtual Material get_defaultLineMaterial() { }

	public virtual Material get_defaultMaterial() { }

	public virtual Material get_defaultParticleMaterial() { }

	public virtual Shader get_defaultShader() { }

	public virtual Shader get_defaultSpeedTree7Shader() { }

	public virtual Shader get_defaultSpeedTree8Shader() { }

	public virtual Shader get_defaultSpeedTree9Shader() { }

	public virtual Material get_defaultTerrainMaterial() { }

	public virtual Material get_defaultUIETC1SupportedMaterial() { }

	public virtual Material get_defaultUIMaterial() { }

	public virtual Material get_defaultUIOverdrawMaterial() { }

	public virtual Type get_pipelineType() { }

	internal string get_pipelineTypeFullName() { }

	public virtual string[] get_prefixedRenderingLayerMaskNames() { }

	public virtual string[] get_renderingLayerMaskNames() { }

	public virtual string get_renderPipelineShaderTag() { }

	protected internal virtual Type get_renderPipelineType() { }

	[CompilerGenerated]
	protected internal virtual bool get_requiresCompatibleRenderPipelineGlobalSettings() { }

	public virtual Shader get_terrainDetailGrassBillboardShader() { }

	public virtual Shader get_terrainDetailGrassShader() { }

	public virtual Shader get_terrainDetailLitShader() { }

	internal RenderPipeline InternalCreatePipeline() { }

	protected virtual void OnDisable() { }

	protected virtual void OnValidate() { }

}

