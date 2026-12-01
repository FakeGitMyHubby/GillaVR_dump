namespace UnityEngine;

public struct SecondarySpriteTexture : JaggedSpan<InternalMeshRendererSettings>
{
	public string name; //Field offset: 0x0
	public Texture2D texture; //Field offset: 0x8

	public bool Equals(SecondarySpriteTexture other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(SecondarySpriteTexture lhs, SecondarySpriteTexture rhs) { }

	public static bool op_Inequality(SecondarySpriteTexture lhs, SecondarySpriteTexture rhs) { }

}

