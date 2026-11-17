namespace UnityEngine.Rendering;

public struct Observable`1
{
	[CompilerGenerated]
	private Action<T> onValueChanged; //Field offset: 0x0
	private T m_Value; //Field offset: 0x0

	public event Action<T> onValueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 288
		[CompilerGenerated]
		 remove { } //Length: 288
	}

	public T value
	{
		 get { } //Length: 140
		 set { } //Length: 968
	}

	public Observable`1(T newValue) { }

	[CompilerGenerated]
	public void add_onValueChanged(Action<T> value) { }

	public T get_value() { }

	[CompilerGenerated]
	public void remove_onValueChanged(Action<T> value) { }

	public void set_value(T value) { }

}

