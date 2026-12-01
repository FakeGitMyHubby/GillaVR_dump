//Type is in global namespace

public class MovementFeel : MonoBehaviour
{
	public float gravity; //Field offset: 0x20
	public float launchMultiplier; //Field offset: 0x24
	public float maxLaunchSpeed; //Field offset: 0x28
	public float wallPushOut; //Field offset: 0x2C

	public MovementFeel() { }

	private void Apply() { }

	private void Awake() { }

	private void OnValidate() { }

}

