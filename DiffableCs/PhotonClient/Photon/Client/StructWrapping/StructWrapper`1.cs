namespace Photon.Client.StructWrapping;

public class StructWrapper`1 : StructWrapper
{
	internal static StructWrapperPool<K> staticPool; //Field offset: 0x0
	private StructWrapperPool<K> <ReturnPool>k__BackingField; //Field offset: 0x0
	internal Pooling pooling; //Field offset: 0x0
	internal K value; //Field offset: 0x0

	public StructWrapperPool<K> ReturnPool
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	private static StructWrapper`1() { }

	public StructWrapper`1(Pooling releasing) { }

	public StructWrapper`1(Pooling releasing, Type tType, WrappedType wType) { }

	public override object Box() { }

	public override void DisconnectFromPool() { }

	public override void Dispose() { }

	public StructWrapperPool<K> get_ReturnPool() { }

	public static StructWrapper<K> op_Implicit(K value) { }

	public K Peek() { }

	public StructWrapper<K> Poke(byte value) { }

	public StructWrapper<K> Poke(bool value) { }

	public StructWrapper<K> Poke(K value) { }

	internal void set_ReturnPool(StructWrapperPool<K> value) { }

	public override string ToString() { }

	public override string ToString(bool writeTypeInfo) { }

	public K Unwrap() { }

}

