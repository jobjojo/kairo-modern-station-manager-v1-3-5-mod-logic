using System;
using System.Collections.Generic;
using kairo.unity.component;
using kairo.unity.surface;
using kairo.unity.ui;

namespace kairo.unity.form;

public class FormBase : TouchValueAccessor, IComponentContainer
{
	internal int id_;

	internal string leftSoftLabel_;

	internal string rightSoftLabel_;

	internal string softLabel3_;

	internal string softLabel4_;

	internal int formProcMode_;

	internal FormManagerBase formManager_;

	internal int continuousUpdate_;

	internal int frameRate_;

	internal int updateFrameRate_;

	internal bool frameSkip_;

	public const int FORMID_CONTROLLER = 200;

	public const int FORMID_LANGUAGESELECT = 201;

	public const int FORMID_GAMEOVER = 202;

	public const int FORMID_DIALOG = 203;

	public List<UIComponent> Components { get; private set; }

	public virtual bool IsFilledScreen => false;

	public FormBase(int id)
	{
	}

	public virtual bool Init()
	{
		return false;
	}

	public virtual void Draw(Graphics g)
	{
	}

	public virtual bool Update()
	{
		return false;
	}

	public virtual bool Resume()
	{
		return false;
	}

	public virtual int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public virtual void SetTouchValue(int type, int value)
	{
	}

	public virtual void Suspend()
	{
	}

	public virtual bool Finish()
	{
		return false;
	}

	public void SetSoftLabel(string left, string right, string soft3 = null, string soft4 = null)
	{
	}

	public string GetLeftSoftLabel()
	{
		return null;
	}

	public string GetRightSoftLabel()
	{
		return null;
	}

	public string GetSoftLabel3()
	{
		return null;
	}

	public string GetSoftLabel4()
	{
		return null;
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public bool Pop()
	{
		return false;
	}

	public virtual bool CheckMainWindow()
	{
		return false;
	}

	public bool CheckUsable()
	{
		return false;
	}

	public int GetId()
	{
		return 0;
	}

	public int GetProcessMode()
	{
		return 0;
	}

	public void SetProcessMode(int mode)
	{
	}

	public bool IsAlive()
	{
		return false;
	}

	public virtual bool ProcessEvent(AppEvent evt)
	{
		return false;
	}

	public virtual bool ProcessBackKey()
	{
		return false;
	}

	public void SetFrameRate(int frameRate, int updateFrameRate = -1, bool frameSkip = false)
	{
	}

	public void SetFrameRate(bool frameSkip)
	{
	}

	public T AddComponent<T>(T component, UIComponent.DisplayModes mode, int layer = 0) where T : UIComponent
	{
		return null;
	}

	public T AddComponent<T>(T component) where T : UIComponent
	{
		return null;
	}

	public void RemoveComponent(UIComponent component)
	{
	}

	public T GetComponent<T>() where T : UIComponent
	{
		return null;
	}

	public T GetComponent<T>(string name) where T : UIComponent
	{
		return null;
	}

	public UIComponent GetComponent(Type type)
	{
		return null;
	}

	public UIComponent GetComponent(Type type, string name)
	{
		return null;
	}

	public UIComponent GetComponent(string name)
	{
		return null;
	}

	public void UpdateComponents()
	{
	}

	public void DrawComponents(Graphics g)
	{
	}

	public void DrawComponents(Graphics g, int layer)
	{
	}

	public void DrawComponents(Graphics g, int beginLayer, int lastLayer)
	{
	}
}
