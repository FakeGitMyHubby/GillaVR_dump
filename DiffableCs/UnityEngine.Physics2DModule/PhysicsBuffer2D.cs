//Type is in global namespace

internal struct PhysicsBuffer2D : PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest>
{
	private nint m_Buffer; //Field offset: 0x0
	private int m_Size; //Field offset: 0x8
	private Allocator m_Allocator; //Field offset: 0xC

	public PhysicsBuffer2D() { }

	public void Dispose() { }

	public NativeArray<TValue> ToNativeArray() { }

	public override string ToString() { }

}

