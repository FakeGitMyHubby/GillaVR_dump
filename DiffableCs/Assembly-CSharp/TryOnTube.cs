//Type is in global namespace

public class TryOnTube : MonoBehaviour
{
	private static readonly int BaseColor; //Field offset: 0x0
	public Transform turntable; //Field offset: 0x20
	public CosmeticWearer ape; //Field offset: 0x28
	public ApeColor apeColour; //Field offset: 0x30
	public Transform ring; //Field offset: 0x38
	public float ringRadius; //Field offset: 0x40
	public Transform[] fingertips; //Field offset: 0x48
	public float idleSpin; //Field offset: 0x50
	public Renderer glow; //Field offset: 0x58
	public float hover; //Field offset: 0x60
	public float bob; //Field offset: 0x64
	public float bobTime; //Field offset: 0x68
	public float rock; //Field offset: 0x6C
	private int finger; //Field offset: 0x70
	private float lastAngle; //Field offset: 0x74
	private float spin; //Field offset: 0x78
	private float flash; //Field offset: 0x7C
	private Vector3 apeRest; //Field offset: 0x80
	private Vector3 monsterRest; //Field offset: 0x8C
	private Quaternion apeRestTurn; //Field offset: 0x98
	private Quaternion monsterRestTurn; //Field offset: 0xA8
	private bool rested; //Field offset: 0xB8
	private MonsterDisplay monster; //Field offset: 0xC0
	private Entry monsterShown; //Field offset: 0xC8
	private int skinShown; //Field offset: 0xD0
	private MaterialPropertyBlock block; //Field offset: 0xD8

	public string Showing
	{
		 get { } //Length: 144
	}

	public int ShowingSkin
	{
		 get { } //Length: 116
	}

	private static TryOnTube() { }

	public TryOnTube() { }

	private float Angle(Vector3 world) { }

	public void Flash() { }

	private void Float() { }

	public string get_Showing() { }

	public int get_ShowingSkin() { }

	private void Glow(float dt) { }

	private void InYourColour() { }

	private void Rest() { }

	private static Bounds Round(GameObject go) { }

	public void ShowMonster(Entry e, int skin = null) { }

	private void Start() { }

	private int Touching(float slack) { }

	public void TryOn(byte[] bySlot) { }

	private void Turn(float degrees) { }

	private void Update() { }

}

