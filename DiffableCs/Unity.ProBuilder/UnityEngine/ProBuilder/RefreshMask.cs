namespace UnityEngine.ProBuilder;

[Flags]
public enum RefreshMask : int
{
	UV = null,
	Colors = null,
	Normals = null,
	Tangents = null,
	Collisions = null,
	Bounds = null,
	All = null,
}

