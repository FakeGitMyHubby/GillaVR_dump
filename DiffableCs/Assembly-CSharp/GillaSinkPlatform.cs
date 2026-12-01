//Type is in global namespace

public class GillaSinkPlatform : MonoBehaviour
{
	public int index; //Field offset: 0x20
	public Vector3 home; //Field offset: 0x24
	public Quaternion homeTurn; //Field offset: 0x30

	public GillaSinkPlatform() { }

	public static ValueTuple<float, float> At(float t, int seed, int round) { }

	public static float Cycle(int round) { }

	public bool Show(float t, int round) { }

	public static ValueTuple<float, float, float, float> Times(int round) { }

	public static float Under(float t, int round) { }

}

