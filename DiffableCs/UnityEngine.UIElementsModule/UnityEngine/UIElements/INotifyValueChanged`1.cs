namespace UnityEngine.UIElements;

public interface INotifyValueChanged`1
{

	public TValueType value
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public TValueType get_value() { }

	public void set_value(TValueType value) { }

	public void SetValueWithoutNotify(TValueType newValue) { }

}

