//Type is in global namespace

public class MonsterPick : MonoBehaviour
{
	internal static readonly Vector3 SpikeTip; //Field offset: 0x0
	internal static readonly Vector3 SpikeBase; //Field offset: 0xC
	internal static readonly Vector3 EdgeTip; //Field offset: 0x18
	internal static readonly Vector3 EdgeBase; //Field offset: 0x24
	internal static readonly Vector3 Balance; //Field offset: 0x30
	private static MonsterPick yours; //Field offset: 0x40
	private static Transform yourHand; //Field offset: 0x48
	private static float tryAgainAt; //Field offset: 0x50
	private GillaItem item; //Field offset: 0x20
	private GillaPickaxe pick; //Field offset: 0x28
	private float fitted; //Field offset: 0x30
	private float unheldSince; //Field offset: 0x34

	public static GillaPickaxe Yours
	{
		 get { } //Length: 196
	}

	private static MonsterPick() { }

	public MonsterPick() { }

	private void Awake() { }

	public static void Disarm() { }

	private static void Fierce(GillaPickaxe p) { }

	private void Fit(Transform hand) { }

	public static bool For(Entry e) { }

	public static GillaPickaxe get_Yours() { }

	public static void Keep(Transform hand) { }

	private static void Remove(MonsterPick p) { }

	private void Update() { }

}

