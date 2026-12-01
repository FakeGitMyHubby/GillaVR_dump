namespace Liv.Lck.Echo;

internal interface ILckEcho : List<XRFeatureDescriptor>
{

	public bool IsEnabled
	{
		 get { } //Length: 0
	}

	public bool IsSaving
	{
		 get { } //Length: 0
	}

	public bool get_IsEnabled() { }

	public bool get_IsSaving() { }

	public TimeSpan GetBufferDuration() { }

	public TimeSpan GetMaxBufferDuration() { }

	public Task<LckResult> SetEnabledAsync(bool enabled) { }

	public LckResult TriggerSave() { }

}

