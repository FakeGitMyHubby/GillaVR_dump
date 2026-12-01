//Type is in global namespace

public class GillaBalloonBucket : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<GillaItem> <>9__129_0; //Field offset: 0x8
		public static Predicate<GillaItem> <>9__141_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <HandedIn>b__129_0(GillaItem c) { }

		internal bool <Pour>b__141_0(GillaItem s) { }

	}

	private static readonly List<GillaBalloonBucket> all; //Field offset: 0x0
	private static readonly List<GillaWaterBalloon> yours; //Field offset: 0x8
	private static readonly float[] lastAt; //Field offset: 0x10
	public GameObject balloon; //Field offset: 0x20
	public GameObject egg; //Field offset: 0x28
	public float eggChance; //Field offset: 0x30
	public Vector3 mouth; //Field offset: 0x34
	public float mouthRadius; //Field offset: 0x40
	public float below; //Field offset: 0x44
	public float above; //Field offset: 0x48
	public AudioClip[] grabSounds; //Field offset: 0x50

	private static GillaBalloonBucket() { }

	public GillaBalloonBucket() { }

	public static GillaItem Dispense(int hand, Vector3 at) { }

	private static void Hook() { }

	private GillaItem Make(Vector3 at) { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	private bool Reaches(Vector3 at) { }

}

