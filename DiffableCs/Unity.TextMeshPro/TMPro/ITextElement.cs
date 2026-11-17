namespace TMPro;

public interface ITextElement
{

	public Material sharedMaterial
	{
		 get { } //Length: 0
	}

	public Material get_sharedMaterial() { }

	public EntityId GetEntityId() { }

	[Obsolete("GetInstanceID() is obsolete, use GetEntityId() instead.", True)]
	public int GetInstanceID() { }

	public void Rebuild(CanvasUpdate update) { }

}

