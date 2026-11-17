namespace Liv.Lck.Core;

[Preserve]
internal class LckTelemetryContextProvider : IEquatable<BatchMaterialID>
{
	private readonly ILckSerializer _serializer; //Field offset: 0x10

	[Preserve]
	public LckTelemetryContextProvider() { }

	public void ClearTelemetryContext(LckTelemetryContextType contextType) { }

	public void SetTelemetryContext(LckTelemetryContextType contextType, Dictionary<string, object> context) { }

}

