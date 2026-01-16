using System;
using UnityEngine;

[Serializable]
public class logo : MonoBehaviour
{
	private bool loading;

	private Transform loadingRoundObjTransform;

	private AsyncOperation asyncLoading;

	public virtual void Start()
	{
		Application.targetFrameRate = 60;
		loadingRoundObjTransform = GameObject.Find("Canvas/LoadingRound").transform;
		Invoke("startLoading", 0.5f);
	}

	public virtual void Update()
	{
		float z = loadingRoundObjTransform.eulerAngles.z - 350f * Time.deltaTime;
		Vector3 eulerAngles = loadingRoundObjTransform.eulerAngles;
		float num = (eulerAngles.z = z);
		Vector3 vector = (loadingRoundObjTransform.eulerAngles = eulerAngles);
	}

	public virtual void startLoading()
	{
		loading = true;
		loadLevelActivate();
	}

	public virtual void loadLevelActivate()
	{
		asyncLoading = Application.LoadLevelAsync("splash");
		asyncLoading.allowSceneActivation = false;
		InvokeRepeating("loadLevelInvoke", 0.1f, 0.05f);
	}

	public virtual void loadLevelInvoke()
	{
		if (!(asyncLoading.progress < 0.9f))
		{
			CancelInvoke("loadLevelInvoke");
			Invoke("activateSceneWhenLoaded", 2f);
		}
	}

	public virtual void activateSceneWhenLoaded()
	{
		asyncLoading.allowSceneActivation = true;
	}

	public virtual void Main()
	{
	}
}
