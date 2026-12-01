namespace Newtonsoft.Json;

public static class JsonConvert
{
	private static Func<JsonSerializerSettings> <DefaultSettings>k__BackingField; //Field offset: 0x0
	public static readonly string True; //Field offset: 0x8
	public static readonly string False; //Field offset: 0x10
	public static readonly string Null; //Field offset: 0x18
	public static readonly string Undefined; //Field offset: 0x20
	public static readonly string PositiveInfinity; //Field offset: 0x28
	public static readonly string NegativeInfinity; //Field offset: 0x30
	public static readonly string NaN; //Field offset: 0x38

	public static Func<JsonSerializerSettings> DefaultSettings
	{
		 get { } //Length: 88
		 set { } //Length: 104
	}

	private static JsonConvert() { }

	public static T DeserializeAnonymousType(string value, T anonymousTypeObject) { }

	public static T DeserializeAnonymousType(string value, T anonymousTypeObject, JsonSerializerSettings settings) { }

	public static object DeserializeObject(string value) { }

	public static object DeserializeObject(string value, JsonSerializerSettings settings) { }

	public static object DeserializeObject(string value, Type type) { }

	public static T DeserializeObject(string value) { }

	public static T DeserializeObject(string value, JsonConverter[] converters) { }

	public static object DeserializeObject(string value, Type type, JsonConverter[] converters) { }

	public static T DeserializeObject(string value, JsonSerializerSettings settings) { }

	public static object DeserializeObject(string value, Type type, JsonSerializerSettings settings) { }

	public static XmlDocument DeserializeXmlNode(string value) { }

	public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName) { }

	public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName, bool writeArrayAttribute) { }

	public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName, bool writeArrayAttribute, bool encodeSpecialCharacters) { }

	public static XDocument DeserializeXNode(string value) { }

	public static XDocument DeserializeXNode(string value, string deserializeRootElementName) { }

	public static XDocument DeserializeXNode(string value, string deserializeRootElementName, bool writeArrayAttribute) { }

	public static XDocument DeserializeXNode(string value, string deserializeRootElementName, bool writeArrayAttribute, bool encodeSpecialCharacters) { }

	private static string EnsureDecimalPlace(string text) { }

	private static string EnsureDecimalPlace(double value, string text) { }

	private static string EnsureFloatFormat(double value, string text, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	public static Func<JsonSerializerSettings> get_DefaultSettings() { }

	public static void PopulateObject(string value, object target) { }

	public static void PopulateObject(string value, object target, JsonSerializerSettings settings) { }

	public static string SerializeObject(object value) { }

	public static string SerializeObject(object value, Formatting formatting, JsonConverter[] converters) { }

	public static string SerializeObject(object value, JsonConverter[] converters) { }

	public static string SerializeObject(object value, Formatting formatting) { }

	public static string SerializeObject(object value, Formatting formatting, JsonSerializerSettings settings) { }

	public static string SerializeObject(object value, Type type, Formatting formatting, JsonSerializerSettings settings) { }

	public static string SerializeObject(object value, JsonSerializerSettings settings) { }

	public static string SerializeObject(object value, Type type, JsonSerializerSettings settings) { }

	private static string SerializeObjectInternal(object value, Type type, JsonSerializer jsonSerializer) { }

	public static string SerializeXmlNode(XmlNode node, Formatting formatting, bool omitRootObject) { }

	public static string SerializeXmlNode(XmlNode node, Formatting formatting) { }

	public static string SerializeXmlNode(XmlNode node) { }

	public static string SerializeXNode(XObject node) { }

	public static string SerializeXNode(XObject node, Formatting formatting) { }

	public static string SerializeXNode(XObject node, Formatting formatting, bool omitRootObject) { }

	public static void set_DefaultSettings(Func<JsonSerializerSettings> value) { }

	public static string ToString(Enum value) { }

	public static string ToString(byte value) { }

	public static string ToString(char value) { }

	public static string ToString(bool value) { }

	public static string ToString(DateTimeOffset value, DateFormatHandling format) { }

	public static string ToString(DateTimeOffset value) { }

	public static string ToString(DateTime value, DateFormatHandling format, DateTimeZoneHandling timeZoneHandling) { }

	public static string ToString(DateTime value) { }

	public static string ToString(int value) { }

	public static string ToString(short value) { }

	public static string ToString(ulong value) { }

	public static string ToString(uint value) { }

	public static string ToString(sbyte value) { }

	public static string ToString(decimal value) { }

	public static string ToString(Guid value) { }

	internal static string ToString(Guid value, char quoteChar) { }

	public static string ToString(TimeSpan value) { }

	internal static string ToString(TimeSpan value, char quoteChar) { }

	public static string ToString(Uri value) { }

	internal static string ToString(Uri value, char quoteChar) { }

	public static string ToString(string value) { }

	public static string ToString(string value, char delimiter) { }

	public static string ToString(string value, char delimiter, StringEscapeHandling stringEscapeHandling) { }

	public static string ToString(double value) { }

	internal static string ToString(float value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	public static string ToString(float value) { }

	internal static string ToString(double value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	public static string ToString(long value) { }

	public static string ToString(ushort value) { }

	public static string ToString(object value) { }

	private static string ToStringInternal(BigInteger value) { }

}

