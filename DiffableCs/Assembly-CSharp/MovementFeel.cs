//Type is in global namespace

[DefaultExecutionOrder(-200)]
[RequireComponent(typeof(Player))]
public class MovementFeel : MonoBehaviour
{
	[Range(4, 12)]
	[Tooltip("Earth is 9.81. Lower = floatier.")]
	public float gravity; //Field offset: 0x20
	[Range(0.8, 2)]
	[Tooltip("How much of your arm swing becomes launch speed.")]
	public float launchMultiplier; //Field offset: 0x24
	[Range(4, 12)]
	[Tooltip("Cap on launch speed, m/s.")]
	public float maxLaunchSpeed; //Field offset: 0x28
	[Range(0.5, 10)]
	[Tooltip("How fast (m/s) the physics may push your body back out of a wall or ledge it was pushed into. Unity's default, 10, threw you; low eases you out.")]
	public float wallPushOut; //Field offset: 0x2C

	public MovementFeel() { }

	private void Apply() { }

	private void Awake() { }

	private void OnValidate() { }

}

