namespace Liv.Lck.Tablet;

public class InitializerNotification
{
	[HideInInspector]
	public string Name; //Field offset: 0x10
	public NotificationType Type; //Field offset: 0x18
	public GameObject prefab; //Field offset: 0x20

	public InitializerNotification() { }

}

