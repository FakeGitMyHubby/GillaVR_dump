//Type is in global namespace

public static class GillaFadeOthers
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Part> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Look>b__22_0(Part p) { }

	}

	public enum End : int
	{
		Bottom = null,
		Top = null,
	}

	private sealed class Faded
	{
		public float amount; //Field offset: 0x10
		public float nextLook; //Field offset: 0x14
		public readonly List<Part> parts; //Field offset: 0x18

		public Faded() { }

	}

	private sealed class Part
	{
		public Renderer r; //Field offset: 0x10
		public Material[] own; //Field offset: 0x18
		public Material[] worn; //Field offset: 0x20
		public bool hid; //Field offset: 0x28
		public bool dissolves; //Field offset: 0x29

		public Part() { }

	}

	private static readonly int FadeId; //Field offset: 0x0
	private static readonly int BaseMapId; //Field offset: 0x4
	private static readonly int BaseColorId; //Field offset: 0x8
	private static readonly int MainTexId; //Field offset: 0xC
	private static readonly int ColorId; //Field offset: 0x10
	private static readonly Dictionary<NetworkApe, Faded> faded; //Field offset: 0x18
	private static readonly Dictionary<Material, Material> fades; //Field offset: 0x20
	private static readonly List<Renderer> found; //Field offset: 0x28
	private static readonly List<NetworkApe> over; //Field offset: 0x30
	private static MaterialPropertyBlock block; //Field offset: 0x38

	public static bool Any
	{
		 get { } //Length: 132
	}

	private static GillaFadeOthers() { }

	private static void Apply(Part p, float amount, Material fade) { }

	private static void ClearFades() { }

	private static bool Dissolves(Renderer r) { }

	private static Material FadeOf(Material own, Material fade) { }

	private static void Forget() { }

	public static bool get_Any() { }

	private static void Look(NetworkApe ape, Faded f) { }

	private static void PutOn(Part p, Material fade) { }

	public static void Release() { }

	private static void Restore(Part p) { }

	private static bool Same(Material[] a, Material[] b) { }

	public static void Step(Material fade, Func<NetworkApe, bool> gone, float dt) { }

	private static void TakeOff(Part p) { }

}

