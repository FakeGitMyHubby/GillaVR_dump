//Type is in global namespace

public class GillaElevator : MonoBehaviour
{
	private sealed class <>c__DisplayClass35_0
	{
		public int player; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		internal bool <RPC_Broke>b__0(NetworkApe a) { }

	}

	public End end; //Field offset: 0x20
	public GillaElevator top; //Field offset: 0x28
	public GillaLiftCar car; //Field offset: 0x30
	public Transform gate; //Field offset: 0x38
	public float gateRise; //Field offset: 0x40
	public Vector3 doorwayCentre; //Field offset: 0x44
	public Vector3 doorwaySize; //Field offset: 0x50
	public Renderer[] lamps; //Field offset: 0x60
	public Material lampOn; //Field offset: 0x68
	public Material lampOff; //Field offset: 0x70
	public AudioSource doorSound; //Field offset: 0x78
	private float shut; //Field offset: 0x80
	private float shown; //Field offset: 0x84
	private Vector3 gateShutAt; //Field offset: 0x88
	private bool gateKnown; //Field offset: 0x94
	private int litShown; //Field offset: 0x98

	public float DoorsOpen
	{
		 get { } //Length: 16
	}

	public bool IsShut
	{
		 get { } //Length: 24
	}

	public GillaElevator() { }

	private void Awake() { }

	public void Gate(float s) { }

	public float get_DoorsOpen() { }

	public bool get_IsShut() { }

	private bool In(Vector3 p) { }

	public void Lamps(int lit) { }

	public bool Moves(Transform t) { }

	private void Show() { }

	public bool SomeoneAt() { }

}

