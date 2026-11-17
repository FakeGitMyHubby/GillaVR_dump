//Type is in global namespace

public class Debris : MonoBehaviour
{
	private static Material material; //Field offset: 0x0
	private const int Solid = null; //Field offset: 0x0
	private static Mesh cube; //Field offset: 0x8
	private static readonly Color ChipLight; //Field offset: 0x10
	private static readonly Color ChipDark; //Field offset: 0x20
	private static readonly Color DustLight; //Field offset: 0x30
	private static readonly Color DustDark; //Field offset: 0x40
	private ParticleSystem chips; //Field offset: 0x20
	private ParticleSystem dust; //Field offset: 0x28

	private static Debris() { }

	public Debris() { }

	public void Chips(Vector3 at, Vector3 outward, int count, float force = null, float spread = null) { }

	private bool Ensure() { }

	private ParticleSystem Make(string name, float gravity, int max, bool collide, AnimationCurve size) { }

	public static Debris On(Component owner) { }

	public void Puff(Vector3 at, Vector3 outward, Vector3 side, float width, int count, float force = null) { }

	private static Vector3 Side(Vector3 outward) { }

}

