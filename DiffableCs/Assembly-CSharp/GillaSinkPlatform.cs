//Type is in global namespace

public class GillaSinkPlatform : MonoBehaviour
{
	public const float Depth = null; //Field offset: 0x0
	public int index; //Field offset: 0x20
	[Tooltip("Its place in the map (local), floating or standing where the map put it.")]
	public Vector3 home; //Field offset: 0x24
	public Quaternion homeTurn; //Field offset: 0x30

	public GillaSinkPlatform() { }

	public static ValueTuple<float, float> At(float t, int seed, int round) { }

	public static float Cycle(int round) { }

	public bool Show(float t, int round) { }

	public static ValueTuple<float, float, float, float> Times(int round) { }

	public static float Under(float t, int round) { }

}

