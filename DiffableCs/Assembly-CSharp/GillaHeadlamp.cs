//Type is in global namespace

public class GillaHeadlamp : MonoBehaviour
{
	private static bool <Lit>k__BackingField; //Field offset: 0x0
	public static Nullable<bool> TestPressed; //Field offset: 0x1
	private static GillaHeadlamp instance; //Field offset: 0x8
	public float range; //Field offset: 0x20
	public float angle; //Field offset: 0x24
	public float intensity; //Field offset: 0x28
	public Color colour; //Field offset: 0x2C
	public AudioClip clickOn; //Field offset: 0x40
	public AudioClip clickOff; //Field offset: 0x48
	private Light lamp; //Field offset: 0x50
	private Transform head; //Field offset: 0x58
	private bool was; //Field offset: 0x60

	public static bool Lit
	{
		 get { } //Length: 72
		private set { } //Length: 80
	}

	public GillaHeadlamp() { }

	private static void Forget() { }

	public static bool get_Lit() { }

	public static Light MakeLamp(Transform head, float range, float angle, float intensity, Color colour) { }

	private void OnDestroy() { }

	private static bool Pressed() { }

	public static void Set(bool on) { }

	private static void set_Lit(bool value) { }

	private void Start() { }

	private void Switch() { }

	private void Update() { }

}

