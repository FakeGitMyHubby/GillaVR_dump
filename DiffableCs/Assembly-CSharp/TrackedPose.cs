//Type is in global namespace

[DefaultExecutionOrder(-100)]
public class TrackedPose : MonoBehaviour
{
	private const float LostFor = null; //Field offset: 0x0
	private const float FurthestReach = null; //Field offset: 0x0
	private static readonly Vector3 RestFromEyes; //Field offset: 0x0
	private const float RestFingersDown = null; //Field offset: 0x0
	private const float SettleTime = null; //Field offset: 0x0
	public XRNode node; //Field offset: 0x20
	[Tooltip("Head only: cap on standing eye height, so a tall player plays the same size as everyone else (~5'8\" body). 0 = uncapped.")]
	public float maxHeadHeight; //Field offset: 0x24
	[Tooltip("Hands only: how much longer the ape's arms reach than yours. The hand sits this many times as far from your head as your real hand does (Gorilla Tag's 'longer arms'); 1 = where your hand is.")]
	public float armLength; //Field offset: 0x28
	private float lostAt; //Field offset: 0x2C
	private float parkedAt; //Field offset: 0x30
	private Vector3 parkFrom; //Field offset: 0x34
	private Quaternion parkFromTurn; //Field offset: 0x40
	private Transform _head; //Field offset: 0x50
	private ApeAvatarDriver _body; //Field offset: 0x58
	private bool _lookedForHead; //Field offset: 0x60
	private bool _lookedForBody; //Field offset: 0x61

	private static TrackedPose() { }

	public TrackedPose() { }

	private void Apply() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Rest(int which, bool counts) { }

	private void Update() { }

}

