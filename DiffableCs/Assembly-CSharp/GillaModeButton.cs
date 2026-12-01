//Type is in global namespace

public class GillaModeButton : MonoBehaviour
{
	private static readonly int BaseColorId; //Field offset: 0x0
	public string room; //Field offset: 0x20
	public Transform arrive; //Field offset: 0x28
	public Transform cap; //Field offset: 0x30
	public Renderer lamp; //Field offset: 0x38
	public float reach; //Field offset: 0x40
	public float travel; //Field offset: 0x44
	public Color readyColour; //Field offset: 0x48
	public Color busyColour; //Field offset: 0x58
	public AudioClip[] clickSounds; //Field offset: 0x68
	private BoxCollider box; //Field offset: 0x70
	private Renderer shows; //Field offset: 0x78
	private MaterialPropertyBlock block; //Field offset: 0x80
	private Vector3 capRest; //Field offset: 0x88
	private bool touching; //Field offset: 0x94
	private int shown; //Field offset: 0x98
	private float nextPush; //Field offset: 0x9C
	private float depth; //Field offset: 0xA0

	private bool Busy
	{
		 get { } //Length: 36
	}

	public bool ShowsBusy
	{
		 get { } //Length: 16
	}

	private static GillaModeButton() { }

	public GillaModeButton() { }

	public static bool Arrival(Lobby kind, out Transform at) { }

	private void Awake() { }

	public void Click() { }

	private bool get_Busy() { }

	public bool get_ShowsBusy() { }

	private void Push(int hand) { }

	private void Show(bool busy) { }

	private int TouchingHand(Player gt) { }

	private void Update() { }

}

