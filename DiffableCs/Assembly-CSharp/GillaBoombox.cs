//Type is in global namespace

public class GillaBoombox : MonoBehaviour
{
	public static readonly Color32 Amber; //Field offset: 0x0
	public static readonly Color32 Red; //Field offset: 0x4
	public static readonly Color32 Dark; //Field offset: 0x8
	private static readonly int BaseColorId; //Field offset: 0xC
	private static Bounds[] shopBoxes; //Field offset: 0x10
	public AudioSource source; //Field offset: 0x20
	public PressKey muteKey; //Field offset: 0x28
	public PixelLabel keyFace; //Field offset: 0x30
	public PixelLabel screen; //Field offset: 0x38
	public Renderer lamp; //Field offset: 0x40
	public Bounds[] shop; //Field offset: 0x48
	public float volume; //Field offset: 0x50
	public float fade; //Field offset: 0x54
	private bool muted; //Field offset: 0x58
	private float level; //Field offset: 0x5C
	private float nextCheck; //Field offset: 0x60
	private MaterialPropertyBlock block; //Field offset: 0x68

	public float InShop
	{
		 get { } //Length: 24
	}

	public float Level
	{
		 get { } //Length: 8
	}

	public bool Muted
	{
		 get { } //Length: 8
	}

	private static GillaBoombox() { }

	public GillaBoombox() { }

	private void Awake() { }

	private Vector3 Ears() { }

	private static void ForgetShop() { }

	public float get_InShop() { }

	public float get_Level() { }

	public bool get_Muted() { }

	public static bool InShopArea(Vector3 p) { }

	public float Inside(Vector3 p) { }

	public static float InStep(float length) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKey(PressKey _) { }

	public void SetMuted(bool on) { }

	private void Show() { }

	private void Update() { }

}

