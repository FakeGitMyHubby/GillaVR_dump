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

	private static List<Outfit> cueOutline; //Field offset: 0x0
	internal static List<Outfit> saved; //Field offset: 0x8

	public static int Count
	{
		 get { } //Length: 124
	}

	public static int WaveBand
	{
		 get { } //Length: 60
	}

	public static Outfit At(int i) { }

	public static void BakeDust(int cue) { }

	private static Outfit BlendEcho() { }

	private static List<Outfit> BounceChainRows() { }

	public static byte[] BuildBeam(Outfit phase) { }

	public static byte[] CountMist(Outfit cue) { }

	public static void Delete(int i) { }

	public static byte EaseNoiseMist(Outfit rows) { }

	public static byte FaceOf(Outfit o) { }

	public static bool FillArc() { }

	private static void Forget() { }

	public static int get_Count() { }

	public static int get_WaveBand() { }

	public static Outfit GroupTrail(int rim) { }

	private static void HoldZone() { }

	public static byte[] IdsOf(Outfit o) { }

	public static bool IsOn(int i) { }

	private static List<Outfit> Load() { }

	private static Outfit Now() { }

	public static void PairNodeTiles(int line) { }

	private static Outfit PickArm() { }

	private static void PoseGroup() { }

	public static bool RaiseExtent(int rim) { }

	public static bool Save() { }

	public static bool ScaleCurve() { }

	public static bool SnapRim(int step) { }

	private static void Store() { }

	public static void TiltBones(int edge) { }

	public static Outfit TiltPalm(int weight) { }

	public static byte ToggleBandStripe(Outfit range) { }

	public static void Wear(int i) { }

	public static void WeighStyle(int line) { }

	private static List<Outfit> WrapDial() { }

}

