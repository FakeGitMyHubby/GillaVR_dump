namespace Liv.Lck.Core;

internal class LckTelemetryContextProvider : T
{
	private readonly ILckSerializer _serializer; //Field offset: 0x10

	public LckTelemetryContextProvider() { }

	public void ClearTelemetryContext(LckTelemetryContextType contextType) { }

	public void SetTelemetryContext(LckTelemetryContextType contextType, Dictionary<string, object> context) { }

}

