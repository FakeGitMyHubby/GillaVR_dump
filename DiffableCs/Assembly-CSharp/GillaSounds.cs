//Type is in global namespace

[CreateAssetMenu(menuName = "Gilla/Sounds")]
public class GillaSounds : ScriptableObject
{
	private static GillaSounds loaded; //Field offset: 0x0
	public SurfaceSet[] surfaces; //Field offset: 0x18
	[Tooltip("A key going down (PressKey), a different one each time if there's more than one (Assets/Audio/Keys/Gilla_Key_1-8).")]
	public AudioClip[] keyPresses; //Field offset: 0x20
	[Range(0, 1)]
	public float keyPressVolume; //Field offset: 0x28

	public GillaSounds() { }

	public SurfaceSet For(SurfaceKind kind) { }

	public static GillaSounds Get() { }

}

