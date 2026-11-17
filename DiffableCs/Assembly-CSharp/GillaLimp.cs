//Type is in global namespace

[DefaultExecutionOrder(150)]
public class GillaLimp : MonoBehaviour
{
	private const float EaseBack = null; //Field offset: 0x0
	private const float NoWordAfter = null; //Field offset: 0x0
	private NetworkApe who; //Field offset: 0x20
	private ApeAvatarDriver driver; //Field offset: 0x28
	private GillaCorpse limp; //Field offset: 0x30
	private Transform[] real; //Field offset: 0x38
	private Transform[] copied; //Field offset: 0x40
	private Vector3[] startedAt; //Field offset: 0x48
	private Vector3[] posedAt; //Field offset: 0x50
	private Vector3[] drawnAt; //Field offset: 0x58
	private Vector3[] easedAt; //Field offset: 0x60
	private Quaternion[] startedTurned; //Field offset: 0x68
	private Quaternion[] posedTurned; //Field offset: 0x70
	private Quaternion[] drawnTurned; //Field offset: 0x78
	private Quaternion[] easedTurned; //Field offset: 0x80
	private bool heard; //Field offset: 0x88
	private bool pushed; //Field offset: 0x89
	private Vector3 way; //Field offset: 0x8C
	private float since; //Field offset: 0x98
	private float easing; //Field offset: 0x9C

	public Vector3 Eyes
	{
		 get { } //Length: 152
	}

	public Vector3 Front
	{
		 get { } //Length: 188
	}

	public Vector3 Going
	{
		 get { } //Length: 188
	}

	public bool IsDown
	{
		 get { } //Length: 96
	}

	public Vector3 Middle
	{
		 get { } //Length: 152
	}

	public Vector3 Way
	{
		 get { } //Length: 12
	}

	public GillaLimp() { }

	private void Awake() { }

	public void Begin(Vector3 going) { }

	public void End(bool ease) { }

	public Vector3 get_Eyes() { }

	public Vector3 get_Front() { }

	public Vector3 get_Going() { }

	public bool get_IsDown() { }

	public Vector3 get_Middle() { }

	public Vector3 get_Way() { }

	public Vector3 Hand(bool right) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void PutBackPosed() { }

	private void Update() { }

}

