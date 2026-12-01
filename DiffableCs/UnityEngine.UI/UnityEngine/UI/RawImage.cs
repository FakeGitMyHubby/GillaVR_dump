namespace UnityEngine.UI;

public class RawImage : MaskableGraphic
{
	private Texture m_Texture; //Field offset: 0xD8
	private Rect m_UVRect; //Field offset: 0xE0

	public override Texture mainTexture
	{
		 get { } //Length: 420
	}

	public Texture texture
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public Rect uvRect
	{
		 get { } //Length: 12
		 set { } //Length: 216
	}

	protected RawImage() { }

	public override Texture get_mainTexture() { }

	public Texture get_texture() { }

	public Rect get_uvRect() { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnPopulateMesh(VertexHelper vh) { }

	public void set_texture(Texture value) { }

	public void set_uvRect(Rect value) { }

	public override void SetNativeSize() { }

}

