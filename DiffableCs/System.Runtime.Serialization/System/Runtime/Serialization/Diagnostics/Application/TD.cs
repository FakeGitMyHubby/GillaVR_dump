namespace System.Runtime.Serialization.Diagnostics.Application;

internal class TD
{
	private static EventDescriptor[] eventDescriptors; //Field offset: 0x0
	private static object syncLock; //Field offset: 0x8
	private static bool eventDescriptorsCreated; //Field offset: 0x10

	private static TD() { }

	private static void CreateEventDescriptors() { }

	internal static void DCDeserializeWithSurrogateStart(string SurrogateType) { }

	internal static bool DCDeserializeWithSurrogateStartIsEnabled() { }

	internal static void DCDeserializeWithSurrogateStop() { }

	internal static bool DCDeserializeWithSurrogateStopIsEnabled() { }

	internal static void DCGenReaderStart(string Kind, string TypeName) { }

	internal static bool DCGenReaderStartIsEnabled() { }

	internal static void DCGenReaderStop() { }

	internal static bool DCGenReaderStopIsEnabled() { }

	internal static void DCGenWriterStart(string Kind, string TypeName) { }

	internal static bool DCGenWriterStartIsEnabled() { }

	internal static void DCGenWriterStop() { }

	internal static bool DCGenWriterStopIsEnabled() { }

	internal static void DCResolverResolve(string TypeName) { }

	internal static bool DCResolverResolveIsEnabled() { }

	internal static void DCSerializeWithSurrogateStart(string SurrogateType) { }

	internal static bool DCSerializeWithSurrogateStartIsEnabled() { }

	internal static void DCSerializeWithSurrogateStop() { }

	internal static bool DCSerializeWithSurrogateStopIsEnabled() { }

	private static void EnsureEventDescriptors() { }

	internal static void ImportKnownTypesStart() { }

	internal static bool ImportKnownTypesStartIsEnabled() { }

	internal static void ImportKnownTypesStop() { }

	internal static bool ImportKnownTypesStopIsEnabled() { }

	private static bool IsEtwEventEnabled(int eventIndex) { }

	internal static void ReaderQuotaExceeded(string param0) { }

	internal static bool ReaderQuotaExceededIsEnabled() { }

	private static bool WriteEtwEvent(int eventIndex, EventTraceActivity eventParam0, string eventParam1, string eventParam2, string eventParam3) { }

	private static bool WriteEtwEvent(int eventIndex, EventTraceActivity eventParam0, string eventParam1, string eventParam2) { }

	private static bool WriteEtwEvent(int eventIndex, EventTraceActivity eventParam0, string eventParam1) { }

}

