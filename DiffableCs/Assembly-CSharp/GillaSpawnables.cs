//Type is in global namespace

public class GillaSpawnables : ScriptableObject
{
	private static GillaSpawnables loaded; //Field offset: 0x0
	public GameObject dynamite; //Field offset: 0x18
	public GameObject dummy; //Field offset: 0x20
	public GameObject egg; //Field offset: 0x28
	public GameObject bearTrap; //Field offset: 0x30
	public GameObject pickaxe; //Field offset: 0x38
	public GameObject tablet; //Field offset: 0x40
	public GameObject woodPickaxe; //Field offset: 0x48
	public GameObject metalPickaxe; //Field offset: 0x50
	public GameObject backpack; //Field offset: 0x58
	public GameObject obsidianPickaxe; //Field offset: 0x60
	public GameObject tacticalBackpack; //Field offset: 0x68
	public GameObject monsterPick; //Field offset: 0x70
	public GameObject[] sandboxProps; //Field offset: 0x78

	public GillaSpawnables() { }

	public static GillaSpawnables Get() { }

	public GameObject SandboxProp(string kind) { }

}

