//Type is in global namespace

[RequireComponent(typeof(BoxCollider))]
public class GillaModeButton : MonoBehaviour
{
	private const float Again = null; //Field offset: 0x0
	private static readonly int BaseColorId; //Field offset: 0x0
	[Tooltip("The mode's lobby: MONSTER for BE THE MONSTER's, SPLASH for DON'T SPLASH's, empty for the regular game's (NetworkBootstrap.KindOf).")]
	public string room; //Field offset: 0x20
	[Tooltip("Where you're put: your feet there, facing along its forward.")]
	public Transform arrive; //Field offset: 0x28
	[Tooltip("The cap, which goes in (along this object's -Z) while it's pushed.")]
	public Transform cap; //Field offset: 0x30
	[Tooltip("A lamp by it that shows whether it can be pushed (readyColour) or was just pushed (busyColour); with none, the cap does.")]
	public Renderer lamp; //Field offset: 0x38
	[Tooltip("How far in front of the cap (m) a hand still pushes it.")]
	public float reach; //Field offset: 0x40
	[Tooltip("How far the cap goes in, metres.")]
	public float travel; //Field offset: 0x44
	public Color readyColour; //Field offset: 0x48
	[Tooltip("For a moment after it's pushed.")]
	public Color busyColour; //Field offset: 0x58
	[Tooltip("Played as it's pushed (one of them).")]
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

