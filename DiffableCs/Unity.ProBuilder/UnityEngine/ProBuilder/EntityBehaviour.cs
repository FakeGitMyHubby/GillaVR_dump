namespace UnityEngine.ProBuilder;

internal abstract class EntityBehaviour : MonoBehaviour
{
	public bool manageVisibility; //Field offset: 0x20

	protected EntityBehaviour() { }

	public abstract void Initialize() { }

	public abstract void OnEnterPlayMode() { }

	public abstract void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	protected void SetMaterial(Material material) { }

}

