//Type is in global namespace

[RequireComponent(typeof(PressKey))]
public class GillaLinkButton : MonoBehaviour
{
	public static Action<GillaLinkButton> OpenInstead; //Field offset: 0x0
	private const float Again = null; //Field offset: 0x0
	private const float Drain = null; //Field offset: 0x0
	[Tooltip("Where it takes you (with Store, where it takes you if the headset won't open the store).")]
	public string url; //Field offset: 0x20
	[Tooltip("Seconds it has to be held down before it opens: 0, a poke opens it.")]
	public float hold; //Field offset: 0x28
	[Tooltip("What fills along its own X while it's held (its X scale 0 to 1, from its left end), if anything.")]
	public Transform fill; //Field offset: 0x30
	[Tooltip("Played where it is as it opens, if anything.")]
	public AudioClip openSound; //Field offset: 0x38
	[Tooltip("GILLA's page in the Meta store, over the game (OpenStore), rather than Url in the browser.")]
	public bool store; //Field offset: 0x40
	[CompilerGenerated]
	private Action Opened; //Field offset: 0x48
	private PressKey key; //Field offset: 0x50
	private Collider box; //Field offset: 0x58
	private float next; //Field offset: 0x60
	private float held; //Field offset: 0x64
	private bool spent; //Field offset: 0x68

	public event Action Opened
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public float Held
	{
		 get { } //Length: 56
	}

	public GillaLinkButton() { }

	[CompilerGenerated]
	public void add_Opened(Action value) { }

	public float get_Held() { }

	private bool MouseOn() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Open() { }

	public static void OpenStore(string web) { }

	private void Pressed(PressKey _) { }

	[CompilerGenerated]
	public void remove_Opened(Action value) { }

	private void Show() { }

	private void Update() { }

}

