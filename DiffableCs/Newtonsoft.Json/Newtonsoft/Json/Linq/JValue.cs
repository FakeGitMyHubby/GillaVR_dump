namespace Newtonsoft.Json.Linq;

public class JValue : JToken, LambdaSignature<T>, T, LambdaSignature<T>, T, LayoutList<UnmanagedDataHandle>
{
	private struct <ReadFromAsync>d__3 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JToken> <>t__builder; //Field offset: 0x8
		public JsonReader reader; //Field offset: 0x20
		public JsonLoadSettings settings; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<JObject> <>u__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter<JArray> <>u__3; //Field offset: 0x58
		private ConfiguredTaskAwaiter<JConstructor> <>u__4; //Field offset: 0x68
		private ConfiguredTaskAwaiter<JProperty> <>u__5; //Field offset: 0x78

		private void MoveNext() { }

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

	public JValue(ulong value) { }

	public JValue(char value) { }

	public JValue(decimal value) { }

	public JValue(long value) { }

	public JValue(JValue other) { }

	internal JValue(JValue other, JsonCloneSettings settings) { }

	internal JValue(object value, JTokenType type) { }

	public JValue(double value) { }

	internal override JToken CloneToken(JsonCloneSettings settings) { }

	internal static int Compare(JTokenType valueType, object objA, object objB) { }

	private static int CompareBigInteger(BigInteger i1, object i2) { }

	private static int CompareFloat(object objA, object objB) { }

	public int CompareTo(JValue obj) { }

	public static JValue CreateComment(string value) { }

	public static JValue CreateNull() { }

	public static JValue CreateString(string value) { }

	public static JValue CreateUndefined() { }

	internal override bool DeepEquals(JToken node) { }

	public override bool Equals(object obj) { }

	public bool Equals(JValue other) { }

	public override bool get_HasValues() { }

	public override JTokenType get_Type() { }

	public object get_Value() { }

	internal override int GetDeepHashCode() { }

	public override int GetHashCode() { }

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

	private object System.IConvertible.ToType(Type conversionType, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	public string ToString(IFormatProvider formatProvider) { }

	public string ToString(string format) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	private static bool ValuesEquals(JValue v1, JValue v2) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

