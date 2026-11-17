namespace Liv.Lck.ErrorHandling;

internal interface ILckCaptureErrorDispatcher : T
{

	public void PushError(LckCaptureError error) { }

}

