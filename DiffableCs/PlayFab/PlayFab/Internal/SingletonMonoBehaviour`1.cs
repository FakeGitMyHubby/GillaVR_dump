namespace PlayFab.Internal;

public class SingletonMonoBehaviour`1 : MonoBehaviour
{
	private static TResult _instance; //Field offset: 0x0
	protected bool initialized; //Field offset: 0x0

	public static TResult instance
	{
		 get { } //Length: 84
	}

	public SingletonMonoBehaviour`1() { }

	public virtual void Awake() { }

	public static void CreateInstance() { }

	public static TResult get_instance() { }

	protected virtual void Initialize() { }

}

