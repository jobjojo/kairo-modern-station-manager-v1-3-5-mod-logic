using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class TrainManager
{
	private static TrainManager instance_;

	private static AppData apdat_;

	private static TrainSetManager trainSetMan_;

	private int frame_;

	private Vector<Train> trains_;

	private bool[] isTiming_;

	static TrainManager()
	{
	}

	private TrainManager()
	{
	}

	public void Init()
	{
	}

	public static TrainManager GetInstance()
	{
		return null;
	}

	private void AppearTrain(int index)
	{
	}

	private int SelectTrainDir(int platformDir)
	{
		return 0;
	}

	private Train CreateTrain(TrainSet trainSet)
	{
		return null;
	}

	public int GetTrainAppearanceIntervalFrame(TrainSet trainSet, RouteData route)
	{
		return 0;
	}

	public void Update()
	{
	}

	public void Draw(int offX, int offY)
	{
	}

	public void DrawDebugInfo(Graphics g)
	{
	}

	private void DrawPassengerNum(int offX, int offY, Train train, int depth)
	{
	}

	public TrainSet GetTrainSet(int index)
	{
		return null;
	}

	public TrainSet SearchTrainSet(int platformNo)
	{
		return null;
	}

	public Train SearchTrainStoppingAt(int platformNo)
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

	public TrainSet CreateTrainSet(int index, CarModel[] carModels)
	{
		return null;
	}

	public void RemoveTrainSet(TrainSet trainSet)
	{
	}

	public int SearchEmptyTrainSetSlot()
	{
		return 0;
	}

	public void ResetFrame()
	{
	}

	public int SearchPlatformNoOfRoute(int route)
	{
		return 0;
	}

	public void UpdateMaxPassengers()
	{
	}

	public string MakeTrainSetName()
	{
		return null;
	}

	public void OnTrainStopped(Train train)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
