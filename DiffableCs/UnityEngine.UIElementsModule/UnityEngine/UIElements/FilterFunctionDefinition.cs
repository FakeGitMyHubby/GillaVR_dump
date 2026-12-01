namespace UnityEngine.UIElements;

public sealed class FilterFunctionDefinition : ScriptableObject
{
	private string m_FilterName; //Field offset: 0x18
	private FilterParameterDeclaration[] m_Parameters; //Field offset: 0x20
	private PostProcessingPass[] m_Passes; //Field offset: 0x28

	public string filterName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FilterParameterDeclaration[] parameters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PostProcessingPass[] passes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FilterFunctionDefinition() { }

	public string get_filterName() { }

	public FilterParameterDeclaration[] get_parameters() { }

	public PostProcessingPass[] get_passes() { }

	public void set_filterName(string value) { }

	public void set_parameters(FilterParameterDeclaration[] value) { }

	public void set_passes(PostProcessingPass[] value) { }

}

