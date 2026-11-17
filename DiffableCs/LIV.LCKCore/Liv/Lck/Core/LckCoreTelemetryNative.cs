namespace Liv.Lck.Core;

internal static class LckCoreTelemetryNative
{
	private const string __DllName = null; //Field offset: 0x0

	internal static TelemetryReturnCode clear_context(LckTelemetryContextType context_type) { }

	internal static TelemetryReturnCode send_telemetry_event_with_context(LckTelemetryEventType telemetry_event_type, nint serialized_context_data_ptr, nuint len, SerializationType serialization_type) { }

	internal static TelemetryReturnCode send_telemetry_event_without_context(LckTelemetryEventType telemetry_event_type) { }

	internal static TelemetryReturnCode set_telemetry_context_from_serialized_data(LckTelemetryContextType context_type, nint serialized_context_data_ptr, nuint len, SerializationType serialization_type) { }

}

