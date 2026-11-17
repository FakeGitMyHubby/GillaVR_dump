//Type is in global namespace

public class GillaBoombox : MonoBehaviour
{
	private const float Ease = null; //Field offset: 0x0
	public static readonly Color32 Amber; //Field offset: 0x0
	private const float OutOfStep = null; //Field offset: 0x0
	public const string MutedKey = null; //Field offset: 0x0
	public static readonly Color32 Red; //Field offset: 0x4
	public static readonly Color32 Dark; //Field offset: 0x8
	private static readonly int BaseColorId; //Field offset: 0xC
	public AudioSource source; //Field offset: 0x20
	public PressKey muteKey; //Field offset: 0x28
	[Tooltip("The MUTE key's face.")]
	public PixelLabel keyFace; //Field offset: 0x30
	[Tooltip("The little screen in the tuner's window.")]
	public PixelLabel screen; //Field offset: 0x38
	[Tooltip("The lamp by the key: green while it plays, red while it's muted.")]
	public Renderer lamp; //Field offset: 0x40
	[Tooltip("The shop's spaces, in world space: you hear it while your head's in one.")]
	public Bounds[] shop; //Field offset: 0x48
	[Range(0, 1)]
	[Tooltip("How loud it plays at its loudest (the user: \"make sure the music isn't very loud\", then \"make it even quieter\").")]
	public float volume; //Field offset: 0x50
	[Tooltip("Metres in from the shop's edges over which it fades in.")]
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

	private Vector3 Ears() { }

	public float get_InShop() { }

	public float get_Level() { }

	public bool get_Muted() { }

	public float Inside(Vector3 p) { }

	public static float InStep(float length) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKey(PressKey _) { }

	public void SetMuted(bool on) { }

	private void Show() { }

	private void Update() { }

}

