namespace UnityEngine.UIElements.UIR;

internal class VectorImageRenderInfo
{
	public int useCount; //Field offset: 0x18
	public GradientRemap firstGradientRemap; //Field offset: 0x20
	public Alloc gradientSettingsAlloc; //Field offset: 0x28
	public Texture2D atlas; //Field offset: 0x40

	public VectorImageRenderInfo() { }

	public void Reset() { }

}

