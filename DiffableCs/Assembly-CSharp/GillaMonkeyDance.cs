//Type is in global namespace

public class GillaMonkeyDance : MonoBehaviour
{
	public GillaTvSong song; //Field offset: 0x20
	public float bpm; //Field offset: 0x28
	public float firstBeat; //Field offset: 0x2C
	public float nod; //Field offset: 0x30
	public float tip; //Field offset: 0x34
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

