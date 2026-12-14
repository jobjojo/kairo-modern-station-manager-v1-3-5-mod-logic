using data;
using java.io;
using kairo.unity.ui;
using main;

namespace game;

public class MissionManager
{
	private const int STATE_IDLE = 0;

	private const int STATE_CHALLENGING = 1;

	private const int STATE_SUSPENDED = 2;

	private const int STATE_COMPLETED = 3;

	private static MissionManager instance_;

	private static AppData apdat_;

	private int value_;

	private int targetValue_;

	private int reward_;

	private int state_;

	private MissionData mission_;

	public static bool targetValueToOne_;

	static MissionManager()
	{
	}

	private MissionManager()
	{
	}

	public static MissionManager GetInstance()
	{
		return null;
	}

	public MissionData GetTodayMission()
	{
		return null;
	}

	public void StartMission()
	{
	}

	public bool IsChallenging()
	{
		return false;
	}

	public bool IsSuspended()
	{
		return false;
	}

	public bool IsCompleted()
	{
		return false;
	}

	public bool IsTarget(ChipModel model)
	{
		return false;
	}

	public bool IsTarget(Character chara)
	{
		return false;
	}

	public int GetValue()
	{
		return 0;
	}

	public int GetReward()
	{
		return 0;
	}

	public void AddValue(int value)
	{
	}

	private void CompleteMission()
	{
	}

	private void FailMission()
	{
	}

	private void ResetMission()
	{
	}

	public void SuspendMission()
	{
	}

	public void ResumeMission()
	{
	}

	public int GetProgressRate()
	{
		return 0;
	}

	public int GetTodayRemainingMissionNum()
	{
		return 0;
	}

	public string MakeTodayMissionTermText()
	{
		return null;
	}

	public void Update()
	{
	}

	public void DrawProgressGauge(Graphics g, int x, int y)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
