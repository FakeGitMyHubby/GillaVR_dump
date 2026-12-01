namespace UnityEngine.Rendering;

public struct Observable`1
{
	private Action<TKey> onValueChanged; //Field offset: 0x0
	private TKey m_Value; //Field offset: 0x0

	public event Action<TKey> onValueChanged
	{
		 add { } //Length: 288
		 remove { } //Length: 288
	}

	public TKey value
	{
		 get { } //Length: 140
		 set { } //Length: 968
	}

	public Observable`1(TKey newValue) { }

	public void add_onValueChanged(Action<TKey> value) { }

	public TKey get_value() { }

	public void remove_onValueChanged(Action<TKey> value) { }

	public void set_value(TKey value) { }

}

