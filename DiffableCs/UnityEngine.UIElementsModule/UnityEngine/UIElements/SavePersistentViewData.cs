namespace UnityEngine.UIElements;

internal delegate SavePersistentViewData
{

	public SavePersistentViewData(object object, nint method) { }

	public virtual void Invoke() { }

}

