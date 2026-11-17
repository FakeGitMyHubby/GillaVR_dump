namespace Oculus.Platform;

public static class InAppAnalytics
{

	public static Request<SegmentEvent[]> CloseAllOpenSegments() { }

	public static Request<SegmentEvent> CloseSegment(string segName) { }

	public static Request<MetricEvent> CreateEventCounter(string counterName, Nullable<bool> manualFlush = null) { }

	public static Request<EventCounterNames> GetAllEventCounterNames() { }

	public static Request<SegmentEvent[]> GetAllSegments() { }

	public static Request<MetricEvent> GetEventCounter(string counterName) { }

	public static Request<MetricEvent> IncrementEventCounter(string counterName, float amount) { }

	public static Request<SegmentEvent> OpenSegment(string segName) { }

	public static Request QueueMetricEvent(MetricEventInput event) { }

	public static Request QueueSegmentEvent(SegmentEventInput event) { }

	public static Request SendEvent(string metricName, float value) { }

	public static Request<MetricEvent> SendEventCounter(string counterName) { }

}

