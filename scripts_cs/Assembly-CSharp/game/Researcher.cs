using data;
using java.io;
using main;

namespace game;

public class Researcher
{
	public const int NO_CHARACTER = -1;

	public const int NO_RESEARCH = -1;

	private static AppData apdat_;

	private int characterIndex_;

	private int researchIndex_;

	private int remainingTime_;

	private int delayTimingRatio_;

	private bool bigSuccessful_;

	private bool isDelay_;

	static Researcher()
	{
	}

	public Researcher()
	{
	}

	public Researcher(int characterIndex)
	{
	}

	public void StartResearch(int researchIndex)
	{
	}

	public void ProgressResearch(int progressTime)
	{
	}

	public void DelayResearch()
	{
	}

	public void RecoverDelay()
	{
	}

	public void CompleteResearch()
	{
	}

	public Character GetCharacter()
	{
		return null;
	}

	public ResearchData GetResearch()
	{
		return null;
	}

	public int GetRemainingTime()
	{
		return 0;
	}

	public int GetDelayTimingRatio()
	{
		return 0;
	}

	public bool IsRunning()
	{
		return false;
	}

	public bool BigSuccessful()
	{
		return false;
	}

	public int GetProgressRatio()
	{
		return 0;
	}

	public int GetLevel()
	{
		return 0;
	}

	public int GetLevelMax()
	{
		return 0;
	}

	public bool IsLevelMax()
	{
		return false;
	}

	public SkillData GetSkill()
	{
		return null;
	}

	public int GetSkillValue()
	{
		return 0;
	}

	public int GetLevelExp()
	{
		return 0;
	}

	public static int GetLevelExp(int currentLevel, int rate)
	{
		return 0;
	}

	public bool AddExp(int exp)
	{
		return false;
	}

	public int GetExpRate()
	{
		return 0;
	}

	public static int GetExpRate(Character chara)
	{
		return 0;
	}

	public int GetSalary()
	{
		return 0;
	}

	public bool IsDelay()
	{
		return false;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
