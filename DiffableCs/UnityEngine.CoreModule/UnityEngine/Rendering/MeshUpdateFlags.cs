namespace UnityEngine.Rendering;

[Flags]
public enum MeshUpdateFlags : int
{
	Default = null,
	DontValidateIndices = null,
	DontResetBoneBounds = null,
	DontNotifyMeshUsers = null,
	DontRecalculateBounds = null,
	DontValidateLodRanges = null,
}

