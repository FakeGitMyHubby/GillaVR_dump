namespace UnityEngine.UIElements;

public struct FilterFunction : T2
{
	[SerializeField]
	private FilterFunctionType m_Type; //Field offset: 0x0
	[SerializeField]
	private FixedBuffer4<FilterParameter> m_Parameters; //Field offset: 0x4
	[SerializeField]
	private int m_ParameterCount; //Field offset: 0x64
	[SerializeField]
	private FilterFunctionDefinition m_CustomDefinition; //Field offset: 0x68

	public FilterFunctionDefinition customDefinition
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int parameterCount
	{
		 get { } //Length: 8
	}

	internal FixedBuffer4<FilterParameter> parameters
	{
		 get { } //Length: 16
	}

	public FilterFunctionType type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal FilterFunction(FilterFunctionType type, FixedBuffer4<FilterParameter> parameters, int paramCount) { }

	internal FilterFunction(FilterFunctionType type, FixedBuffer4<FilterParameter> parameters, int paramCount, FilterFunctionDefinition customDefinition) { }

	internal FilterFunction(FilterFunctionDefinition customDefinition, FixedBuffer4<FilterParameter> parameters, int paramCount) { }

	public void AddParameter(FilterParameter p) { }

	public void ClearParameters() { }

	public override bool Equals(object obj) { }

	public bool Equals(FilterFunction other) { }

	public FilterFunctionDefinition get_customDefinition() { }

	public int get_parameterCount() { }

	internal FixedBuffer4<FilterParameter> get_parameters() { }

	public FilterFunctionType get_type() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal FilterFunctionDefinition GetDefinition() { }

	public override int GetHashCode() { }

	public static bool op_Equality(FilterFunction lhs, FilterFunction rhs) { }

	public static bool op_Inequality(FilterFunction lhs, FilterFunction rhs) { }

	public void set_customDefinition(FilterFunctionDefinition value) { }

	public void set_type(FilterFunctionType value) { }

	public override string ToString() { }

}

