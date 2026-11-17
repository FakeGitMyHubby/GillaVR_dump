namespace Fusion;

[DisallowMultipleComponent]
[NetworkBehaviourWeaved(18)]
[RequireComponent(typeof(CharacterController))]
public sealed class NetworkCharacterController : NetworkTRSP, T, Func<MarkToMarkAdjustmentRecord, uint>, T, Func<Material, bool>, T
{
	[Header("Character Controller Settings")]
	public float gravity; //Field offset: 0x98
	public float jumpImpulse; //Field offset: 0x9C
	public float acceleration; //Field offset: 0xA0
	public float braking; //Field offset: 0xA4
	public float maxSpeed; //Field offset: 0xA8
	public float rotationSpeed; //Field offset: 0xAC
	private Tick _initial; //Field offset: 0xB0
	private CharacterController _controller; //Field offset: 0xB8

	private NetworkCCData CCData
	{
		 get { } //Length: 76
	}

	public bool Grounded
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public Vector3 Velocity
	{
		 get { } //Length: 32
		 set { } //Length: 76
	}

	public NetworkCharacterController() { }

	private void Awake() { }

	private void CopyToBuffer() { }

	private void CopyToEngine() { }

	private void Fusion.IAfterAllTicks.AfterAllTicks(bool resimulation, int tickCount) { }

	private void Fusion.IBeforeAllTicks.BeforeAllTicks(bool resimulation, int tickCount) { }

	private void Fusion.IBeforeCopyPreviousState.BeforeCopyPreviousState() { }

	private NetworkCCData get_CCData() { }

	public bool get_Grounded() { }

	public Vector3 get_Velocity() { }

	public void Jump(bool ignoreGrounded = null, Nullable<float> overrideImpulse = null) { }

	public void Move(Vector3 direction) { }

	public override void Render() { }

	public void set_Grounded(bool value) { }

	public void set_Velocity(Vector3 value) { }

	public override void Spawned() { }

	public void Teleport(Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null) { }

}

