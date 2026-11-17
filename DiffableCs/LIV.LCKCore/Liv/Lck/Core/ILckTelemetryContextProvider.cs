namespace Liv.Lck.Core;

internal interface ILckTelemetryContextProvider
{

	public void ClearTelemetryContext(LckTelemetryContextType contextType) { }

	public void SetTelemetryContext(LckTelemetryContextType contextType, Dictionary<string, object> context) { }

}

