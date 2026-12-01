//Type is in global namespace

public class GillaTvSong : MonoBehaviour
{
	public AudioSource source; //Field offset: 0x20
	public Bounds[] room; //Field offset: 0x28
	public float volume; //Field offset: 0x30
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

