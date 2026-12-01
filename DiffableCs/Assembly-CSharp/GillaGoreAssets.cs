//Type is in global namespace

public class GillaGoreAssets : ScriptableObject
{
	private struct Track
	{
		public Vector3 at; //Field offset: 0x0
		public Vector3 v; //Field offset: 0xC
		public float clear; //Field offset: 0x18

	}

	public Material wound; //Field offset: 0x18
	public Material bone; //Field offset: 0x20
	public Piece[] pieces; //Field offset: 0x28
	public Mesh chunk; //Field offset: 0x30
	public Material chunkMaterial; //Field offset: 0x38
	public Material chipMaterial; //Field offset: 0x40
	public Material lump; //Field offset: 0x48
	public Material spray; //Field offset: 0x50
	public Material strand; //Field offset: 0x58
	public Material splat; //Field offset: 0x60
	public Material stain; //Field offset: 0x68
	public AudioClip[] punchSounds; //Field offset: 0x70
	public AudioClip[] biteSounds; //Field offset: 0x78
	public AudioClip[] chewSounds; //Field offset: 0x80
	public AudioClip[] ripSounds; //Field offset: 0x88

	public GillaGoreAssets() { }

}

