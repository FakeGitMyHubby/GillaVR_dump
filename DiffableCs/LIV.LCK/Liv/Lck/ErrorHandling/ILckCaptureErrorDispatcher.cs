namespace Liv.Lck.ErrorHandling;

internal interface ILckCaptureErrorDispatcher : List<VolumeParameter>
{

	public void PushError(LckCaptureError error) { }

}

