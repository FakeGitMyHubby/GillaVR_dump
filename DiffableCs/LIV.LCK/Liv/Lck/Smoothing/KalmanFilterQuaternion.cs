namespace Liv.Lck.Smoothing;

public class KalmanFilterQuaternion
{
	private float _estimationErrorCovariance; //Field offset: 0x10
	private float _kalmanGain; //Field offset: 0x14
	private Quaternion _filteredValue; //Field offset: 0x18

	public KalmanFilterQuaternion(Quaternion initialEstimate, float initialCovariance = null) { }

	public Quaternion Update(Quaternion measurement, float deltaTime, float smoothing) { }

}

