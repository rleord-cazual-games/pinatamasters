using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class musicPlayer : MonoBehaviour
{
	private string[] musicArray;

	[NonSerialized]
	public static bool playNextTrack = true;

	private AudioSource thisAudioSource;

	public musicPlayer()
	{
		musicArray = new string[2] { "bowling3-music3", "bowling3-music3" };
	}

	public virtual void Start()
	{
		thisAudioSource = GetComponent<AudioSource>();
	}

	public virtual void Update()
	{
		if (!(mainScript.musicVol <= 0f) && !thisAudioSource.isPlaying && playNextTrack)
		{
			thisAudioSource.clip = (AudioClip)Resources.Load("Musics/" + musicArray[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)musicArray))], typeof(AudioClip));
			thisAudioSource.Play();
		}
	}

	public virtual void Main()
	{
	}
}
