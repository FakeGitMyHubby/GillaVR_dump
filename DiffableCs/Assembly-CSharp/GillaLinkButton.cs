//Type is in global namespace

public class GillaLinkButton : MonoBehaviour
{
	public static Action<GillaLinkButton> OpenInstead; //Field offset: 0x0
	public string url; //Field offset: 0x20
	public float hold; //Field offset: 0x28
	public Transform fill; //Field offset: 0x30
	public AudioClip openSound; //Field offset: 0x38
	public bool store; //Field offset: 0x40
	private Action Opened; //Field offset: 0x48
	private PressKey key; //Field offset: 0x50
	private Collider box; //Field offset: 0x58
	private float next; //Field offset: 0x60
	private float held; //Field offset: 0x64
	private bool spent; //Field offset: 0x68

	public event Action Opened
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public float Held
	{
		 get { } //Length: 56
	}

	public GillaLinkButton() { }

	public void add_Opened(Action value) { }

	public float get_Held() { }

	private bool MouseOn() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Open() { }

	public static void OpenStore(string web) { }

	private void Pressed(PressKey _) { }

	public void remove_Opened(Action value) { }

	private void Show() { }

	private void Update() { }

}

