//Type is in global namespace

public static class GillaOutfits
{
	public class Outfit
	{
		public string[] names; //Field offset: 0x10
		public int colour; //Field offset: 0x18
		public int title; //Field offset: 0x1C

		public Outfit() { }

	}

	private struct Spot
	{
		public float time; //Field offset: 0x0
		public Vector3 feet; //Field offset: 0x4
		public float tall; //Field offset: 0x10
		public Vector3 facing; //Field offset: 0x14

	}

	public const int MostSaved = null; //Field offset: 0x0
	private const string Key = null; //Field offset: 0x0
	private static List<Outfit> saved; //Field offset: 0x0

	public static int Count
	{
		 get { } //Length: 60
	}

	public static Outfit At(int i) { }

	public static void Delete(int i) { }

	public static byte FaceOf(Outfit o) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static int get_Count() { }

	public static byte[] IdsOf(Outfit o) { }

	public static bool IsOn(int i) { }

	private static List<Outfit> Load() { }

	private static Outfit Now() { }

	public static bool Save() { }

	private static void Store() { }

	public static void Wear(int i) { }

}

