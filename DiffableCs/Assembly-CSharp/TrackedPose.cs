//Type is in global namespace

public class TrackedPose : MonoBehaviour
{
	private static readonly Vector3 RestFromEyes; //Field offset: 0x0
	private static readonly Vector3 HangFromEyes; //Field offset: 0xC
	public XRNode node; //Field offset: 0x20
	public float maxHeadHeight; //Field offset: 0x24
	public float armLength; //Field offset: 0x28
	private float lostAt; //Field offset: 0x2C
	private float parkedAt; //Field offset: 0x30
	private Vector3 parkFrom; //Field offset: 0x34
	private Quaternion parkFromTurn; //Field offset: 0x40
	private Transform _head; //Field offset: 0x50
	private ApeAvatarDriver _body; //Field offset: 0x58
	private bool _lookedForHead; //Field offset: 0x60
	private bool _lookedForBody; //Field offset: 0x61
	private float hungAt; //Field offset: 0x64
	private float hungLast; //Field offset: 0x68
	private Vector3 hungPos; //Field offset: 0x6C
	private Quaternion hungTurn; //Field offset: 0x78

	private static TrackedPose() { }

	public TrackedPose() { }

	private void Apply() { }

	private bool BodyFrame(out Quaternion body) { }

	private void Hang(int which) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Rest(int which, bool counts) { }

	private void Update() { }

}

