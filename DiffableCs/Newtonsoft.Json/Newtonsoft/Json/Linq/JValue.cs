namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(2)]
public class JValue : JToken, T, Converter<TInput, TOutput>, T, Converter<T, TOutput>, T
{
	[CompilerGenerated]
	private struct <ReadFromAsync>d__3 : ContainerPropertyBag<EasingFunction>
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<JToken> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JsonReader reader; //Field offset: 0x20
		[Nullable(0)]
		public JsonLoadSettings settings; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<JObject> <>u__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<JArray> <>u__3; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<JConstructor> <>u__4; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<JProperty> <>u__5; //Field offset: 0x78

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private JTokenType _valueType; //Field offset: 0x30
	private object _value; //Field offset: 0x38

	public override bool HasValues
	{
		 get { } //Length: 8
	}

	public override JTokenType Type
	{
		 get { } //Length: 8
	}

	public object Value
	{
		 get { } //Length: 8
		 set { } //Length: 232
	}

	public JValue(Guid value) { }

	public JValue(object value) { }

	public JValue(TimeSpan value) { }

	public JValue(Uri value) { }

	public JValue(string value) { }

	public JValue(bool value) { }

	public JValue(DateTimeOffset value) { }

	public JValue(float value) { }

	public JValue(DateTime value) { }

	[CLSCompliant(False)]
	public JValue(ulong value) { }

	public JValue(char value) { }

	public JValue(decimal value) { }

	public JValue(long value) { }

	[NullableContext(1)]
	public JValue(JValue other) { }

	[NullableContext(1)]
	internal JValue(JValue other, JsonCloneSettings settings) { }

	internal JValue(object value, JTokenType type) { }

	public JValue(double value) { }

	[NullableContext(1)]
	internal override JToken CloneToken(JsonCloneSettings settings) { }

	internal static int Compare(JTokenType valueType, object objA, object objB) { }

	[NullableContext(1)]
	private static int CompareBigInteger(BigInteger i1, object i2) { }

	[NullableContext(1)]
	private static int CompareFloat(object objA, object objB) { }

	public int CompareTo(JValue obj) { }

	[NullableContext(1)]
	public static JValue CreateComment(string value) { }

	[NullableContext(1)]
	public static JValue CreateNull() { }

	[NullableContext(1)]
	public static JValue CreateString(string value) { }

	[NullableContext(1)]
	public static JValue CreateUndefined() { }

	[NullableContext(1)]
	internal override bool DeepEquals(JToken node) { }

	public override bool Equals(object obj) { }

	public bool Equals(JValue other) { }

	public override bool get_HasValues() { }

	public override JTokenType get_Type() { }

	public object get_Value() { }

	internal override int GetDeepHashCode() { }

	public override int GetHashCode() { }

	[NullableContext(1)]
	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }

	private static JTokenType GetStringValueType(Nullable<JTokenType> current) { }

	private static JTokenType GetValueType(Nullable<JTokenType> current, object value) { }

	private static bool Operation(ExpressionType operation, object objA, object objB, out object result) { }

	public void set_Value(object value) { }

	private int System.IComparable.CompareTo(object obj) { }

	private TypeCode System.IConvertible.GetTypeCode() { }

	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	private decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[NullableContext(1)]
	private object System.IConvertible.ToType(Type conversionType, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider formatProvider) { }

	[NullableContext(1)]
	public string ToString(string format) { }

	[NullableContext(1)]
	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	[NullableContext(1)]
	private static bool ValuesEquals(JValue v1, JValue v2) { }

	[NullableContext(1)]
	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	[NullableContext(1)]
	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

