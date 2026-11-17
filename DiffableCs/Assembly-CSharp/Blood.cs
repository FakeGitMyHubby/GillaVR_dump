//Type is in global namespace

public static class Blood
{
	private static Mesh s_drop; //Field offset: 0x0
	private const int ChainMostBits = null; //Field offset: 0x0
	private const int ChainMostDrops = null; //Field offset: 0x0
	private const float Most = null; //Field offset: 0x0
	private const float Thin = null; //Field offset: 0x0
	private const float Lately = null; //Field offset: 0x0
	private const float Least = null; //Field offset: 0x0
	private const int IgnoreLayers = null; //Field offset: 0x0
	private const float Budget = null; //Field offset: 0x0
	private static GillaGoreAssets s_gore; //Field offset: 0x8
	private static readonly ProfilerMarker BloodMark; //Field offset: 0x10
	private static readonly Color Dark; //Field offset: 0x18
	private static readonly Color Bright; //Field offset: 0x28
	private static float let; //Field offset: 0x38
	private static float letAt; //Field offset: 0x3C
	private static ParticleSystem chainDrops; //Field offset: 0x40
	private static ParticleSystem chainBits; //Field offset: 0x48

	private static GillaGoreAssets Gore
	{
		 get { } //Length: 280
	}

	private static Blood() { }

	public static void Burst(Vector3 at, Vector3 dir, Material mat, float size = null) { }

	public static void Chain(Vector3 at, Vector3 dir, int drops, int bits = null) { }

	private static ParticleSystem ChainSystem(ref ParticleSystem kept, bool bits) { }

	private static Mesh Drop() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Fresh() { }

	private static GillaGoreAssets get_Gore() { }

	private static ParticleSystem Particles(string name, Transform at, Vector3 dir, Material mat, float seconds, int most) { }

	private static AnimationCurve Pulses(int count) { }

	public static void Punch(Transform at, Vector3 dir, Material mat) { }

	private static Material RoomLit(Material given) { }

	public static float Share(float want) { }

	private static short Some(float n) { }

	public static void Spray(Transform at, Vector3 dir, Material mat, float seconds, int burst, int pulses, float fine = null) { }

	public static void WarmChain(Vector3 at) { }

	public static void Yolk(Vector3 at, Vector3 dir) { }

}

