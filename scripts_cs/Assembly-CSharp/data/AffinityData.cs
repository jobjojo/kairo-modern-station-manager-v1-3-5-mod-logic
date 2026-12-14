using ext.util;

namespace data;

public class AffinityData : BaseData
{
	public const int FLAG_RANGE_EFFECT = 1;

	public const int GOOD = 0;

	public const int BAD = 1;

	public int chipModel1_;

	public int chipModel2_;

	public int effectType_;

	private int effectValue_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public static int GetValue(AffinityData affinity, int range)
	{
		return 0;
	}

	public static string GetMark(AffinityData affinity)
	{
		return null;
	}

	public static string GetModelName(AffinityData affinity)
	{
		return null;
	}

	public static string GetEffect(AffinityData affinity)
	{
		return null;
	}

	public static string GetValueStr(AffinityData affinity, int range)
	{
		return null;
	}
}
