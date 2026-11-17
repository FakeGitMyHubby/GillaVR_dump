namespace Fusion;

public static class JsonUtilityExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<string> <>9__4_0; //Field offset: 0x8
		public static Action<string> <>9__4_1; //Field offset: 0x10
		public static Action<string> <>9__4_2; //Field offset: 0x18
		public static Action<string> <>9__4_3; //Field offset: 0x20
		public static Action<Exception, string> <>9__4_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void <InitializePartial>b__4_0(string msg) { }

		internal void <InitializePartial>b__4_1(string msg) { }

		internal void <InitializePartial>b__4_2(string msg) { }

		internal void <InitializePartial>b__4_3(string msg) { }

		internal void <InitializePartial>b__4_4(Exception exp, string msg) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass8_0
	{
		public string json; //Field offset: 0x0

	}

	public delegate InstanceIDHandlerDelegate
	{

		public InstanceIDHandlerDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(object context, EntityId value, AsyncCallback callback, object object) { }

		public virtual string EndInvoke(IAsyncResult result) { }

		public virtual string Invoke(object context, EntityId value) { }

	}

	private class TypeNameWrapper
	{
		public string __TypeName; //Field offset: 0x10

		public TypeNameWrapper() { }

	}

	public delegate TypeResolverDelegate
	{

		public TypeResolverDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string typeName, AsyncCallback callback, object object) { }

		public virtual Type EndInvoke(IAsyncResult result) { }

		public virtual Type Invoke(string typeName) { }

	}

	public delegate TypeSerializerDelegate
	{

		public TypeSerializerDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Type type, AsyncCallback callback, object object) { }

		public virtual string EndInvoke(IAsyncResult result) { }

		public virtual string Invoke(Type type) { }

	}

	private const string TypePropertyName = null; //Field offset: 0x0

	[CompilerGenerated]
	internal static int <FromJsonWithTypeAnnotation>g__SkipWhiteOrThrow|8_0(int i, ref <>c__DisplayClass8_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static int <FromJsonWithTypeAnnotationInternal>g__SkipWhiteOrThrow|9_0(int i, ref <>c__DisplayClass9_0 unnamed_param_1) { }

	public static string EnquoteIntegers(string json, int minDigits = null) { }

	internal static int FindObjectEnd(string json, int start = null) { }

	private static int FindScopeEnd(string json, int start, char cstart = null, char cend = null) { }

	public static T FromJsonWithTypeAnnotation(string json, TypeResolverDelegate typeResolver = null) { }

	public static object FromJsonWithTypeAnnotation(string json, TypeResolverDelegate typeResolver = null) { }

	private static object FromJsonWithTypeAnnotationInternal(string json, TypeResolverDelegate typeResolver = null, IList targetList = null) { }

	private static object FromJsonWithTypeAnnotationToObject(ref int i, string json, TypeResolverDelegate typeResolver) { }

	private static void ToJsonInternal(object obj, TextWriter writer, Nullable<int> integerEnquoteMinDigits = null, TypeSerializerDelegate typeResolver = null, InstanceIDHandlerDelegate instanceIDHandler = null) { }

	public static string ToJsonWithTypeAnnotation(object obj, InstanceIDHandlerDelegate instanceIDHandler = null, TypeSerializerDelegate typeSerializer = null) { }

	public static void ToJsonWithTypeAnnotation(object obj, TextWriter writer, Nullable<int> integerEnquoteMinDigits = null, TypeSerializerDelegate typeSerializer = null, InstanceIDHandlerDelegate instanceIDHandler = null) { }

}

