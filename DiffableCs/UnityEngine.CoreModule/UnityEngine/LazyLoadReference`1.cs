namespace UnityEngine;

public struct LazyLoadReference`1
{
	[SerializeField]
	private EntityId m_EntityId; //Field offset: 0x0

	public T asset
	{
		 get { } //Length: 240
		 set { } //Length: 244
	}

	public bool isBroken
	{
		 get { } //Length: 144
	}

	public bool isSet
	{
		 get { } //Length: 36
	}

	public T get_asset() { }

	public bool get_isBroken() { }

	public bool get_isSet() { }

	public static LazyLoadReference<T> op_Implicit(T asset) { }

	public void set_asset(T value) { }

}

