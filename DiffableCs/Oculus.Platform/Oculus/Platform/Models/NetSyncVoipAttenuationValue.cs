namespace Oculus.Platform.Models;

[Preserve]
public class NetSyncVoipAttenuationValue
{
	[CompilerGenerated]
	private float <Decibels>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <Distance>k__BackingField; //Field offset: 0x14

	[JsonProperty("decibels")]
	[Preserve]
	public float Decibels
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("distance")]
	[Preserve]
	public float Distance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetSyncVoipAttenuationValue() { }

	[CompilerGenerated]
	public float get_Decibels() { }

	[CompilerGenerated]
	public float get_Distance() { }

	[CompilerGenerated]
	public void set_Decibels(float value) { }

	[CompilerGenerated]
	public void set_Distance(float value) { }

	public string ToJson() { }

}

