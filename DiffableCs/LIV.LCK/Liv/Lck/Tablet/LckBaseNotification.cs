namespace Liv.Lck.Tablet;

public abstract class LckBaseNotification : MonoBehaviour
{
	private bool <RemainOnScreen>k__BackingField; //Field offset: 0x20
	private float <ShowDuration>k__BackingField; //Field offset: 0x24
	private GameObject <SpawnedGameObject>k__BackingField; //Field offset: 0x28

	public bool RemainOnScreen
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float ShowDuration
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public GameObject SpawnedGameObject
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected LckBaseNotification() { }

	public bool get_RemainOnScreen() { }

	public float get_ShowDuration() { }

	public GameObject get_SpawnedGameObject() { }

	public virtual void HideNotification() { }

	private void set_RemainOnScreen(bool value) { }

	private void set_ShowDuration(float value) { }

	private void set_SpawnedGameObject(GameObject value) { }

	public void SetSpawnedGameObject(GameObject go) { }

	public virtual void ShowNotification() { }

}

