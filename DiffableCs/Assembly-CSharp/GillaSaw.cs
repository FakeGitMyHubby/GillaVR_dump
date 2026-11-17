//Type is in global namespace

public static class GillaSaw
{
	public const byte Door = null; //Field offset: 0x0
	public const float Width = null; //Field offset: 0x0
	public const float BiteEvery = null; //Field offset: 0x0
	private const float MostCutWait = null; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ready", "then", "since"})]
	private static readonly List<ValueTuple<Func<bool>, Action, float>> waitingCuts; //Field offset: 0x0

	public static int CutsWaiting
	{
		 get { } //Length: 112
	}

	private static GillaSaw() { }

	public static bool ArmOf(GoreSection s, out ApePart part) { }

	public static void Bite(Dismemberment copy, GoreSection section, int slot, Along along, Vector3 middle, Vector3 way, Vector3 half, bool bleed) { }

	public static void CutPart(Dismemberment copy, ApePart part, Along along, Vector3 impulse) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ForgetCuts() { }

	public static int get_CutsWaiting() { }

	public static bool PartOf(GoreSection s, out ApePart part) { }

	internal static void PumpCuts() { }

	public static bool Resawable(Dismemberment copy, ApePart part) { }

	public static void Spurt(GillaWounds w, GoreSection section, Vector3 middle, Vector3 way, Vector3 half, Material blood) { }

	public static void WhenCut(Func<bool> ready, Action then) { }

}

