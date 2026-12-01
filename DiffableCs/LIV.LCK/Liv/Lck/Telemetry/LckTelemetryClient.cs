namespace Liv.Lck.Telemetry;

internal class LckTelemetryClient : T
{
	private readonly ILckSerializer _serializer; //Field offset: 0x10

	public LckTelemetryClient(ILckSerializer serializer) { }

	public void SendTelemetry(LckTelemetryEvent lckTelemetryEvent) { }

	private void SerializeAndSend(LckTelemetryEvent lckTelemetryEvent) { }

}

