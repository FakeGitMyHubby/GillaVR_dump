//Type is in global namespace

public class GillaCaveSounds : MonoBehaviour
{
	public Vector3[] wet; //Field offset: 0x20
	public Vector3[] dry; //Field offset: 0x28
	public AudioClip[] wetDrips; //Field offset: 0x30
	public AudioClip[] dryDrips; //Field offset: 0x38
	public AudioClip[] rumbles; //Field offset: 0x40
	public Bounds[] where; //Field offset: 0x48
	public float dripEvery; //Field offset: 0x50
	public float rumbleEvery; //Field offset: 0x54
	public float reach; //Field offset: 0x58
	public float dripVolume; //Field offset: 0x5C
	public float rumbleVolume; //Field offset: 0x60
	private int <Drips>k__BackingField; //Field offset: 0x64
	private int <Rumbles>k__BackingField; //Field offset: 0x68
	private Transform frame; //Field offset: 0x70
	private Transform head; //Field offset: 0x78
	private float nextDrip; //Field offset: 0x80
	private float nextRumble; //Field offset: 0x84
	private float lookAgain; //Field offset: 0x88
	private readonly List<int> near; //Field offset: 0x90

	public int Drips
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Rumbles
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public GillaCaveSounds() { }

	private void Awake() { }

	private void Drip(Vector3 here) { }

	public int get_Drips() { }

	public int get_Rumbles() { }

	private void set_Drips(int value) { }

	private void set_Rumbles(int value) { }

	private void Update() { }

}

