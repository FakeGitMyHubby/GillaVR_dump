namespace UnityEngine.Rendering.Universal;

public class CullContextData : ContextItem
{
	internal Nullable<ScriptableRenderContext> m_RenderContext; //Field offset: 0x10

	public CullContextData() { }

	public CullingResults Cull(ref ScriptableCullingParameters parameters) { }

	public void CullShadowCasters(CullingResults cullingResults, ShadowCastersCullingInfos shadowCastersCullingInfos) { }

	public override void Reset() { }

	public void SetRenderContext(in ScriptableRenderContext renderContext) { }

}

