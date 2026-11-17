namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class TextureParameter
{
	public TextureDimension dimension; //Field offset: 0x20

	public TextureParameter(Texture value, bool overrideState = null) { }

	public TextureParameter(Texture value, TextureDimension dimension, bool overrideState = null) { }

	public override int GetHashCode() { }

}

