//Type is in global namespace

public class GillaEggMess : MonoBehaviour
{
	[Tooltip("How long it lies there (s), and how long it takes to shrink away after.")]
	public float stays; //Field offset: 0x20
	[Tooltip("How long it lies there (s), and how long it takes to shrink away after.")]
	public float shrinks; //Field offset: 0x24
	private float t; //Field offset: 0x28
	private Vector3 size; //Field offset: 0x2C

	public GillaEggMess() { }

	public void Fling(Vector3 way, float speed) { }

	private void Start() { }

	private void Update() { }

}

