//Type is in global namespace

public class GillaGoreAssets : ScriptableObject
{
	private struct Track
	{
		public Vector3 at; //Field offset: 0x0
		public Vector3 v; //Field offset: 0xC
		public float clear; //Field offset: 0x18

	}

	[Tooltip("Gilla/ApeWounded, with its flesh and noise photos: a wounded body's fur is a copy of this.")]
	public Material wound; //Field offset: 0x18
	[Tooltip("Gilla/GoreInside, its bone photo: what the bones are drawn with, on each wounded body a copy of it.")]
	public Material bone; //Field offset: 0x20
	public Piece[] pieces; //Field offset: 0x28
	[Tooltip("The bits that fly out of a punch.")]
	public Mesh chunk; //Field offset: 0x30
	public Material chunkMaterial; //Field offset: 0x38
	[Tooltip("The chips of bone that fly out with them.")]
	public Material chipMaterial; //Field offset: 0x40
	[Tooltip("Gilla/GoreCrater, the flesh photo: a wound's walls.")]
	public Material lump; //Field offset: 0x48
	[Tooltip("Gilla/GoreSpray: the droplets of a punch's blood.")]
	public Material spray; //Field offset: 0x50
	[Tooltip("Gilla/GoreStrand: the strands still joining what's come apart (GillaStrands).")]
	public Material strand; //Field offset: 0x58
	[Tooltip("Gilla/BloodSplat: blood on the floors and walls (GillaSplatter).")]
	public Material splat; //Field offset: 0x60
	[Tooltip("Gilla/BloodSplat, lit by its own probes: blood on someone's fur (GillaBloodied).")]
	public Material stain; //Field offset: 0x68
	[Tooltip("The sound of a punch landing, one at random (Tools/gilla_punch_sounds.py).")]
	public AudioClip[] punchSounds; //Field offset: 0x70

	public GillaGoreAssets() { }

}

