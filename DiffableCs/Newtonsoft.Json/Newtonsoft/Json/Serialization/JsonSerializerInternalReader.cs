namespace Newtonsoft.Json.Serialization;

internal class JsonSerializerInternalReader : JsonSerializerInternalBase
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonProperty, string> <>9__38_0; //Field offset: 0x8
		public static Func<JsonProperty, string> <>9__38_2; //Field offset: 0x10
		public static Func<JsonProperty, JsonProperty> <>9__42_0; //Field offset: 0x18
		public static Func<JsonProperty, PropertyPresence> <>9__42_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <CreateObjectUsingCreatorWithParameters>b__38_0(JsonProperty p) { }

		internal string <CreateObjectUsingCreatorWithParameters>b__38_2(JsonProperty p) { }

		internal JsonProperty <PopulateObject>b__42_0(JsonProperty m) { }

		internal PropertyPresence <PopulateObject>b__42_1(JsonProperty m) { }

	}

	internal class CreatorPropertyContext
	{
		public readonly string Name; //Field offset: 0x10
		public JsonProperty Property; //Field offset: 0x18
		public JsonProperty ConstructorProperty; //Field offset: 0x20
		public Nullable<PropertyPresence> Presence; //Field offset: 0x28
		public object Value; //Field offset: 0x30
		public bool Used; //Field offset: 0x38

		public CreatorPropertyContext(string name) { }

	}

	internal enum PropertyPresence : int
	{
		None = null,
		Null = null,
		Value = null,
	}

	private class ReferenceEqualsEqualityComparer : KeyValuePair<__Canon, byte>
	{

		public ReferenceEqualsEqualityComparer() { }

		private bool System.Collections.Generic.IEqualityComparer<System.Object>.Equals(object x, object y) { }

		private int System.Collections.Generic.IEqualityComparer<System.Object>.GetHashCode(object obj) { }

	}


	public JsonSerializerInternalReader(JsonSerializer serializer) { }

	private void AddReference(JsonReader reader, string id, object value) { }

	private bool CalculatePropertyDetails(JsonProperty property, ref JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, object target, out bool useExistingValue, out object currentValue, out JsonContract propertyContract, out bool gottenCurrentValue, out bool ignoredValue) { }

	private bool CheckPropertyName(JsonReader reader, string memberName) { }

	private static bool CoerceEmptyStringToNull(Type objectType, JsonContract contract, string s) { }

	private object CreateDynamic(JsonReader reader, JsonDynamicContract contract, JsonProperty member, string id) { }

	private object CreateISerializable(JsonReader reader, JsonISerializableContract contract, JsonProperty member, string id) { }

	internal object CreateISerializableItem(JToken token, Type type, JsonISerializableContract contract, JsonProperty member) { }

	private JToken CreateJObject(JsonReader reader) { }

	private JToken CreateJToken(JsonReader reader, JsonContract contract) { }

	private object CreateList(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, object existingValue, string id) { }

	private IDictionary CreateNewDictionary(JsonReader reader, JsonDictionaryContract contract, out bool createdFromNonDefaultCreator) { }

	private IList CreateNewList(JsonReader reader, JsonArrayContract contract, out bool createdFromNonDefaultCreator) { }

	public object CreateNewObject(JsonReader reader, JsonObjectContract objectContract, JsonProperty containerMember, JsonProperty containerProperty, string id, out bool createdFromNonDefaultCreator) { }

	private object CreateObject(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue) { }

	private object CreateObjectUsingCreatorWithParameters(JsonReader reader, JsonObjectContract contract, JsonProperty containerProperty, ObjectConstructor<object> creator, string id) { }

	private object CreateValueInternal(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue) { }

	public object Deserialize(JsonReader reader, Type objectType, bool checkAdditionalContent) { }

	private object DeserializeConvertable(JsonConverter converter, JsonReader reader, Type objectType, object existingValue) { }

	private void EndProcessProperty(object newObject, JsonReader reader, JsonObjectContract contract, int initialDepth, JsonProperty property, PropertyPresence presence, bool setDefaultValue) { }

	private JsonArrayContract EnsureArrayContract(JsonReader reader, Type objectType, JsonContract contract) { }

	private object EnsureType(JsonReader reader, object value, CultureInfo culture, JsonContract contract, Type targetType) { }

	private JsonContract GetContract(Type type) { }

	private JsonContract GetContractSafe(Type type) { }

	private JsonConverter GetConverter(JsonContract contract, JsonConverter memberConverter, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	internal string GetExpectedDescription(JsonContract contract) { }

	private JsonSerializerProxy GetInternalSerializer() { }

	private void HandleError(JsonReader reader, bool readPastError, int initialDepth) { }

	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag) { }

	private bool HasNoDefinedType(JsonContract contract) { }

	private void OnDeserialized(JsonReader reader, JsonContract contract, object value) { }

	private void OnDeserializing(JsonReader reader, JsonContract contract, object value) { }

	public void Populate(JsonReader reader, object target) { }

	private object PopulateDictionary(IDictionary dictionary, JsonReader reader, JsonDictionaryContract contract, JsonProperty containerProperty, string id) { }

	private object PopulateList(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id) { }

	private object PopulateMultidimensionalArray(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id) { }

	private object PopulateObject(object newObject, JsonReader reader, JsonObjectContract contract, JsonProperty member, string id) { }

	private object ReadExtensionDataValue(JsonObjectContract contract, JsonProperty member, JsonReader reader) { }

	private bool ReadMetadataProperties(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue, out object newValue, out string id) { }

	private bool ReadMetadataPropertiesToken(JTokenReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue, out object newValue, out string id) { }

	private List<CreatorPropertyContext> ResolvePropertyAndCreatorValues(JsonObjectContract contract, JsonProperty containerProperty, JsonReader reader, Type objectType) { }

	private void ResolveTypeName(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, string qualifiedTypeName) { }

	private void SetExtensionData(JsonObjectContract contract, JsonProperty member, JsonReader reader, string memberName, object o) { }

	private void SetPropertyPresence(JsonReader reader, JsonProperty property, Dictionary<JsonProperty, PropertyPresence> requiredProperties) { }

	private bool SetPropertyValue(JsonProperty property, JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, object target) { }

	private bool ShouldDeserialize(JsonReader reader, JsonProperty property, object target) { }

	private bool ShouldSetPropertyValue(JsonProperty property, JsonObjectContract contract, object value) { }

	private void ThrowUnexpectedEndException(JsonReader reader, JsonContract contract, object currentObject, string message) { }

}

