namespace PlayFab.Internal;

public class SingletonMonoBehaviour`1 : MonoBehaviour
{
	private static T _instance; //Field offset: 0x0
	protected bool initialized; //Field offset: 0x0

	public static T instance
	{
		 get { } //Length: 84
	}

	public SingletonMonoBehaviour`1() { }

	public virtual void Awake() { }

	public static void CreateInstance() { }

	public static T get_instance() { }

	protected virtual void Initialize() { }

}

