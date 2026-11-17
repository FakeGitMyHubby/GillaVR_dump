//Type is in global namespace

public class GillaHeadlamp : MonoBehaviour
{
	[CompilerGenerated]
	private static bool <Lit>k__BackingField; //Field offset: 0x0
	private static GillaHeadlamp instance; //Field offset: 0x8
	[Tooltip("How far it reaches (m), how wide (degrees), how bright.")]
	public float range; //Field offset: 0x20
	[Tooltip("How far it reaches (m), how wide (degrees), how bright.")]
	public float angle; //Field offset: 0x24
	[Tooltip("How far it reaches (m), how wide (degrees), how bright.")]
	public float intensity; //Field offset: 0x28
	public Color colour; //Field offset: 0x2C
	public AudioClip clickOn; //Field offset: 0x40
	public AudioClip clickOff; //Field offset: 0x48
	private Light lamp; //Field offset: 0x50
	private Transform head; //Field offset: 0x58
	private bool was; //Field offset: 0x60

	public static bool Lit
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 80
	}

	public GillaHeadlamp() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static bool get_Lit() { }

	public static Light MakeLamp(Transform head, float range, float angle, float intensity, Color colour) { }

	private void OnDestroy() { }

	private static bool Pressed() { }

	public static void Set(bool on) { }

	[CompilerGenerated]
	private static void set_Lit(bool value) { }

	private void Start() { }

	private void Switch() { }

	private void Update() { }

}

