//Type is in global namespace

public class PressKey : MonoBehaviour
{
	private static AudioClip click; //Field offset: 0x0
	private static AudioSource voice; //Field offset: 0x8
	private static int lastPress; //Field offset: 0x10
	private static Transform[] shared; //Field offset: 0x18
	public string id; //Field offset: 0x20
	public Transform[] fingertips; //Field offset: 0x28
	public float fingerRadius; //Field offset: 0x30
	public float hover; //Field offset: 0x34
	public float travel; //Field offset: 0x38
	public Renderer[] caps; //Field offset: 0x40
	public Material pressedMaterial; //Field offset: 0x48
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
	private float awakeAt; //Field offset: 0x98

	public event Action<PressKey> Pressed
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public bool IsDown
	{
		 get { } //Length: 52
	}

	private static PressKey() { }

	public PressKey() { }

	public void add_Pressed(Action<PressKey> value) { }

	private void Awake() { }

	private bool Borrow() { }

	public void Click() { }

	private static AudioClip ClickSound() { }

	private bool FingerNear() { }

	private static void ForgetShared() { }

	public bool get_IsDown() { }

	private static bool Pointing(Transform[] tips) { }

	private void Press(int hand) { }

	public void remove_Pressed(Action<PressKey> value) { }

	private void ShowDown(bool down) { }

	private static void Sound(Vector3 at) { }

	private int TouchingHand(float slack) { }

	private void Update() { }

}

