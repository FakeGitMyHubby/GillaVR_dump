//Type is in global namespace

[RequireComponent(typeof(BoxCollider))]
public class GillaDoorButton : MonoBehaviour
{
	private static readonly int BaseColorId; //Field offset: 0x0
	private const float Again = null; //Field offset: 0x0
	public GillaDoor door; //Field offset: 0x20
	[Tooltip("The cap, which goes into the wall (along this object's -Z) while it's pushed, and shows the door's state.")]
	public Transform cap; //Field offset: 0x28
	[Tooltip("How far in front of the cap (m) a hand still pushes it: about a hand's thickness.")]
	public float reach; //Field offset: 0x30
	[Tooltip("How far the cap goes in, metres.")]
	public float travel; //Field offset: 0x34
	[Tooltip("The cap's colour while the door can be worked.")]
	public Color readyColour; //Field offset: 0x38
	[Tooltip("The cap's colour while the door is moving.")]
	public Color busyColour; //Field offset: 0x48
	[Tooltip("Played as it's pushed (one of them).")]
	public AudioClip[] clickSounds; //Field offset: 0x58
	private BoxCollider box; //Field offset: 0x60
	private Renderer capRenderer; //Field offset: 0x68
	private MaterialPropertyBlock block; //Field offset: 0x70
	private Vector3 capRest; //Field offset: 0x78
	private bool touching; //Field offset: 0x84
	private int shown; //Field offset: 0x88
	private float nextPush; //Field offset: 0x8C
	private float depth; //Field offset: 0x90

	public bool ShowsBusy
	{
		 get { } //Length: 16
	}

	private static GillaDoorButton() { }

	public GillaDoorButton() { }

	private void Awake() { }

	public void Click() { }

	public bool get_ShowsBusy() { }

	private void Push(int hand) { }

	private void Show(bool moving) { }

	private int TouchingHand(Player gt) { }

	private void Update() { }

}

