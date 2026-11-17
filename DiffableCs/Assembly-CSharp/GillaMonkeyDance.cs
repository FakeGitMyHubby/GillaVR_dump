//Type is in global namespace

public class GillaMonkeyDance : MonoBehaviour
{
	[Tooltip("The song he bumps his head to: where it is says where he is in the beat.")]
	public GillaTvSong song; //Field offset: 0x20
	[Tooltip("The song's beats a minute.")]
	public float bpm; //Field offset: 0x28
	[Tooltip("Where in the song its first beat falls (s).")]
	public float firstBeat; //Field offset: 0x2C
	[Tooltip("How far his head bumps down on the beat (degrees).")]
	public float nod; //Field offset: 0x30
	[Tooltip("How far his head tips side to side over two beats (degrees).")]
	public float tip; //Field offset: 0x34
	[Tooltip("How much of the bump his chest takes (degrees).")]
	public float chest; //Field offset: 0x38
	private Transform spine; //Field offset: 0x40
	private Transform neck; //Field offset: 0x48
	private Transform head; //Field offset: 0x50
	private Transform[] posed; //Field offset: 0x58
	private Quaternion[] rest; //Field offset: 0x60
	private Vector3 leftLocal; //Field offset: 0x68
	private Vector3 aheadLocal; //Field offset: 0x74
	private bool ready; //Field offset: 0x80

	public float Beat
	{
		 get { } //Length: 184
	}

	public GillaMonkeyDance() { }

	private void Awake() { }

	public static float Bump(float beat) { }

	public float get_Beat() { }

	private void LateUpdate() { }

}

