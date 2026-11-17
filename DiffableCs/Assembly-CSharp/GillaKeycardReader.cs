//Type is in global namespace

public class GillaKeycardReader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		public GillaItemDirector <>4__this; //Field offset: 0x10
		public bool online; //Field offset: 0x18

		public <>c__DisplayClass45_0() { }

		internal bool <Lying>b__0(GillaItem i) { }

	}

	private static readonly int BaseColorId; //Field offset: 0x0
	private const float Again = null; //Field offset: 0x0
	public GillaDoor door; //Field offset: 0x20
	[Tooltip("The strip of light (a plain colour: red shut, green open).")]
	public Renderer strip; //Field offset: 0x28
	[Tooltip("How near its middle (m) the card has to come, and a hand.")]
	public float reach; //Field offset: 0x30
	[Tooltip("How near its middle (m) the card has to come, and a hand.")]
	public float handReach; //Field offset: 0x34
	[Tooltip("How long the door stays open (s).")]
	public float stayOpen; //Field offset: 0x38
	public AudioClip acceptSound; //Field offset: 0x40
	public AudioClip denySound; //Field offset: 0x48
	public Color lockedColour; //Field offset: 0x50
	public Color openColour; //Field offset: 0x60
	private MaterialPropertyBlock block; //Field offset: 0x70
	private int shown; //Field offset: 0x78
	private bool touching; //Field offset: 0x7C
	private float nextTry; //Field offset: 0x80
	private float openSince; //Field offset: 0x84

	public bool ShowsOpen
	{
		 get { } //Length: 16
	}

	private static GillaKeycardReader() { }

	public GillaKeycardReader() { }

	[CompilerGenerated]
	private bool <SomeoneInDoorway>g__In|21_0(Vector3 p, ref <>c__DisplayClass21_0 unnamed_param_1) { }

	private void Beep(AudioClip clip, float buzz) { }

	private bool CardHere() { }

	public bool get_ShowsOpen() { }

	private bool HandHere(Player gt) { }

	private void Show(bool open) { }

	private bool SomeoneInDoorway() { }

	private void Update() { }

}

