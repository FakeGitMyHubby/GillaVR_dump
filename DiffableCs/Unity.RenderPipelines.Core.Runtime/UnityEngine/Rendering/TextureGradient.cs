namespace UnityEngine.Rendering;

public class TextureGradient : T
{
	private int <textureSize>k__BackingField; //Field offset: 0x10
	private Gradient m_Gradient; //Field offset: 0x18
	private Texture2D m_Texture; //Field offset: 0x20
	private int m_RequestedTextureSize; //Field offset: 0x28
	private bool m_IsTextureDirty; //Field offset: 0x2C
	private bool m_Precise; //Field offset: 0x2D
	public GradientMode mode; //Field offset: 0x30
	public ColorSpace colorSpace; //Field offset: 0x34

	public GradientAlphaKey[] alphaKeys
	{
		 get { } //Length: 20
	}

	public GradientColorKey[] colorKeys
	{
		 get { } //Length: 20
	}

	public int textureSize
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public TextureGradient(Gradient baseCurve) { }

	public TextureGradient(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys, GradientMode mode = null, ColorSpace colorSpace = null, int requestedTextureSize = null, bool precise = null) { }

	public void Dispose() { }

	public Color Evaluate(float time) { }

	public GradientAlphaKey[] get_alphaKeys() { }

	public GradientColorKey[] get_colorKeys() { }

	public int get_textureSize() { }

	public Texture2D GetTexture() { }

	private static GraphicsFormat GetTextureFormat() { }

	private void Rebuild(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys, GradientMode mode, ColorSpace colorSpace, int requestedTextureSize, bool precise) { }

	public void Release() { }

	private void set_textureSize(int value) { }

	public void SetDirty() { }

	public void SetKeys(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys, GradientMode mode, ColorSpace colorSpace) { }

}

