//Type is in global namespace

public class GillaSounds : ScriptableObject
{
	private class Router : MonoBehaviour
	{
		private float next; //Field offset: 0x20
		private int applied; //Field offset: 0x24
		private readonly HashSet<AudioSource> leftAlone; //Field offset: 0x28

		public Router() { }

		private void Update() { }

	}

	private static GillaSounds loaded; //Field offset: 0x0
	public SurfaceSet[] surfaces; //Field offset: 0x18
	public AudioClip[] keyPresses; //Field offset: 0x20
	public float keyPressVolume; //Field offset: 0x28

	public GillaSounds() { }

	public SurfaceSet For(SurfaceKind kind) { }

	public static GillaSounds Get() { }

}

