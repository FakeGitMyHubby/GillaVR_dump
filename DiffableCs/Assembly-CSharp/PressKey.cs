//Type is in global namespace

[RequireComponent(typeof(BoxCollider))]
public class PressKey : MonoBehaviour
{
	private const float NearEnough = null; //Field offset: 0x0
	private static AudioClip click; //Field offset: 0x0
	private const float DepthBelow = null; //Field offset: 0x0
	private const float Release = null; //Field offset: 0x0
	private const float MinDownTime = null; //Field offset: 0x0
	private static AudioSource voice; //Field offset: 0x8
	private static int lastPress; //Field offset: 0x10
	private static Transform[] shared; //Field offset: 0x18
	[Tooltip("What the key types: a digit, or a word like ENTER, UP, DOWN, CLEAR.")]
	public string id; //Field offset: 0x20
	[Tooltip("The points that press it (the ends of the first-person ape's index fingers), left then right.")]
	public Transform[] fingertips; //Field offset: 0x28
	[Tooltip("How thick a fingertip is, metres: it is on the key once it comes this close to it.")]
	public float fingerRadius; //Field offset: 0x30
	[Tooltip("How far above the key's top a fingertip still holds it down, metres.")]
	public float hover; //Field offset: 0x34
	[Tooltip("How far the key goes down while pressed, along its own -Y.")]
	public float travel; //Field offset: 0x38
	[Tooltip("The key's own meshes (not its label): they show Pressed Material while it is down.")]
	public Renderer[] caps; //Field offset: 0x40
	public Material pressedMaterial; //Field offset: 0x48
	[CompilerGenerated]
	private Action<PressKey> Pressed; //Field offset: 0x50
	public Func<PressKey, int, bool> Allow; //Field offset: 0x58
	private Vector3 rest; //Field offset: 0x60
	private BoxCollider box; //Field offset: 0x70
	private Material[][] upMaterials; //Field offset: 0x78
	private Material[][] downMaterials; //Field offset: 0x80
	private bool touching; //Field offset: 0x88
	private bool shownDown; //Field offset: 0x89
	private float depth; //Field offset: 0x8C
	private float heldUntil; //Field offset: 0x90
	private float nextBorrow; //Field offset: 0x94

	public event Action<PressKey> Pressed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public bool IsDown
	{
		 get { } //Length: 52
	}

	private static PressKey() { }

	public PressKey() { }

	[CompilerGenerated]
	public void add_Pressed(Action<PressKey> value) { }

	private void Awake() { }

	private bool Borrow() { }

	public void Click() { }

	private static AudioClip ClickSound() { }

	private bool FingerNear() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ForgetShared() { }

	public bool get_IsDown() { }

	private static bool Pointing(Transform[] tips) { }

	private void Press(int hand) { }

	[CompilerGenerated]
	public void remove_Pressed(Action<PressKey> value) { }

	private void ShowDown(bool down) { }

	private static void Sound(Vector3 at) { }

	private int TouchingHand(float slack) { }

	private void Update() { }

}

