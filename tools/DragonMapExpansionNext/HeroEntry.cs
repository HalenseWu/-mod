using Il2CppSpine.Unity;

namespace DragonMapExpansion;

internal class HeroEntry
{
	public string Key = "";

	public string AssetDir = "";

	public string SpineName = "skeleton";

	public string Name = "";

	public int HeroId = -1;

	public bool RequireSpeHero = true;

	public bool IgnoreSummon = true;

	public SkeletonDataAsset Sda;

	public int ReloadCount;
}
