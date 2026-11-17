//Type is in global namespace

public class GillaTvSong : MonoBehaviour
{
	private const float Ease = null; //Field offset: 0x0
	private const float OutOfStep = null; //Field offset: 0x0
	public AudioSource source; //Field offset: 0x20
	[Tooltip("Where it's heard, in this object's own space: the room, and the ledge outside its door.")]
	public Bounds[] room; //Field offset: 0x28
	[Range(0, 1)]
	[Tooltip("How loud it plays at its loudest. The song's mastered loud (-10.8 LUFS, the shop's -25.1), so this is low for the same loudness as the boombox.")]
	public float volume; //Field offset: 0x30
	[Tooltip("Metres in from the edges over which it fades in.")]
	public float fade; //Field offset: 0x34
	private float level; //Field offset: 0x38
	private float nextCheck; //Field offset: 0x3C

	public float Length
	{
		 get { } //Length: 208
	}

	public float Level
	{
		 get { } //Length: 8
	}

	public float SongTime
	{
		 get { } //Length: 396
	}

	public GillaTvSong() { }

	private Vector3 Ears() { }

	public float get_Length() { }

	public float get_Level() { }

	public float get_SongTime() { }

	public float Inside(Vector3 p) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

}

