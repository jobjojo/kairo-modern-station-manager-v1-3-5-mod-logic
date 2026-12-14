using ext.util;

namespace data;

public class SkillData : BaseData
{
	public const int TYPE_NONE = 0;

	public const int TYPE_RESEARCH_SPEED_UP = 1;

	public const int TYPE_WICKET_SPEED_UP = 2;

	public const int TYPE_MOBILE_EQUIPMENT_SPEED_UP = 3;

	public const int TYPE_DELAY_RATE_DOWN = 4;

	public const int TYPE_MOVE_SPEED_UP = 5;

	public const int TYPE_MOVE_AREA_UP = 6;

	public const int TYPE_CHANGE_ROUTE = 7;

	public const int TYPE_SATISFACTION_UP = 8;

	public const int TYPE_COST_DOWN = 9;

	public const int TYPE_CHIP_MODEL_PARAM_UP = 10;

	public const int TYPE_CAR_SPEED_UP = 11;

	public const int TYPE_CAR_CAPACITY_UP = 12;

	public const int TYPE_CAR_LEVEL_UP = 13;

	public const int TYPE_END = 14;

	public static readonly string[] EFFECT_CHANGE_FORMATS;

	public static readonly int[] BASE_RATES;

	public static readonly SkillData noneSkill;

	public string name_;

	public int type_;

	public int[] targets_;

	private int valueMin_;

	private int valueMax_;

	public int levelMax_;

	public int levelUpRate_;

	public string explain_;

	static SkillData()
	{
	}

	public override void Load(StringArrayStream sa)
	{
	}

	public int GetValue(int level)
	{
		return 0;
	}

	public static string GetEffectText(SkillData skill)
	{
		return null;
	}

	private static string GetGenerationAndGenderStr(SkillData skill)
	{
		return null;
	}

	public static string GetEffectChangeText(SkillData skill, int oldValue, int newValue)
	{
		return null;
	}
}
