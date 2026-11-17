namespace Liv.Lck.Tablet;

public abstract class LckBaseNotification : MonoBehaviour
{
	[CompilerGenerated]
	[Header("Settings")]
	[SerializeField]
	private bool <RemainOnScreen>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Header("Duration To Show On Screen When Remain On Screen Is False")]
	[SerializeField]
	private float <ShowDuration>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private GameObject <SpawnedGameObject>k__BackingField; //Field offset: 0x28

	public bool RemainOnScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float ShowDuration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GameObject SpawnedGameObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected LckBaseNotification() { }

	[CompilerGenerated]
	public bool get_RemainOnScreen() { }

	[CompilerGenerated]
	public float get_ShowDuration() { }

	[CompilerGenerated]
	public GameObject get_SpawnedGameObject() { }

	public virtual void HideNotification() { }

	[CompilerGenerated]
	private void set_RemainOnScreen(bool value) { }

	[CompilerGenerated]
	private void set_ShowDuration(float value) { }

	[CompilerGenerated]
	private void set_SpawnedGameObject(GameObject value) { }

	public void SetSpawnedGameObject(GameObject go) { }

	public virtual void ShowNotification() { }

}

