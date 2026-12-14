using data;
using java.io;
using java.util;
using main;

namespace game;

public class ResearchManager
{
	public const int INITIAL_RESEARCHER_SLOT = 2;

	public const int MAX_RESEARCHER_SLOT = 10;

	private static readonly AppData apdat_;

	private static ResearchManager instance_;

	private Researcher[] researcherSlots_;

	private Vector<ResearchData>[] lockedResearchList_;

	private Vector<ResearchData>[] unlockedResearchList_;

	private int[] skillValues_;

	private int delayDownRate_;

	private int[] researchSpeedRates_;

	static ResearchManager()
	{
	}

	private ResearchManager()
	{
	}

	public static ResearchManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public int UpdateResearchList(bool checkTerms)
	{
		return 0;
	}

	public void UnlockResearch(ResearchData research)
	{
	}

	public void AssignResearchNumbers()
	{
	}

	private bool CheckTerm(ResearchData research)
	{
		return false;
	}

	public string[][][] MakeTermTexts(int type)
	{
		return null;
	}

	private string[][] MakeTermTexts(ResearchData research)
	{
		return null;
	}

	private string[] MakeTermTexts(int[] scr)
	{
		return null;
	}

	private string MakeCurrentValueText(int value)
	{
		return null;
	}

	private string MakeCurrentValueText(string value)
	{
		return null;
	}

	public Vector<ResearchData> GetUnlockedResearchList(int type)
	{
		return null;
	}

	public Vector<ResearchData> GetLockedResearchList(int type)
	{
		return null;
	}

	public void AddResearcher(int index, int characterIndex)
	{
	}

	public void ChangeResearcher(int index, int characterIndex)
	{
	}

	public void RemoveResearcher(int index)
	{
	}

	public void StartResearch(int researcherIndex, int researchDataId)
	{
	}

	public void ProgressAllResearches(int progressTime)
	{
	}

	public void CompleteResearch(int researcherId)
	{
	}

	public void CompleteResearch(Researcher researcher)
	{
	}

	public void DelayResearch(Researcher researcher)
	{
	}

	public void RecoverDelay(Researcher researcher)
	{
	}

	private void AddCompleteMailPopup(Researcher researcher)
	{
	}

	private void AddDelayMailPopup(Researcher researcher)
	{
	}

	private string GetMailMessageArgs(ResearchData research)
	{
		return null;
	}

	public int GetNumUnlockedResearchOf(int type)
	{
		return 0;
	}

	public Researcher GetResearcher(int slotIndex)
	{
		return null;
	}

	public Researcher SearchResearcher(int charaDataId)
	{
		return null;
	}

	public int GetOpenSlotsNum()
	{
		return 0;
	}

	public int GetOpenSlotCoinCost()
	{
		return 0;
	}

	public void AddSlot()
	{
	}

	private int GetMaxOpenSlotsNum()
	{
		return 0;
	}

	private void InitSkillValues()
	{
	}

	public void UpdateSkillValues()
	{
	}

	private void UpdateResearchSpeedRate(Researcher researcher)
	{
	}

	private void UpdateWicketSpeedUp(Researcher researcher)
	{
	}

	private void UpdateMobileEquipmentSpeed(Researcher researcher)
	{
	}

	private void UpdateDelayRateDown(Researcher researcher)
	{
	}

	private Vector<Character> GetTargetCharacters(SkillData skill)
	{
		return null;
	}

	private void UpdateCustomersMoveSpeed(Researcher researcher)
	{
	}

	private void UpdateCustomersMoveArea(Researcher researcher)
	{
	}

	private void UpdateChangeRoute(Researcher researcher)
	{
	}

	private void UpdateSatisfactionUp(Researcher researcher)
	{
	}

	private void UpdateCostDown(Researcher researcher)
	{
	}

	private void UpdateChipModelParam(Researcher researcher)
	{
	}

	private void UpdateCarModelSpeedUp(Researcher researcher)
	{
	}

	private void UpdateCarModelCapacityUp(Researcher researcher)
	{
	}

	public void PaySalary()
	{
	}

	public int TotalSalary()
	{
		return 0;
	}

	public int GetDelayDownRate()
	{
		return 0;
	}

	public int GetResearchSpeedRate(int type)
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
