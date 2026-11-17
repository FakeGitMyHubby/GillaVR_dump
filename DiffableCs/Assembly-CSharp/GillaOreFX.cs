//Type is in global namespace

public class GillaOreFX
{
	private readonly GillaOreVeins veins; //Field offset: 0x10
	private ParticleSystem chips; //Field offset: 0x18
	private ParticleSystem flares; //Field offset: 0x20
	private ParticleSystem sparks; //Field offset: 0x28
	private bool made; //Field offset: 0x30

	public GillaOreFX(GillaOreVeins veins) { }

	public void Break(GillaOre ore, Kind kind, Vector3 at, Vector3 normal) { }

	private void Chips(Vector3 at, Vector3 normal, Look look, int many, float size0, float size1, float life0, float life1, float speed0, float speed1, float spread) { }

	public void Hit(GillaOre ore, Kind kind, Vector3 at, Vector3 normal) { }

	private bool Make() { }

	private static ParticleSystem Particles(Transform root, string name, Material material, int most) { }

}

