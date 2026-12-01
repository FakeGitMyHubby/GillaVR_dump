namespace System.Reflection;

internal class RuntimePropertyInfo : PropertyInfo, IElementReaderWriter<TKeyType>
{
	private delegate Getter`2
	{

		public Getter`2(object object, nint method) { }

		public virtual R Invoke(R _this) { }

	}

	private delegate GetterAdapter
	{

		public GetterAdapter(object object, nint method) { }

		public virtual object Invoke(object _this) { }

	}

	internal class UnmanagedMemoryStreamForModule : UnmanagedMemoryStream
	{
		private Module module; //Field offset: 0x68

		public UnmanagedMemoryStreamForModule(byte* pointer, long length, Module module) { }

		protected override void Dispose(bool disposing) { }

	}

	internal nint klass; //Field offset: 0x10
	internal nint prop; //Field offset: 0x18
	private MonoPropertyInfo info; //Field offset: 0x20
	private PInfo cached; //Field offset: 0x50
	private GetterAdapter cached_getter; //Field offset: 0x58

	internal BindingFlags BindingFlags
	{
		 get { } //Length: 8
	}

	public override bool CanRead
	{
		 get { } //Length: 64
	}

	public override bool CanWrite
	{
		 get { } //Length: 64
	}

	public override Type DeclaringType
	{
		 get { } //Length: 56
	}

	public override int MetadataToken
	{
		 get { } //Length: 4
	}

	public override Module Module
	{
		 get { } //Length: 4
	}

	public override string Name
	{
		 get { } //Length: 56
	}

	public override Type PropertyType
	{
		 get { } //Length: 176
	}

	public override Type ReflectedType
	{
		 get { } //Length: 56
	}

	private RuntimeType ReflectedTypeInternal
	{
		 get { } //Length: 132
	}

	public RuntimePropertyInfo() { }

	private void CachePropertyInfo(PInfo flags) { }

	private string FormatNameAndSig(bool serialization) { }

	internal BindingFlags get_BindingFlags() { }

	public override bool get_CanRead() { }

	public override bool get_CanWrite() { }

	public override Type get_DeclaringType() { }

	internal static int get_metadata_token(RuntimePropertyInfo monoProperty) { }

	public override int get_MetadataToken() { }

	public override Module get_Module() { }

	public override string get_Name() { }

	internal static void get_property_info(RuntimePropertyInfo prop, ref MonoPropertyInfo info, PInfo req_info) { }

	public override Type get_PropertyType() { }

	public override Type get_ReflectedType() { }

	private RuntimeType get_ReflectedTypeInternal() { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override object[] GetCustomAttributes(bool inherit) { }

	internal RuntimeType GetDeclaringTypeInternal() { }

	public override MethodInfo GetGetMethod(bool nonPublic) { }

	public override ParameterInfo[] GetIndexParameters() { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType) { }

	internal RuntimeModule GetRuntimeModule() { }

	public override MethodInfo GetSetMethod(bool nonPublic) { }

	private static object GetterAdapterFrame(Getter<T, T> getter, object obj) { }

	public override object GetValue(object obj, object[] index) { }

	public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	private static PropertyInfo internal_from_handle_type(nint event_handle, nint type_handle) { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	internal string SerializationToString() { }

	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	private static object StaticGetterAdapterFrame(StaticGetter<T> getter, object obj) { }

	public override string ToString() { }

}

