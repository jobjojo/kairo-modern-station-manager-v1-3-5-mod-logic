using java.io;

namespace game;

public class TrainSetManager
{
	public const int TRAIN_SET_SLOTS_MAX = 30;

	private static TrainSetManager instance_;

	public TrainSet[] trainSetSlots_;

	static TrainSetManager()
	{
	}

	private TrainSetManager()
	{
	}

	public static TrainSetManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void ChangeTrainSet(int index, TrainSet trainSet)
	{
	}

	public void RemoveTrainSet(TrainSet trainSet)
	{
	}

	public TrainSet GetTrainSet(int index)
	{
		return null;
	}

	public int SearchEmptySlot()
	{
		return 0;
	}

	public TrainSet SearchTrainSetByPlatform(int platformNo)
	{
		return null;
	}

	public int CountTrainStock()
	{
		return 0;
	}

	public int CountRunningCarTypes()
	{
		return 0;
	}

	public int CountRunningTrainSets()
	{
		return 0;
	}

	public int SearchPlatformNoOfRoute(int route)
	{
		return 0;
	}

	public int[][] TotalRunningTrainSetAffinity()
	{
		return null;
	}

	public bool IsBonusTrainSet(TrainSet trainSet)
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
