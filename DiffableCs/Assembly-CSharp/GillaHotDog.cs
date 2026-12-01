//Type is in global namespace

public class GillaHotDog : MonoBehaviour, Func<IAsyncResult, TResult>
{
	public Renderer[] stages; //Field offset: 0x20
	public float[] farEnd; //Field offset: 0x28
	public Transform biteAt; //Field offset: 0x30
	public AudioClip[] chomps; //Field offset: 0x38
	public float reach; //Field offset: 0x40
	public float every; //Field offset: 0x44
	public bool feeds; //Field offset: 0x48
	private int <Bites>k__BackingField; //Field offset: 0x4C
	private CosmeticToy toy; //Field offset: 0x50
	private bool live; //Field offset: 0x58
	private int hand; //Field offset: 0x5C
	private float next; //Field offset: 0x60
	private float growAt; //Field offset: 0x64
	private float popped; //Field offset: 0x68
	private Vector3 size; //Field offset: 0x6C

	public int Bites
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 28
	}

	public bool Eaten
	{
		 get { } //Length: 40
	}

	public GillaHotDog() { }

	private void Awake() { }

	private void Bite(Vector3 mouth) { }

	public Vector3 FarEnd() { }

	public int get_Bites() { }

	public int get_Count() { }

	public bool get_Eaten() { }

	private void GrowBack() { }

	public bool LetGo(Vector3 velocity) { }

	public void Live() { }

	public static Vector3 Mouth(Transform head) { }

	private void set_Bites(int value) { }

	public void Show(int bites) { }

	public void Taken(int h) { }

	private void Update() { }

}

