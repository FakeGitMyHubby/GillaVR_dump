//Type is in global namespace

public class GillaLivDock : MonoBehaviour
{
	private static readonly List<GillaLivDock> on; //Field offset: 0x0
	public Transform seat; //Field offset: 0x20
	public Transform seatAim; //Field offset: 0x28
	public Transform seatUp; //Field offset: 0x30

	public static IReadOnlyList<GillaLivDock> On
	{
		 get { } //Length: 88
	}

	private static GillaLivDock() { }

	public GillaLivDock() { }

	public static IReadOnlyList<GillaLivDock> get_On() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

