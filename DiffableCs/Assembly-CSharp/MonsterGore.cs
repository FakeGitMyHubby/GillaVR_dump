//Type is in global namespace

public class MonsterGore : ScriptableObject
{
	[CompilerGenerated]
	private struct <>c__DisplayClass12_0
	{
		public GameObject m; //Field offset: 0x0

	}

	public class Limb
	{
		public GoreSection section; //Field offset: 0x10
		public string bone; //Field offset: 0x18
		public Vector3 from; //Field offset: 0x20
		public Vector3 to; //Field offset: 0x2C
		public float radius; //Field offset: 0x38

		public Limb() { }

	}

	public Mesh mesh; //Field offset: 0x18
	public float units; //Field offset: 0x20
	[Tooltip("Which section each of `mesh`'s points is in (a GoreSection).")]
	public byte[] sectionOf; //Field offset: 0x28
	public Limb[] limbs; //Field offset: 0x30
	public Arm[] arms; //Field offset: 0x38
	public Piece[] pieces; //Field offset: 0x40
	[Tooltip("Gilla/MonsterWounded, with its flesh and noise photos: a wounded monster's skin is a copy of this.")]
	public Material wound; //Field offset: 0x48
	public Material flesh; //Field offset: 0x50
	[Tooltip("It has legs (or it's on its arms, and has none).")]
	public bool legs; //Field offset: 0x58

	public MonsterGore() { }

}

