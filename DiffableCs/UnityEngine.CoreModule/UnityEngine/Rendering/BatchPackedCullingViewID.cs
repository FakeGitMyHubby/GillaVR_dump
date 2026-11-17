namespace UnityEngine.Rendering;

public struct BatchPackedCullingViewID : AlignOfHelper<UnsafeList<Info>>
{
	internal readonly ulong handle; //Field offset: 0x0

	internal BatchPackedCullingViewID(ulong viewID) { }

	public bool Equals(BatchPackedCullingViewID other) { }

	public override bool Equals(object obj) { }

	[IsReadOnly]
	public EntityId GetEntityId() { }

	public override int GetHashCode() { }

}

