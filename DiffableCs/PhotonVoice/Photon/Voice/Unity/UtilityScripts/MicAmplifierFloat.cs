namespace Photon.Voice.Unity.UtilityScripts;

public class MicAmplifierFloat : T, PlayFabRequestEvent<IncrementLeaderboardVersionRequest>
{
	private float <AmplificationFactor>k__BackingField; //Field offset: 0x10
	private bool <Disabled>k__BackingField; //Field offset: 0x14

	public float AmplificationFactor
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Disabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MicAmplifierFloat(float amplificationFactor) { }

	public void Dispose() { }

	public float get_AmplificationFactor() { }

	public bool get_Disabled() { }

	public float[] Process(float[] buf) { }

	public void set_AmplificationFactor(float value) { }

	public void set_Disabled(bool value) { }

}

