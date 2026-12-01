//Type is in global namespace

public class GillaSkinCatalog : ScriptableObject
{
	private sealed class <>c__DisplayClass96_0
	{
		public int stamp; //Field offset: 0x10
		public Action<string> done; //Field offset: 0x18

		public <>c__DisplayClass96_0() { }

		internal void <Equip>b__1(string json) { }

		internal void <Equip>b__2(string why) { }

		internal void <Equip>g__Answered|0(Answer a) { }

	}

	public enum Rarity : int
	{
		Common = null,
		Rare = null,
		Epic = null,
		Legendary = null,
	}

	private static GillaSkinCatalog loaded; //Field offset: 0x0
	public Skin[] skins; //Field offset: 0x18

	public GillaSkinCatalog() { }

	public static Skin Find(string id) { }

	public static GillaSkinCatalog Get() { }

	public static int IndexOf(string id) { }

	public static Skin Of(int index) { }

	public static Color32 RarityColour(Rarity r) { }

	public static string RarityName(Rarity r) { }

}

