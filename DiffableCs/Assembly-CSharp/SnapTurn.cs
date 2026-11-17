//Type is in global namespace

public class SnapTurn : MonoBehaviour
{
	public static Nullable<Vector2> TestStick; //Field offset: 0x0
	public float deadzone; //Field offset: 0x20
	[Tooltip("A smooth turn starts past this much stick, and is at full speed with it right over.")]
	public float smoothDeadzone; //Field offset: 0x24
	private bool latched; //Field offset: 0x28

	public SnapTurn() { }

	private void Update() { }

}

