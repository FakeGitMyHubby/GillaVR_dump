namespace UnityEngine.UIElements;

[UxmlObject]
public class DataBinding : Binding, T
{
	private static MethodInfo s_UpdateUIMethodInfo; //Field offset: 0x0
	private BindingMode m_BindingMode; //Field offset: 0x18
	private ConverterGroup m_SourceToUiConverters; //Field offset: 0x20
	private ConverterGroup m_UiToSourceConverters; //Field offset: 0x28
	[CompilerGenerated]
	private object <dataSource>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Type <dataSourceType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private PropertyPath <dataSourcePath>k__BackingField; //Field offset: 0x40

	[CreateProperty]
	public BindingMode bindingMode
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	[CreateProperty]
	public object dataSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CreateProperty]
	public PropertyPath dataSourcePath
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 36
	}

	public Type dataSourceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	public ConverterGroup sourceToUiConverters
	{
		 get { } //Length: 140
	}

	[CreateProperty(ReadOnly = True)]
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

	[CompilerGenerated]
	public object get_dataSource() { }

	[CompilerGenerated]
	public PropertyPath get_dataSourcePath() { }

	[CompilerGenerated]
	public Type get_dataSourceType() { }

	public ConverterGroup get_sourceToUiConverters() { }

	public ConverterGroup get_uiToSourceConverters() { }

	internal static MethodInfo get_updateUIMethod() { }

	internal static string GetSetValueErrorString(VisitReturnCode returnCode, object source, in PropertyPath sourcePath, object target, in BindingId targetPath, TValue extractedValueFromSource) { }

	public void set_bindingMode(BindingMode value) { }

	[CompilerGenerated]
	public void set_dataSource(object value) { }

	[CompilerGenerated]
	public void set_dataSourcePath(PropertyPath value) { }

	[CompilerGenerated]
	public void set_dataSourceType(Type value) { }

	protected internal virtual BindingResult UpdateSource(in BindingContext context, ref TValue value) { }

	protected internal virtual BindingResult UpdateUI(in BindingContext context, ref TValue value) { }

}

