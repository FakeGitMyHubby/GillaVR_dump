namespace UnityEngine.UIElements;

public struct FilterParameterDeclaration
{
	private string m_Name; //Field offset: 0x0
	private FilterParameter m_InterpolationDefaultValue; //Field offset: 0x8
	internal FilterParameter defaultValue; //Field offset: 0x20

	public FilterParameter interpolationDefaultValue
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public string name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FilterParameter get_interpolationDefaultValue() { }

	public string get_name() { }

	public void set_interpolationDefaultValue(FilterParameter value) { }

	public void set_name(string value) { }

}

