using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class splash : MonoBehaviour
{
	private bool loading;

	private Image loadingProgressImageComponenet;

	private AsyncOperation asyncLoading;

	private float loadingSmoothVel;

	private float loadingSmoothValue;

	public splash()
	{
		loading = true;
	}

	public virtual void Start()
	{
		loadingProgressImageComponenet = (Image)GameObject.Find("Canvas/Splash/LoadingProgress").GetComponent(typeof(Image));
		startLoading();
	}

	public virtual void Update()
	{
		if (loading)
		{
			loadingSmoothValue = Mathf.SmoothDamp(loadingSmoothValue, asyncLoading.progress * 100f / 100f, ref loadingSmoothVel, 0.6f);
			loadingProgressImageComponenet.fillAmount = loadingSmoothValue * 1.11f;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			activateLoadedScene();
		}
	}

	public virtual void startLoading()
	{
		loading = true;
		loadLevelActivate();
	}

	public virtual void loadLevelActivate()
	{
		asyncLoading = Application.LoadLevelAsync("1");
		asyncLoading.allowSceneActivation = false;
		InvokeRepeating("loadLevelInvoke", 0.1f, 0.05f);
	}

	public virtual void loadLevelInvoke()
	{
		if (!(loadingSmoothValue * 1.11f < 0.998f))
		{
			loading = false;
			GameObject.Find("Canvas/Splash/LoadingBack").SetActive(false);
			GameObject.Find("Canvas/Splash/LoadingProgress").SetActive(false);
			GameObject.Find("Canvas/Splash/LoadingText").SetActive(false);
			CancelInvoke("loadLevelInvoke");
		}
	}

	public virtual void activateLoadedScene()
	{
		asyncLoading.allowSceneActivation = true;
	}

	public virtual void Main()
	{
	}
}
