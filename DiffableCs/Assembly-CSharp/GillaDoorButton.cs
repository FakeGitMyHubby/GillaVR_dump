//Type is in global namespace

public class GillaDoorButton : MonoBehaviour
{
	private static readonly int BaseColorId; //Field offset: 0x0
	public GillaDoor door; //Field offset: 0x20
	public Transform cap; //Field offset: 0x28
	public float reach; //Field offset: 0x30
	public float travel; //Field offset: 0x34
	public Color readyColour; //Field offset: 0x38
	public Color busyColour; //Field offset: 0x48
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

