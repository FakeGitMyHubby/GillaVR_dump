namespace UnityEngine.UIElements;

public struct FilterParameterDeclaration
{
	[DontCreateProperty]
	[SerializeField]
	private string m_Name; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private FilterParameter m_InterpolationDefaultValue; //Field offset: 0x8
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal FilterParameter defaultValue; //Field offset: 0x20

	[CreateProperty]
	public FilterParameter interpolationDefaultValue
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	[CreateProperty]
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

