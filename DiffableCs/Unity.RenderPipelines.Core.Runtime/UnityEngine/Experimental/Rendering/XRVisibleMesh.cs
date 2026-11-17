namespace UnityEngine.Experimental.Rendering;

internal class XRVisibleMesh
{
	private static readonly ProfilingSampler k_VisibleMeshProfilingSampler; //Field offset: 0x0
	private XRPass m_Pass; //Field offset: 0x10
	private Mesh m_CombinedMesh; //Field offset: 0x18
	private int m_CombinedMeshHashCode; //Field offset: 0x20

	internal bool hasValidVisibleMesh
	{
		 get { } //Length: 184
	}

	private static XRVisibleMesh() { }

	internal XRVisibleMesh(XRPass xrPass) { }

	private void CreateVisibleMeshCombined() { }

	internal void Dispose() { }

	internal bool get_hasValidVisibleMesh() { }

	private bool IsVisibleMeshSupported() { }

	internal void RenderVisibleMeshCustomMaterial(CommandBuffer cmd, float occlusionMeshScale, Material material, MaterialPropertyBlock materialBlock, int shaderPass, bool yFlip = null) { }

	private bool TryGetVisibleMeshCombinedHashCode(out int hashCode) { }

	internal void UpdateCombinedMesh() { }

}

