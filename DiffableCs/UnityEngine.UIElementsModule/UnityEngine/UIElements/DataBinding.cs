namespace UnityEngine.UIElements;

public class DataBinding : Binding, T
{
	private static MethodInfo s_UpdateUIMethodInfo; //Field offset: 0x0
	private BindingMode m_BindingMode; //Field offset: 0x18
	private ConverterGroup m_SourceToUiConverters; //Field offset: 0x20
	private ConverterGroup m_UiToSourceConverters; //Field offset: 0x28
	private object <dataSource>k__BackingField; //Field offset: 0x30
	private Type <dataSourceType>k__BackingField; //Field offset: 0x38
	private PropertyPath <dataSourcePath>k__BackingField; //Field offset: 0x40

	public BindingMode bindingMode
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public object dataSource
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PropertyPath dataSourcePath
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public Type dataSourceType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ConverterGroup sourceToUiConverters
	{
		 get { } //Length: 140
	}

	public ConverterGroup uiToSourceConverters
	{
		 get { } //Length: 140
	}

	internal static MethodInfo updateUIMethod
	{
		 get { } //Length: 116
	}

	public DataBinding() { }

	public void ApplyConverterGroupToSource(ConverterGroup group) { }

	public void ApplyConverterGroupToUI(ConverterGroup group) { }

	private static MethodInfo CacheReflectionInfo() { }

	public BindingMode get_bindingMode() { }

	public object get_dataSource() { }

	public PropertyPath get_dataSourcePath() { }

	public Type get_dataSourceType() { }

	public ConverterGroup get_sourceToUiConverters() { }

	public ConverterGroup get_uiToSourceConverters() { }

	internal static MethodInfo get_updateUIMethod() { }

	internal static string GetSetValueErrorString(VisitReturnCode returnCode, object source, in PropertyPath sourcePath, object target, in BindingId targetPath, TValue extractedValueFromSource) { }

	public void set_bindingMode(BindingMode value) { }

	public void set_dataSource(object value) { }

	public void set_dataSourcePath(PropertyPath value) { }

	public void set_dataSourceType(Type value) { }

	protected internal virtual BindingResult UpdateSource(in BindingContext context, ref TDestination value) { }

	protected internal virtual BindingResult UpdateUI(in BindingContext context, ref TSource value) { }

}

