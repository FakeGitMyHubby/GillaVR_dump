//Type is in global namespace

public static class Surfaces
{
	private static readonly Dictionary<Collider, SurfaceKind> known; //Field offset: 0x0
	private static readonly List<string> names; //Field offset: 0x8
	private static readonly int BaseMap; //Field offset: 0x10
	private static readonly Collider[] near; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"kind", "words"})]
	private static readonly ValueTuple<SurfaceKind, string[]>[] Words; //Field offset: 0x20

	private static Surfaces() { }

	private static SurfaceKind Find(Collider c) { }

	public static SurfaceKind KindOf(Collider c) { }

	public static bool Play(AudioSource src, Collider surface, float loud, float pitchMin = null, float pitchMax = null) { }

	public static Collider Under(Vector3 at, float radius, int layers) { }

}

