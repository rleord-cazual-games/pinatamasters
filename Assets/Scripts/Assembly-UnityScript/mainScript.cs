using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityScript.Lang;

[Serializable]
public class mainScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024aiStart_0024232 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024_0024140_0024233;

			internal Vector3 _0024_0024141_0024234;

			internal float _0024_0024142_0024235;

			internal Vector3 _0024_0024143_0024236;

			internal mainScript _0024self__0024237;

			public _0024(mainScript self_)
			{
				_0024self__0024237 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__0024237.aiPlaying = true;
					_0024self__0024237.playerNameString = "CPU";
					_0024self__0024237.showBottomBlinkingText("THINKING...");
					_0024self__0024237.strikeSoundPlayed = false;
					_0024self__0024237.hitStarted = false;
					_0024self__0024237.ballReachedEnd = false;
					_0024self__0024237.enteredGutterballTrigger = false;
					result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 2:
					if (_0024self__0024237.curShot == 0)
					{
						float num = (_0024_0024140_0024233 = UnityEngine.Random.Range(-1f, 1f));
						Vector3 vector = (_0024_0024141_0024234 = _0024self__0024237.thisTransform.position);
						float num2 = (_0024_0024141_0024234.x = _0024_0024140_0024233);
						Vector3 vector2 = (_0024self__0024237.thisTransform.position = _0024_0024141_0024234);
					}
					else
					{
						_0024self__0024237.i = 0;
						while (_0024self__0024237.i < 10)
						{
							if (_0024self__0024237.fallenArray[_0024self__0024237.i] == 0)
							{
								float num3 = (_0024_0024142_0024235 = _0024self__0024237.pinsArray[_0024self__0024237.i].transform.position.x);
								Vector3 vector4 = (_0024_0024143_0024236 = _0024self__0024237.thisTransform.position);
								float num4 = (_0024_0024143_0024236.x = _0024_0024142_0024235);
								Vector3 vector5 = (_0024self__0024237.thisTransform.position = _0024_0024143_0024236);
								break;
							}
							_0024self__0024237.i++;
						}
					}
					result = (Yield(3, new WaitForSeconds(1.2f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024237.thisRigidbody.velocity = new Vector3(UnityEngine.Random.Range(-0.6f, 0.6f), 0f, UnityEngine.Random.Range(_0024self__0024237.minForce + 20, _0024self__0024237.maxForce - 10));
					_0024self__0024237.shotStarted = true;
					_0024self__0024237.hideBottomBlinkingText();
					if (soundEnabled)
					{
						_0024self__0024237.ballRollingAudioSource.volume = 1f;
					}
					else
					{
						_0024self__0024237.ballRollingAudioSource.volume = 0f;
					}
					_0024self__0024237.ballRollingAudioSource.Play();
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal mainScript _0024self__0024238;

		public _0024aiStart_0024232(mainScript self_)
		{
			_0024self__0024238 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024238);
		}
	}

	private int i;

	private int j;

	private int screenWidth;

	private bool gamePaused;

	private bool gameComplete;

	[NonSerialized]
	public static GAME_MODES gameMode = GAME_MODES.NORMAL;

	private Rigidbody thisRigidbody;

	private Transform thisTransform;

	private Transform cameraObjTransform;

	private Transform camParentObjMainMenuTransform;

	private Transform camParentObjInGameTransform;

	private Transform camParentObjBallSelectTransform;

	private Transform camParentObjChangeAlleyTransform;

	private GameObject innerMesh;

	private Transform innerMeshTransform;

	private Transform ballShadowObjTransform;

	private GameObject ballGutterShadowObj;

	private Transform specObjTransform;

	private GameObject[] pinsArray;

	private Rigidbody[] pinsRigidbodyArray;

	private Animator wiperAnimatorComponent;

	private Transform wiperShadowObjTransform;

	private Renderer wiperShadowObjRenderer;

	private Transform wiperShadowPosTargetTransform;

	private Transform pinSetterObjTransform;

	private Transform touchTrailObjTransform;

	private GameObject gameOverParticleParent1;

	private GameObject gameOverParticleParent2;

	private GameObject[] uiPinsDisplayObjArray;

	private GameObject scorecardObj;

	private RectTransform scorecardParentRectTransform;

	private float scorecardTargetPosY;

	private Transform scorecardArrowTransform;

	private Text[] scorecardScoreTexts;

	private Text[] scorecardTotalTexts;

	private RectTransform[] scorecardNamesBtnsRectTransform;

	private Text[] scorecardNamesTexts;

	private GameObject bottomBlinkingTextObj;

	private Text bottomBlinkingTextText;

	private GameObject termDisplayObj;

	private RectTransform curTurnDisplayRectTransform;

	private float curTurnDisplayTargetPosX;

	private Text curTurnDisplayText;

	private InputField[] enterNamePlayerTexts;

	private GameObject ballsLockedObj;

	private Text highScoreText;

	private GameObject gameOverPanelDraw;

	private GameObject gameOverPanelSinglePlayer;

	private GameObject gameOverPanelVsCPU;

	private GameObject gameOverPanelPassNPlay;

	private Text gameOverSinglePlayerScoreText;

	private GameObject gameOverSPNewBestScore;

	private Text gameOverVsCPUP1NameText;

	private Text gameOverVsCPUScoreP1Text;

	private Text gameOverVsCPUScoreP2Text;

	private Text gameOverVsCPUWinnerNameText;

	private Text gameOverPassNPlayAllScoresText;

	private Text gameOverPassNPlayNameText;

	private Toggle spinToggleComponent1;

	private Toggle spinToggleComponent2;

	public LayerMask layerMaskGround;

	private RaycastHit rayHit;

	private Vector3 camPosVelocity;

	private Vector3 camParentPosVelocity;

	private Vector3 camRotVelocity;

	private Vector3 camTargetPos;

	private int camTargetPosLimitX;

	private int camTargetPosLimitZ;

	private float cameraAnimSpeed;

	private float curX;

	private float prevX;

	private int TAP_RECT_HEIGHT;

	private bool tapStarted;

	private Vector2 tapStartPos;

	private Vector2 tapEndPos;

	private float tapStartTime;

	private float tapEndTime;

	private float tapEndDuration;

	private int minForce;

	private int maxForce;

	private int forceCancel;

	private float shootForce;

	private float shootAngle;

	private int MAX_SHOOT_ANGLE;

	private int SHOOT_FORCE;

	private bool shotStarted;

	private bool hitStarted;

	private bool ballReachedEnd;

	private bool enteredGutterballTrigger;

	private int[] throwNumber;

	private int[] throwNumForString;

	private int curShot;

	private int curFrame;

	private int[] nextFrameToCalculate;

	private int[] nextFrameToCalculateShotNum;

	private int[][] runningTotalScoreArray;

	private int[][] eachShotScoreArray;

	private string[][] eachShotScoreString;

	private int[][] strikeSpareArray;

	private int[] lastTurkeyHappened;

	[NonSerialized]
	public static int playerCount = 1;

	private int currentTurn;

	private int passNPlayWinner;

	private float ballOffsetLimit;

	private Vector3 ballStartPos;

	private Vector3[] pinPosArray;

	private int[] fallenArray;

	private int totalFallenPins;

	[NonSerialized]
	public static string[] playerNames = new string[4] { "Player 1", "Player 2", "Player 3", "Player 4" };

	private bool scorecardActive;

	private float scorecardAnimValue;

	private float scorecardAnimTarget;

	private float scorecardAnimVel;

	private string playerNameString;

	private int scorecardCurrentPlayer;

	private bool scorecardShowingFromArrow;

	private float curTurnAnimValue;

	private float curTurnAnimTarget;

	private float curTurnAnimVel;

	private int pauseBtnSize;

	private bool showHelpScreen;

	private bool aiPlaying;

	private bool ballSelectionActive;

	private int[] ballSelectionGroup;

	private Transform ballSelectedArrowObjTransform;

	private Transform ballSelectedArrowHideParentTransform;

	private GameObject[] ballSelectionBallArray;

	private GameObject[] ballSelectionBallMeshParentArray;

	private GameObject[] ballSelectionBallMeshArray;

	private int[] curSelectedBall;

	private float ballSelRotationVel;

	private Texture[] ballsTextures;

	private bool showBallSelectHelp;

	private float[] ballSelMoveUpAnimValue;

	private float[] ballSelMoveUpAnimTarget;

	private float[] ballSelMoveUpAnimVel;

	private float ballSelArrowAnimVel;

	[NonSerialized]
	public static float ballSelectMoveGroupTarget;

	private float ballSelectMoveGroupVel;

	[NonSerialized]
	public static float ballSelectMoveGroupValue;

	private Transform ballGroupSelectArrowTransform;

	private Toggle randomBallToggleComponent;

	private int[] randomBallEnabled;

	private Text ballSelectTitleText;

	[NonSerialized]
	public static bool randomAlleyEnabled;

	private Toggle randomAlleyToggleComponent;

	private GameObject changeAlleyParentObj;

	private Renderer groundObjRenderer;

	private Renderer maskObjRenderer;

	private int selectedGround;

	private int selectedMask;

	public Texture[] groundTextureArray;

	public Texture[] maskTextureArray;

	[NonSerialized]
	public static int totalStrikesVal;

	[NonSerialized]
	public static int totalSparesVal;

	[NonSerialized]
	public static int totalThrowsVal;

	[NonSerialized]
	public static int totalGamesPlayed;

	[NonSerialized]
	public static int totalScore;

	[NonSerialized]
	public static int bestScore;

	[NonSerialized]
	public static string averageScore = string.Empty;

	[NonSerialized]
	public static int totalTimePlayed;

	[NonSerialized]
	public static string totalTimeFormated;

	private int timeAlreadySaved;

	private int[] highscoresArray;

	private string[] highscoresNamesArray;

	private AudioSource musicAudioSource;

	private AudioSource thisAudioSource;

	private AudioSource ballRollingAudioSource;

	private AudioSource uiAudioSource;

	private AudioClip buttonClickSound;

	private AudioClip[] strikeSounds;

	private AudioClip[] strikeCheersSounds;

	private AudioClip[] spareCheersSounds;

	private AudioClip[] gutterballSounds;

	private AudioClip onePinFallSound;

	private AudioClip ballRollingSound;

	private bool strikeSoundPlayed;

	private AudioClip gameCompleteSound;

	private AudioClip gameCompleteMusic;

	private AudioClip swooshSound1;

	[NonSerialized]
	public static bool soundEnabled;

	[NonSerialized]
	public static float musicVol;

	private bool spinAfterThrow;

	private float spinValue;

	private float spinTouchStartX;

	private float spinTouchMinX;

	private float spinTouchMaxX;

	private float spinTouchEndX;

	[NonSerialized]
	public static bool showAds;

	[NonSerialized]
	public static int adDisplacement;

	private string curScreen;

	private string prevScreen;

	private string screenToGoAfterMenuAnim;

	private Hashtable screensNameArray;

	private GameObject[] screensObjArray;

	[NonSerialized]
	public static float dtTimeAtLastFrame;

	[NonSerialized]
	public static float dtTimeAtCurrentFrame;

	[NonSerialized]
	public static float deltaTimeCustom;

	[NonSerialized]
	public static bool bAnimateGui = true;

	[NonSerialized]
	public static float btnAnimValue = 1f;

	private float btnAnimVel;

	private float btnAnimTarget;

	private float btnAnimCompleteCheckVal;

	private string whatToDoAfterMenuAnim;

	[NonSerialized]
	public static float gameNamePos = 1f;

	private float gameNameTargetPos;

	private float gameNameVel;

	[NonSerialized]
	public static string version = "v1.0";

	private float pinsUpDownAnimValue;

	private float pinSetterUpDownAnimValue;

	private bool _debug;

	public mainScript()
	{
		scorecardScoreTexts = new Text[21];
		scorecardTotalTexts = new Text[10];
		scorecardNamesBtnsRectTransform = new RectTransform[4];
		scorecardNamesTexts = new Text[4];
		enterNamePlayerTexts = new InputField[4];
		camPosVelocity = new Vector3(0f, 0f, 0f);
		camParentPosVelocity = new Vector3(0f, 0f, 0f);
		camRotVelocity = new Vector3(0f, 0f, 0f);
		camTargetPos = new Vector3(0f, 0f, 0f);
		camTargetPosLimitX = 3;
		camTargetPosLimitZ = 85;
		TAP_RECT_HEIGHT = (int)((float)Screen.height / 3.2f);
		minForce = 30;
		maxForce = 70;
		forceCancel = 20;
		MAX_SHOOT_ANGLE = 25;
		SHOOT_FORCE = 70;
		throwNumber = new int[4];
		throwNumForString = new int[4];
		nextFrameToCalculate = new int[4];
		nextFrameToCalculateShotNum = new int[4];
		runningTotalScoreArray = new int[4][]
		{
			new int[10],
			new int[10],
			new int[10],
			new int[10]
		};
		eachShotScoreArray = new int[4][]
		{
			new int[21],
			new int[21],
			new int[21],
			new int[21]
		};
		eachShotScoreString = new string[4][]
		{
			new string[21]
			{
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty
			},
			new string[21]
			{
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty
			},
			new string[21]
			{
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty
			},
			new string[21]
			{
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty
			}
		};
		strikeSpareArray = new int[4][]
		{
			new int[10],
			new int[10],
			new int[10],
			new int[10]
		};
		lastTurkeyHappened = new int[4];
		ballOffsetLimit = 4.5f;
		fallenArray = new int[10];
		scorecardAnimValue = 1f;
		scorecardAnimTarget = scorecardAnimValue;
		curTurnAnimValue = 1f;
		curTurnAnimTarget = curTurnAnimValue;
		pauseBtnSize = (int)((float)Screen.width / 6.4f);
		showHelpScreen = true;
		ballSelectionGroup = new int[4];
		curSelectedBall = new int[4];
		showBallSelectHelp = true;
		ballSelMoveUpAnimValue = new float[16];
		ballSelMoveUpAnimTarget = new float[16];
		ballSelMoveUpAnimVel = new float[16];
		randomBallEnabled = new int[4];
		highscoresArray = new int[5];
		highscoresNamesArray = new string[5];
		spinAfterThrow = true;
		curScreen = "MainMenu";
		prevScreen = "MainMenu";
		screenToGoAfterMenuAnim = "null";
		whatToDoAfterMenuAnim = string.Empty;
	}

	public virtual void Awake()
	{
		AdmobAd.Instance();
		curTurnDisplayRectTransform = (RectTransform)GameObject.Find("Canvas/InGame/CurTurnDisplay").GetComponent(typeof(RectTransform));
		curTurnDisplayTargetPosX = curTurnDisplayRectTransform.anchoredPosition.x;
		float x = curTurnDisplayTargetPosX - curTurnAnimValue * curTurnDisplayTargetPosX;
		Vector2 anchoredPosition = curTurnDisplayRectTransform.anchoredPosition;
		float num = (anchoredPosition.x = x);
		Vector2 vector = (curTurnDisplayRectTransform.anchoredPosition = anchoredPosition);
		curTurnDisplayText = (Text)GameObject.Find("Canvas/InGame/CurTurnDisplay/Name").GetComponent(typeof(Text));
	}

	public virtual void Start()
	{
		Time.timeScale = 1f;
		useGUILayout = false;
		screenWidth = Screen.width;
		GameObject.Find("Canvas/HighScores/GameCenterBtn").SetActive(false);
		loadSavedData();
		thisRigidbody = GetComponent<Rigidbody>();
		thisTransform = transform;
		cameraObjTransform = GameObject.Find("camera").transform;
		camParentObjMainMenuTransform = GameObject.Find("cameraMainMenuParent").transform;
		camParentObjInGameTransform = GameObject.Find("cameraInGameParent").transform;
		camParentObjBallSelectTransform = GameObject.Find("cameraBallSelectParent").transform;
		camParentObjChangeAlleyTransform = GameObject.Find("cameraAlleySelectParent").transform;
		innerMesh = GameObject.Find("ball/ballMesh");
		innerMeshTransform = innerMesh.transform;
		ballShadowObjTransform = GameObject.Find("ballShadow").transform;
		ballGutterShadowObj = GameObject.Find("ballShadow/ballShadowGutter");
		ballGutterShadowObj.SetActive(false);
		specObjTransform = GameObject.Find("ball/spec").transform;
		wiperAnimatorComponent = GameObject.Find("levelParent/wiper1").GetComponent<Animator>();
		wiperShadowObjTransform = GameObject.Find("wiperShadow").transform;
		wiperShadowObjRenderer = wiperShadowObjTransform.gameObject.GetComponent<Renderer>();
		float a = 0f;
		Color color = wiperShadowObjRenderer.material.color;
		float num = (color.a = a);
		Color color2 = (wiperShadowObjRenderer.material.color = color);
		wiperShadowPosTargetTransform = GameObject.Find("levelParent/wiper1/wiperMesh1/wiperMesh2/wiperMesh3/collisionPos").transform;
		pinSetterObjTransform = GameObject.Find("levelParent/pinSetter").transform;
		touchTrailObjTransform = GameObject.Find("touchTrail").transform;
		gameOverParticleParent1 = GameObject.Find("Canvas/GameOver/ParticleParent1");
		gameOverParticleParent2 = GameObject.Find("Canvas/GameOver/ParticleParent2");
		scorecardObj = GameObject.Find("Canvas/InGame/ScorecardParent/Scorecard");
		scorecardObj.SetActive(false);
		scorecardParentRectTransform = (RectTransform)GameObject.Find("Canvas/InGame/ScorecardParent").GetComponent(typeof(RectTransform));
		scorecardTargetPosY = scorecardParentRectTransform.anchoredPosition.y;
		float y = scorecardTargetPosY - scorecardAnimValue * scorecardTargetPosY;
		Vector2 anchoredPosition = scorecardParentRectTransform.anchoredPosition;
		float num2 = (anchoredPosition.y = y);
		Vector2 vector = (scorecardParentRectTransform.anchoredPosition = anchoredPosition);
		scorecardArrowTransform = GameObject.Find("Canvas/InGame/ScorecardParent/Arrow").transform;
		for (i = 0; i < 21; i++)
		{
			scorecardScoreTexts[i] = (Text)GameObject.Find("Canvas/InGame/ScorecardParent/Scorecard/Score" + i).GetComponent(typeof(Text));
			if (i < 10)
			{
				scorecardTotalTexts[i] = (Text)GameObject.Find("Canvas/InGame/ScorecardParent/Scorecard/Total" + i).GetComponent(typeof(Text));
			}
			if (i < 4)
			{
				scorecardNamesBtnsRectTransform[i] = (RectTransform)GameObject.Find("Canvas/InGame/ScorecardParent/NamesGroup/NameBtn" + i).GetComponent(typeof(RectTransform));
				scorecardNamesTexts[i] = (Text)GameObject.Find("Canvas/InGame/ScorecardParent/NamesGroup/NameBtn" + i + "/Text").GetComponent(typeof(Text));
			}
		}
		bottomBlinkingTextObj = GameObject.Find("Canvas/InGame/BottomBlinkingText");
		bottomBlinkingTextText = (Text)bottomBlinkingTextObj.GetComponent(typeof(Text));
		termDisplayObj = GameObject.Find("Canvas/InGame/TermDisplayParent/TermDisplay");
		termDisplayObj.SetActive(false);
		enterNamePlayerTexts[0] = (InputField)GameObject.Find("Canvas/EnterName/NamePlayer1").GetComponent(typeof(InputField));
		enterNamePlayerTexts[1] = (InputField)GameObject.Find("Canvas/EnterName/NamePlayer2").GetComponent(typeof(InputField));
		enterNamePlayerTexts[2] = (InputField)GameObject.Find("Canvas/EnterName/NamePlayer3").GetComponent(typeof(InputField));
		enterNamePlayerTexts[3] = (InputField)GameObject.Find("Canvas/EnterName/NamePlayer4").GetComponent(typeof(InputField));
		enterNamePlayerTexts[0].text = playerNames[0];
		enterNamePlayerTexts[1].text = playerNames[1];
		enterNamePlayerTexts[2].text = playerNames[2];
		enterNamePlayerTexts[3].text = playerNames[3];
		ballsLockedObj = GameObject.Find("ballSelectionParent/ballsLocked");
		highScoreText = (Text)GameObject.Find("Canvas/HighScores/Texts").GetComponent(typeof(Text));
		setHighScoresText();
		gameOverPanelDraw = GameObject.Find("Canvas/GameOver/Panels/Draw");
		gameOverPanelSinglePlayer = GameObject.Find("Canvas/GameOver/Panels/SinglePlayer");
		gameOverPanelVsCPU = GameObject.Find("Canvas/GameOver/Panels/VsCPU");
		gameOverPanelPassNPlay = GameObject.Find("Canvas/GameOver/Panels/PassNPlay");
		gameOverSinglePlayerScoreText = GameObject.Find("Canvas/GameOver/Panels/SinglePlayer/ScoreText").GetComponent<Text>();
		gameOverSPNewBestScore = GameObject.Find("Canvas/GameOver/Panels/SinglePlayer/NewBestScore");
		gameOverVsCPUP1NameText = GameObject.Find("Canvas/GameOver/Panels/VsCPU/NamePlayer1Text").GetComponent<Text>();
		gameOverVsCPUScoreP1Text = GameObject.Find("Canvas/GameOver/Panels/VsCPU/ScorePlayer1Text").GetComponent<Text>();
		gameOverVsCPUScoreP2Text = GameObject.Find("Canvas/GameOver/Panels/VsCPU/ScorePlayer2Text").GetComponent<Text>();
		gameOverVsCPUWinnerNameText = GameObject.Find("Canvas/GameOver/Panels/VsCPU/WinnerNameText").GetComponent<Text>();
		gameOverPassNPlayAllScoresText = GameObject.Find("Canvas/GameOver/Panels/PassNPlay/AllScoresText").GetComponent<Text>();
		gameOverPassNPlayNameText = GameObject.Find("Canvas/GameOver/Panels/PassNPlay/NameText").GetComponent<Text>();
		spinToggleComponent1 = (Toggle)GameObject.Find("Canvas/Settings/SpinToggle1").GetComponent(typeof(Toggle));
		spinToggleComponent2 = (Toggle)GameObject.Find("Canvas/Settings/SpinToggle2").GetComponent(typeof(Toggle));
		setSpinToggleOption(spinAfterThrow);
		if (Screen.width + Screen.height == 1792 || Screen.width + Screen.height == 3584)
		{
			float num3 = 0.8f;
			Vector3 localScale = scorecardParentRectTransform.localScale;
			float num4 = (localScale.y = num3);
			Vector3 vector3 = (scorecardParentRectTransform.localScale = localScale);
			float x = num3;
			Vector3 localScale2 = scorecardParentRectTransform.localScale;
			float num5 = (localScale2.x = x);
			Vector3 vector5 = (scorecardParentRectTransform.localScale = localScale2);
			scorecardTargetPosY *= 0.8f;
			float y2 = scorecardTargetPosY - scorecardAnimValue * scorecardTargetPosY;
			Vector2 anchoredPosition2 = scorecardParentRectTransform.anchoredPosition;
			float num6 = (anchoredPosition2.y = y2);
			Vector2 vector7 = (scorecardParentRectTransform.anchoredPosition = anchoredPosition2);
		}
		pinsArray = new GameObject[10];
		pinsRigidbodyArray = new Rigidbody[10];
		pinPosArray = new Vector3[10];
		uiPinsDisplayObjArray = new GameObject[10];
		for (i = 0; i < 10; i++)
		{
			pinsArray[i] = GameObject.Find("pin" + i);
			pinsRigidbodyArray[i] = pinsArray[i].GetComponent<Rigidbody>();
			pinPosArray[i] = pinsArray[i].transform.position;
			uiPinsDisplayObjArray[i] = GameObject.Find("Canvas/InGame/ScorecardParent/PinsDisplay/Front" + i);
		}
		camParentObjMainMenuTransform.position = new Vector3(0f, 9f, -48f);
		Vector3 vector9 = new Vector3(9.5f, 0f, 0f);
		Quaternion rotation = camParentObjMainMenuTransform.rotation;
		Vector3 vector10 = (rotation.eulerAngles = vector9);
		Quaternion quaternion = (camParentObjMainMenuTransform.rotation = rotation);
		cameraObjTransform.parent = camParentObjMainMenuTransform;
		ballStartPos = thisTransform.position;
		ballSelectedArrowObjTransform = GameObject.Find("ballSelectionParent/arrowBallSelection").transform;
		ballSelectedArrowObjTransform.localScale = Vector3.zero;
		ballSelectedArrowHideParentTransform = GameObject.Find("ballSelectionParent/arrowHideParent").transform;
		ballSelectionBallArray = new GameObject[16];
		ballSelectionBallMeshParentArray = new GameObject[16];
		ballSelectionBallMeshArray = new GameObject[16];
		for (i = 0; i < 16; i++)
		{
			ballSelectionBallArray[i] = GameObject.Find("ballSelectionParent/" + i);
			ballSelectionBallMeshParentArray[i] = GameObject.Find("ballSelectionParent/" + i + "/parent");
			ballSelectionBallMeshArray[i] = GameObject.Find("ballSelectionParent/" + i + "/parent/mesh");
			ballSelectionBallMeshArray[i].transform.localEulerAngles = new Vector3(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 360));
		}
		hideBallSelection();
		ballGroupSelectArrowTransform = GameObject.Find("ballSelectionParent/groupSelectArrow").transform;
		randomBallToggleComponent = (Toggle)GameObject.Find("Canvas/BallSelect/RandomToggle").GetComponent(typeof(Toggle));
		ballSelectTitleText = (Text)GameObject.Find("Canvas/BallSelect/Title").GetComponent(typeof(Text));
		ballsTextures = new Texture[16];
		for (i = 0; i < 16; i++)
		{
			ballsTextures[i] = (Texture)Resources.Load("Textures/" + i);
			ballSelectionBallMeshArray[i].GetComponent<Renderer>().material.mainTexture = ballsTextures[i];
		}
		setBallForPlayer();
		changeAlleyParentObj = GameObject.Find("changeAlleyParent");
		changeAlleyParentObj.SetActive(false);
		groundObjRenderer = GameObject.Find("levelParent/laneWood2").GetComponent<Renderer>();
		maskObjRenderer = GameObject.Find("levelParent/maskMesh").GetComponent<Renderer>();
		randomAlleyToggleComponent = (Toggle)GameObject.Find("Canvas/ChangeAlley/RandomToggle").GetComponent(typeof(Toggle));
		if (randomAlleyEnabled)
		{
			setRandomAlley();
		}
		else
		{
			groundObjRenderer.material.mainTexture = groundTextureArray[selectedGround];
			maskObjRenderer.material.mainTexture = maskTextureArray[selectedMask];
		}
		musicAudioSource = GameObject.Find("music").GetComponent<AudioSource>();
		thisAudioSource = GetComponent<AudioSource>();
		ballRollingAudioSource = GameObject.Find("ballRollingSoundObj").GetComponent<AudioSource>();
		uiAudioSource = GameObject.Find("uiSounds").GetComponent<AudioSource>();
		buttonClickSound = (AudioClip)Resources.Load("Sounds/buttonClick");
		strikeSounds = new AudioClip[3];
		strikeSounds[0] = (AudioClip)Resources.Load("Sounds/strike1");
		strikeSounds[1] = (AudioClip)Resources.Load("Sounds/strike2");
		strikeSounds[2] = (AudioClip)Resources.Load("Sounds/strike3");
		strikeCheersSounds = new AudioClip[3];
		strikeCheersSounds[0] = (AudioClip)Resources.Load("Sounds/strikeCheers1");
		strikeCheersSounds[1] = (AudioClip)Resources.Load("Sounds/strikeCheers2");
		strikeCheersSounds[2] = (AudioClip)Resources.Load("Sounds/strikeCheers3");
		spareCheersSounds = new AudioClip[1];
		spareCheersSounds[0] = (AudioClip)Resources.Load("Sounds/spareCheers1");
		gutterballSounds = new AudioClip[1];
		gutterballSounds[0] = (AudioClip)Resources.Load("Sounds/gutterball1");
		onePinFallSound = (AudioClip)Resources.Load("Sounds/onePinFall1");
		ballRollingSound = (AudioClip)Resources.Load("Sounds/ballRolling");
		gameCompleteSound = (AudioClip)Resources.Load("Sounds/bowling3-music3-outro-sounds");
		gameCompleteMusic = (AudioClip)Resources.Load("Musics/bowling3-music3-outro");
		swooshSound1 = (AudioClip)Resources.Load("Sounds/swoosh1");
		((Slider)GameObject.Find("Canvas/Settings/MusicSlider").GetComponent(typeof(Slider))).value = musicVol;
		setMenuMusicVol(1f);
		if (!showAds && AdmobAd.Instance().IsAdEnabled())
		{
			showAds = true;
		}
		if (showAds)
		{
			AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Universal_SmartBanner, AdmobAd.AdLayout.Bottom_Centered);
		}
		screensNameArray = new Hashtable();
		screensNameArray.Add("MainMenu", 0);
		screensNameArray.Add("ModeSelect", 1);
		screensNameArray.Add("EnterName", 2);
		screensNameArray.Add("About", 3);
		screensNameArray.Add("BallSelect", 4);
		screensNameArray.Add("Stats", 5);
		screensNameArray.Add("InGame", 6);
		screensNameArray.Add("Pause", 7);
		screensNameArray.Add("GameOver", 8);
		screensNameArray.Add("MessageBox", 9);
		screensNameArray.Add("Help", 10);
		screensNameArray.Add("Settings", 11);
		screensNameArray.Add("HighScores", 12);
		screensNameArray.Add("ChangeAlley", 13);
		screensObjArray = new GameObject[14];
		screensObjArray[0] = GameObject.Find("Canvas/MainMenu");
		screensObjArray[1] = GameObject.Find("Canvas/ModeSelect");
		screensObjArray[2] = GameObject.Find("Canvas/EnterName");
		screensObjArray[3] = GameObject.Find("Canvas/About");
		screensObjArray[4] = GameObject.Find("Canvas/BallSelect");
		screensObjArray[5] = GameObject.Find("Canvas/Stats");
		screensObjArray[6] = GameObject.Find("Canvas/InGame");
		screensObjArray[7] = GameObject.Find("Canvas/Pause");
		screensObjArray[8] = GameObject.Find("Canvas/GameOver");
		screensObjArray[9] = GameObject.Find("Canvas/MessageBox");
		screensObjArray[10] = GameObject.Find("Canvas/Help");
		screensObjArray[11] = GameObject.Find("Canvas/Settings");
		screensObjArray[12] = GameObject.Find("Canvas/HighScores");
		screensObjArray[13] = GameObject.Find("Canvas/ChangeAlley");
		for (i = 1; i < Extensions.get_length((System.Array)screensObjArray); i++)
		{
			screensObjArray[i].SetActive(false);
		}
		askToRate();
	}

	public virtual void Update()
	{
		dtTimeAtCurrentFrame = Time.realtimeSinceStartup;
		deltaTimeCustom = dtTimeAtCurrentFrame - dtTimeAtLastFrame;
		dtTimeAtLastFrame = dtTimeAtCurrentFrame;
		if (!(Time.timeSinceLevelLoad <= 0.5f))
		{
			if (curScreen != "InGame")
			{
				gameNamePos = Mathf.SmoothDamp(gameNamePos, gameNameTargetPos, ref gameNameVel, 0.15f, float.PositiveInfinity, deltaTimeCustom);
			}
			btnAnimCompleteCheckVal = ((btnAnimTarget != 1f) ? 0.003f : 0.05f);
			if (!(Mathf.Abs(btnAnimValue - btnAnimTarget) < btnAnimCompleteCheckVal))
			{
				bAnimateGui = true;
				btnAnimValue = Mathf.SmoothDamp(btnAnimValue, btnAnimTarget, ref btnAnimVel, 0.15f, float.PositiveInfinity, deltaTimeCustom);
			}
			else if (!(Mathf.Abs(btnAnimValue - btnAnimTarget) <= 0f))
			{
				bAnimateGui = false;
				btnAnimValue = btnAnimTarget;
				if (whatToDoAfterMenuAnim != string.Empty)
				{
					Invoke(whatToDoAfterMenuAnim, 0f);
				}
				if (screenToGoAfterMenuAnim != "null")
				{
					screensObjArray[RuntimeServices.UnboxInt32(screensNameArray[curScreen])].SetActive(false);
					btnAnimTarget = 0f;
					curScreen = screenToGoAfterMenuAnim;
					screensObjArray[RuntimeServices.UnboxInt32(screensNameArray[curScreen])].SetActive(true);
				}
				whatToDoAfterMenuAnim = string.Empty;
				screenToGoAfterMenuAnim = "null";
			}
		}
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			backButtonFunctions();
		}
		if (ballSelectionActive)
		{
			ballSelectionUpdate();
		}
		if (curScreen == "ChangeAlley")
		{
			changeAlleyUpdate();
		}
		if (scorecardActive)
		{
			scorecardAnimValue = Mathf.SmoothDamp(scorecardAnimValue, scorecardAnimTarget, ref scorecardAnimVel, 0.2f);
			float y = scorecardTargetPosY - scorecardAnimValue * scorecardTargetPosY;
			Vector2 anchoredPosition = scorecardParentRectTransform.anchoredPosition;
			float num = (anchoredPosition.y = y);
			Vector2 vector = (scorecardParentRectTransform.anchoredPosition = anchoredPosition);
			float z = 360f - (1f - scorecardAnimValue) * 180f;
			Vector3 eulerAngles = scorecardArrowTransform.eulerAngles;
			float num2 = (eulerAngles.z = z);
			Vector3 vector3 = (scorecardArrowTransform.eulerAngles = eulerAngles);
			if (!(scorecardAnimValue <= 0.998f))
			{
				scorecardActive = false;
				scorecardObj.SetActive(false);
				if (gameComplete)
				{
					gameCompleteEvent();
				}
			}
			if (Input.GetMouseButtonDown(0) && !ballReachedEnd && !(scorecardAnimValue >= 0.02f) && !(Input.mousePosition.y >= (float)Screen.height * 0.6f))
			{
				hideScorecard();
			}
		}
		if (playerCount != 1)
		{
			curTurnAnimValue = Mathf.SmoothDamp(curTurnAnimValue, curTurnAnimTarget, ref curTurnAnimVel, 0.15f);
			float x = curTurnDisplayTargetPosX - curTurnAnimValue * curTurnDisplayTargetPosX;
			Vector2 anchoredPosition2 = curTurnDisplayRectTransform.anchoredPosition;
			float num3 = (anchoredPosition2.x = x);
			Vector2 vector5 = (curTurnDisplayRectTransform.anchoredPosition = anchoredPosition2);
		}
		if (curScreen == "Help")
		{
			if (Input.GetMouseButtonUp(0))
			{
				backButtonFunctions();
			}
		}
		else if (curScreen == "InGame" && !gamePaused && !gameComplete && !aiPlaying && !ballSelectionActive)
		{
			if (Input.GetMouseButtonDown(0))
			{
				if ((Input.mousePosition.x > (float)pauseBtnSize || !(Input.mousePosition.y <= (float)pauseBtnSize)) && !(Input.mousePosition.y >= (float)TAP_RECT_HEIGHT))
				{
					if (!(Time.timeSinceLevelLoad - tapStartTime >= 0.3f) && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out rayHit, 100f) && rayHit.collider.name == "ball")
					{
						switchScreen("BallSelect");
						doThisAfterAnim("showBallSelection");
					}
					prevX = Input.mousePosition.x;
					tapStarted = true;
					tapStartPos = Input.mousePosition;
					tapStartTime = Time.timeSinceLevelLoad;
				}
				if (!spinAfterThrow)
				{
					spinTouchStartX = (spinTouchMinX = (spinTouchMaxX = Input.mousePosition.x));
				}
			}
			if (!shotStarted && tapStarted && !spinAfterThrow && Input.GetMouseButton(0))
			{
				touchTrailObjTransform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 5f));
				if (!(Input.mousePosition.x >= spinTouchMinX))
				{
					spinTouchMinX = Input.mousePosition.x;
				}
				if (!(Input.mousePosition.x <= spinTouchMaxX))
				{
					spinTouchMaxX = Input.mousePosition.x;
				}
			}
			if (Input.GetMouseButtonUp(0))
			{
				if (tapStarted && !(Input.mousePosition.y <= (float)TAP_RECT_HEIGHT))
				{
					tapEndPos = Input.mousePosition;
					tapEndTime = Time.timeSinceLevelLoad;
					if (!spinAfterThrow)
					{
						spinTouchEndX = Input.mousePosition.x;
						if (!(spinTouchMinX >= spinTouchStartX) && !(spinTouchMinX >= spinTouchEndX))
						{
							spinValue = (spinTouchEndX - spinTouchMinX) / (float)screenWidth * 20f;
							tapEndPos.x = spinTouchMinX;
						}
						else if (!(spinTouchMaxX <= spinTouchStartX) && !(spinTouchMaxX <= spinTouchEndX))
						{
							spinValue = (spinTouchEndX - spinTouchMaxX) / (float)screenWidth * 20f;
							tapEndPos.x = spinTouchMaxX;
						}
						else if (spinTouchMinX == spinTouchStartX)
						{
							spinValue = 0f;
						}
						else if (spinTouchMaxX == spinTouchStartX)
						{
							spinValue = 0f;
						}
					}
					throwTheBall();
				}
				tapStarted = false;
			}
			if (!shotStarted && tapStarted)
			{
				if (!(Input.mousePosition.y >= (float)TAP_RECT_HEIGHT) && Input.GetMouseButton(0))
				{
					curX = Input.mousePosition.x;
					if (curX > prevX || !(curX >= prevX))
					{
						float x2 = thisTransform.position.x + Mathf.Clamp(curX - prevX, -50f, 50f) * 500f / (float)screenWidth * Time.deltaTime;
						Vector3 position = thisTransform.position;
						float num4 = (position.x = x2);
						Vector3 vector7 = (thisTransform.position = position);
						if (!(thisTransform.position.x >= ballOffsetLimit) && !(thisTransform.position.x <= 0f - ballOffsetLimit))
						{
							innerMeshTransform.Rotate(0f, 0f, (0f - Mathf.Clamp(curX - prevX, -50f, 50f) * 25000f / (float)screenWidth) * Time.deltaTime, Space.World);
						}
						prevX = curX;
					}
					if (!(thisTransform.position.x <= ballOffsetLimit))
					{
						float x3 = ballOffsetLimit;
						Vector3 position2 = thisTransform.position;
						float num5 = (position2.x = x3);
						Vector3 vector9 = (thisTransform.position = position2);
					}
					else if (!(thisTransform.position.x >= 0f - ballOffsetLimit))
					{
						float x4 = 0f - ballOffsetLimit;
						Vector3 position3 = thisTransform.position;
						float num6 = (position3.x = x4);
						Vector3 vector11 = (thisTransform.position = position3);
					}
				}
				if (spinAfterThrow && !(Input.mousePosition.y - tapStartPos.y <= (float)TAP_RECT_HEIGHT))
				{
					tapEndPos = Input.mousePosition;
					tapEndTime = Time.timeSinceLevelLoad;
					throwTheBall();
				}
			}
			if (shotStarted)
			{
				if (spinAfterThrow)
				{
					if (Input.GetMouseButtonDown(0))
					{
						prevX = Input.mousePosition.x;
					}
					if (Input.GetMouseButton(0))
					{
						curX = Input.mousePosition.x;
						if (curX > prevX || !(curX >= prevX))
						{
							float x5 = thisRigidbody.velocity.x + Mathf.Clamp(curX - prevX, -50f, 50f) * 800f / (float)screenWidth * Time.deltaTime;
							Vector3 velocity = thisRigidbody.velocity;
							float num7 = (velocity.x = x5);
							Vector3 vector13 = (thisRigidbody.velocity = velocity);
							prevX = curX;
						}
					}
				}
				else
				{
					float x6 = thisRigidbody.velocity.x + spinValue * Time.deltaTime;
					Vector3 velocity2 = thisRigidbody.velocity;
					float num8 = (velocity2.x = x6);
					Vector3 vector15 = (thisRigidbody.velocity = velocity2);
				}
			}
		}
		if (!(wiperShadowPosTargetTransform.position.y >= 9.65f))
		{
			float z2 = wiperShadowPosTargetTransform.position.z - 1f;
			Vector3 position4 = wiperShadowObjTransform.position;
			float num9 = (position4.z = z2);
			Vector3 vector17 = (wiperShadowObjTransform.position = position4);
			float y2 = 4f + (wiperShadowPosTargetTransform.position.y - 1.8f) / 2f;
			Vector3 localScale = wiperShadowObjTransform.localScale;
			float num10 = (localScale.y = y2);
			Vector3 vector19 = (wiperShadowObjTransform.localScale = localScale);
			float a = 1f - Mathf.Clamp01((wiperShadowPosTargetTransform.position.y - 1.8f) / 7.9f);
			Color color = wiperShadowObjRenderer.material.color;
			float num11 = (color.a = a);
			Color color2 = (wiperShadowObjRenderer.material.color = color);
		}
		if (!(thisTransform.position.z >= (float)camTargetPosLimitZ))
		{
			camTargetPos.z = thisTransform.position.z - 10f;
		}
		else
		{
			camTargetPos.z = camTargetPosLimitZ - 10;
		}
		if (!ballReachedEnd)
		{
			if (!(thisTransform.position.x <= (float)(-camTargetPosLimitX)) && !(thisTransform.position.x >= (float)camTargetPosLimitX))
			{
				camTargetPos.x = thisTransform.position.x;
			}
			else if (!(thisTransform.position.x >= (float)(-camTargetPosLimitX)))
			{
				camTargetPos.x = -camTargetPosLimitX;
			}
			else
			{
				camTargetPos.x = camTargetPosLimitX;
			}
		}
		else
		{
			camTargetPos.x = 0f;
		}
		float z3 = Mathf.SmoothDamp(camParentObjInGameTransform.position.z, camTargetPos.z, ref camParentPosVelocity.z, 0.5f);
		Vector3 position5 = camParentObjInGameTransform.position;
		float num12 = (position5.z = z3);
		Vector3 vector21 = (camParentObjInGameTransform.position = position5);
		float x7 = Mathf.SmoothDamp(camParentObjInGameTransform.position.x, camTargetPos.x, ref camParentPosVelocity.x, 0.3f);
		Vector3 position6 = camParentObjInGameTransform.position;
		float num13 = (position6.x = x7);
		Vector3 vector23 = (camParentObjInGameTransform.position = position6);
		if (cameraObjTransform.parent == camParentObjMainMenuTransform)
		{
			cameraObjTransform.localPosition = Vector3.SmoothDamp(cameraObjTransform.localPosition, Vector3.zero, ref camPosVelocity, 0.8f);
			if (!(cameraObjTransform.localEulerAngles.x <= 0.0001f))
			{
				float x8 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.x, 1E-05f, ref camRotVelocity.x, 0.4f);
				Vector3 localEulerAngles = cameraObjTransform.localEulerAngles;
				float num14 = (localEulerAngles.x = x8);
				Vector3 vector25 = (cameraObjTransform.localEulerAngles = localEulerAngles);
			}
			if (!(cameraObjTransform.localEulerAngles.y <= 0.0001f))
			{
				float y3 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.y, 1E-05f, ref camRotVelocity.y, 0.4f);
				Vector3 localEulerAngles2 = cameraObjTransform.localEulerAngles;
				float num15 = (localEulerAngles2.y = y3);
				Vector3 vector27 = (cameraObjTransform.localEulerAngles = localEulerAngles2);
			}
			if (!(cameraObjTransform.localEulerAngles.z <= 0.0001f))
			{
				float z4 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.z, 1E-05f, ref camRotVelocity.z, 0.4f);
				Vector3 localEulerAngles3 = cameraObjTransform.localEulerAngles;
				float num16 = (localEulerAngles3.z = z4);
				Vector3 vector29 = (cameraObjTransform.localEulerAngles = localEulerAngles3);
			}
			float num17 = Mathf.Sin(cameraAnimSpeed) * 5.3f;
			float num18 = Mathf.Cos(cameraAnimSpeed) * 5.3f * num17;
			float num19 = Mathf.Sin(cameraAnimSpeed) * 4.3f;
			Vector3 vector31 = new Vector3(9.5f + num17, 0f + num18 * 3f, 0f + num19 * 2f);
			Quaternion rotation = camParentObjMainMenuTransform.rotation;
			Vector3 vector32 = (rotation.eulerAngles = vector31);
			Quaternion quaternion = (camParentObjMainMenuTransform.rotation = rotation);
			float z5 = -48f + num18 * 1.2f + num19;
			Vector3 position7 = camParentObjMainMenuTransform.position;
			float num20 = (position7.z = z5);
			Vector3 vector34 = (camParentObjMainMenuTransform.position = position7);
			float x9 = 0f + num17 * 3.5f + num19;
			Vector3 position8 = camParentObjMainMenuTransform.position;
			float num21 = (position8.x = x9);
			Vector3 vector36 = (camParentObjMainMenuTransform.position = position8);
			float y4 = 9f + num19;
			Vector3 position9 = camParentObjMainMenuTransform.position;
			float num22 = (position9.y = y4);
			Vector3 vector38 = (camParentObjMainMenuTransform.position = position9);
			cameraAnimSpeed += 0.18f * Time.deltaTime;
		}
		else if (cameraObjTransform.parent == camParentObjInGameTransform)
		{
			cameraObjTransform.localPosition = Vector3.SmoothDamp(cameraObjTransform.localPosition, Vector3.zero, ref camPosVelocity, 0.8f);
			if (!(cameraObjTransform.localEulerAngles.x <= 0.0001f))
			{
				float x10 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.x, 1E-05f, ref camRotVelocity.x, 0.4f);
				Vector3 localEulerAngles4 = cameraObjTransform.localEulerAngles;
				float num23 = (localEulerAngles4.x = x10);
				Vector3 vector40 = (cameraObjTransform.localEulerAngles = localEulerAngles4);
			}
			if (!(cameraObjTransform.localEulerAngles.y <= 0.0001f))
			{
				float y5 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.y, 1E-05f, ref camRotVelocity.y, 0.4f);
				Vector3 localEulerAngles5 = cameraObjTransform.localEulerAngles;
				float num24 = (localEulerAngles5.y = y5);
				Vector3 vector42 = (cameraObjTransform.localEulerAngles = localEulerAngles5);
			}
			if (!(cameraObjTransform.localEulerAngles.z <= 0.0001f))
			{
				float z6 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.z, 1E-05f, ref camRotVelocity.z, 0.4f);
				Vector3 localEulerAngles6 = cameraObjTransform.localEulerAngles;
				float num25 = (localEulerAngles6.z = z6);
				Vector3 vector44 = (cameraObjTransform.localEulerAngles = localEulerAngles6);
			}
		}
		else if (cameraObjTransform.parent == camParentObjBallSelectTransform || cameraObjTransform.parent == camParentObjChangeAlleyTransform)
		{
			cameraObjTransform.localPosition = Vector3.SmoothDamp(cameraObjTransform.localPosition, Vector3.zero, ref camPosVelocity, 0.8f);
			if (!(cameraObjTransform.localEulerAngles.x <= 0.0001f))
			{
				float x11 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.x, 1E-05f, ref camRotVelocity.x, 0.4f);
				Vector3 localEulerAngles7 = cameraObjTransform.localEulerAngles;
				float num26 = (localEulerAngles7.x = x11);
				Vector3 vector46 = (cameraObjTransform.localEulerAngles = localEulerAngles7);
			}
			if (!(cameraObjTransform.localEulerAngles.y <= 0.0001f))
			{
				float y6 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.y, 1E-05f, ref camRotVelocity.y, 0.4f);
				Vector3 localEulerAngles8 = cameraObjTransform.localEulerAngles;
				float num27 = (localEulerAngles8.y = y6);
				Vector3 vector48 = (cameraObjTransform.localEulerAngles = localEulerAngles8);
			}
			if (!(cameraObjTransform.localEulerAngles.z <= 0.0001f))
			{
				float z7 = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.z, 1E-05f, ref camRotVelocity.z, 0.4f);
				Vector3 localEulerAngles9 = cameraObjTransform.localEulerAngles;
				float num28 = (localEulerAngles9.z = z7);
				Vector3 vector50 = (cameraObjTransform.localEulerAngles = localEulerAngles9);
			}
		}
		if (Physics.Raycast(thisRigidbody.position, -thisTransform.up, out rayHit, 100f, layerMaskGround))
		{
			ballShadowObjTransform.position = rayHit.point;
		}
		if (shotStarted)
		{
			Camera.main.fieldOfView = 60f + Mathf.Abs(camParentObjInGameTransform.position.z - camTargetPos.z) / 3f;
		}
	}

	public virtual void FixedUpdate()
	{
		specObjTransform.up = new Vector3(0f, 60f, -50f) - thisTransform.position;
		if (!(thisRigidbody.velocity.magnitude <= 0.2f))
		{
			innerMeshTransform.Rotate(thisRigidbody.velocity.z * 1.5f, 0f, (0f - thisRigidbody.velocity.x) * 1.5f, Space.World);
		}
		if (soundEnabled && !(thisRigidbody.velocity.magnitude <= 0.001f))
		{
			ballRollingAudioSource.volume = Mathf.Clamp01(thisRigidbody.velocity.magnitude / 20f);
		}
	}

	public virtual void savePlayersData()
	{
		playerNames[0] = enterNamePlayerTexts[0].text.Trim();
		playerNames[1] = enterNamePlayerTexts[1].text.Trim();
		playerNames[2] = enterNamePlayerTexts[2].text.Trim();
		playerNames[3] = enterNamePlayerTexts[3].text.Trim();
		PlayerPrefs.SetString("playerName0", playerNames[0]);
		PlayerPrefs.SetString("playerName1", playerNames[1]);
		PlayerPrefs.SetString("playerName2", playerNames[2]);
		PlayerPrefs.SetString("playerName3", playerNames[3]);
	}

	public virtual void loadSavedData()
	{
		playerNames[0] = PlayerPrefs.GetString("playerName0", "Player 1");
		playerNames[1] = PlayerPrefs.GetString("playerName1", "Player 2");
		playerNames[2] = PlayerPrefs.GetString("playerName2", "Player 3");
		playerNames[3] = PlayerPrefs.GetString("playerName3", "Player 4");
		soundEnabled = ((PlayerPrefs.GetInt("soundEnabled", 1) != 0) ? true : false);
		musicVol = PlayerPrefs.GetFloat("musicVol", 0.55f);
		spinAfterThrow = ((PlayerPrefs.GetInt("spinAfterThrow", 1) != 0) ? true : false);
		totalSparesVal = PlayerPrefs.GetInt("totalSparesVal", 0);
		totalStrikesVal = PlayerPrefs.GetInt("totalStrikesVal", 0);
		totalThrowsVal = PlayerPrefs.GetInt("totalThrowsVal", 0);
		totalGamesPlayed = PlayerPrefs.GetInt("totalGamesPlayed", 0);
		totalScore = PlayerPrefs.GetInt("totalScore", 0);
		bestScore = PlayerPrefs.GetInt("bestScore", 0);
		averageScore = ((totalScore <= 0) ? "- -" : (string.Empty + totalScore / totalGamesPlayed));
		totalTimePlayed = PlayerPrefs.GetInt("totalTimePlayed", 0);
		totalTimeFormated = formatTime(totalTimePlayed);
		curSelectedBall[0] = PlayerPrefs.GetInt("curSelectedBall0", 0);
		curSelectedBall[1] = PlayerPrefs.GetInt("curSelectedBall1", UnityEngine.Random.Range(0, 8));
		curSelectedBall[2] = PlayerPrefs.GetInt("curSelectedBall2", UnityEngine.Random.Range(0, 8));
		curSelectedBall[3] = PlayerPrefs.GetInt("curSelectedBall3", UnityEngine.Random.Range(0, 8));
		ballSelectionGroup[0] = PlayerPrefs.GetInt("ballSelectionGroup0", 0);
		ballSelectionGroup[1] = PlayerPrefs.GetInt("ballSelectionGroup1", 0);
		ballSelectionGroup[2] = PlayerPrefs.GetInt("ballSelectionGroup2", 0);
		ballSelectionGroup[3] = PlayerPrefs.GetInt("ballSelectionGroup3", 0);
		randomBallEnabled[0] = PlayerPrefs.GetInt("randomBallEnabled0", 1);
		randomBallEnabled[1] = PlayerPrefs.GetInt("randomBallEnabled1", 1);
		randomBallEnabled[2] = PlayerPrefs.GetInt("randomBallEnabled2", 1);
		randomBallEnabled[3] = PlayerPrefs.GetInt("randomBallEnabled3", 1);
		randomAlleyEnabled = ((PlayerPrefs.GetInt("randomAlleyEnabled", 1) != 0) ? true : false);
		selectedGround = PlayerPrefs.GetInt("selectedGround", 0);
		selectedMask = PlayerPrefs.GetInt("selectedMask", 0);
		for (i = 0; i < 5; i++)
		{
			highscoresNamesArray[i] = PlayerPrefs.GetString("highscoresName" + i, "Player");
			highscoresArray[i] = PlayerPrefs.GetInt("highscoresVal" + i, 0);
		}
	}

	public virtual void backButtonFunctions()
	{
		switch (curScreen)
		{
		case "MainMenu":
			messageBoxCancelYes("ARE YOU SURE YOU WANT TO CLOSE THE GAME?", string.Empty, "callbackCloseGame", new string[2] { "CANCEL", "YES" });
			break;
		case "ModeSelect":
			switchScreen("MainMenu");
			gameNameIn();
			break;
		case "About":
			switchScreen("MainMenu");
			break;
		case "Stats":
			if (!gameComplete)
			{
				switchScreen("MainMenu");
				gameNameIn();
			}
			else
			{
				switchScreen("GameOver");
			}
			break;
		case "EnterName":
			if (EventSystem.current.currentSelectedGameObject == null || (EventSystem.current.currentSelectedGameObject.name != "NamePlayer1" && EventSystem.current.currentSelectedGameObject.name != "NamePlayer2" && EventSystem.current.currentSelectedGameObject.name != "NamePlayer3" && EventSystem.current.currentSelectedGameObject.name != "NamePlayer4"))
			{
				if (gameMode == GAME_MODES.VS_CPU || playerCount == 1)
				{
					switchScreen("MainMenu");
					gameNameIn();
				}
				else
				{
					switchScreen("ModeSelect");
				}
			}
			break;
		case "Settings":
			switchToPrevScreen();
			saveSettings();
			if (!gamePaused)
			{
				gameNameIn();
			}
			GameObject.Find("Canvas/Settings/SpinTooltip1").GetComponent<tooltipScript>().hideTooltip();
			GameObject.Find("Canvas/Settings/SpinTooltip2").GetComponent<tooltipScript>().hideTooltip();
			break;
		case "InGame":
			pauseGameFunction();
			break;
		case "Pause":
			switchScreen("InGame");
			doThisAfterAnim("resumeGameFunction");
			break;
		case "MessageBox":
			messageBoxOnCancel();
			break;
		case "Help":
			showHelpScreen = false;
			switchScreen("InGame");
			break;
		case "HighScores":
			switchScreen("MainMenu");
			break;
		}
	}

	public virtual void startGame()
	{
		if (curScreen == "EnterName")
		{
			savePlayersData();
			if (playerNames[0].Trim() == string.Empty || playerNames[1].Trim() == string.Empty || playerNames[2].Trim() == string.Empty || playerNames[3].Trim() == string.Empty)
			{
				messageBoxOk("PLEASE ENTER THE PLAYER NAMES.", string.Empty);
				return;
			}
			for (i = 0; i < 4; i++)
			{
				scorecardNamesTexts[i].text = playerNames[i];
				if (gameMode == GAME_MODES.VS_CPU)
				{
					scorecardNamesTexts[1].text = "CPU";
				}
				if (i < playerCount)
				{
					scorecardNamesBtnsRectTransform[i].gameObject.SetActive(true);
					int num = 600 / playerCount;
					Vector2 sizeDelta = scorecardNamesBtnsRectTransform[i].sizeDelta;
					float num2 = (sizeDelta.x = num);
					Vector2 vector = (scorecardNamesBtnsRectTransform[i].sizeDelta = sizeDelta);
					int num3 = i * (600 / playerCount);
					Vector2 anchoredPosition = scorecardNamesBtnsRectTransform[i].anchoredPosition;
					float num4 = (anchoredPosition.x = num3);
					Vector2 vector3 = (scorecardNamesBtnsRectTransform[i].anchoredPosition = anchoredPosition);
				}
				else
				{
					scorecardNamesBtnsRectTransform[i].gameObject.SetActive(false);
				}
			}
		}
		CancelInvoke("resetBall");
		CancelInvoke("moveRemainingPinsDownInvoke");
		CancelInvoke("moveRemainingPinsUpInvoke");
		CancelInvoke("moveAllPinsDownInvoke");
		CancelInvoke("movePinSetterDownInvoke");
		CancelInvoke("movePinSetterUpInvoke");
		if (gameComplete)
		{
			musicAudioSource.Stop();
			musicPlayer.playNextTrack = true;
		}
		setMenuMusicVol(0.6f);
		totalFallenPins = 0;
		tapStarted = false;
		aiPlaying = false;
		gamePaused = false;
		gameComplete = false;
		shotStarted = false;
		hitStarted = false;
		ballReachedEnd = false;
		enteredGutterballTrigger = false;
		throwNumber = new int[4];
		throwNumForString = new int[4];
		curShot = 0;
		curFrame = 0;
		nextFrameToCalculate = new int[4];
		nextFrameToCalculateShotNum = new int[4];
		lastTurkeyHappened = new int[4];
		currentTurn = 0;
		passNPlayWinner = 0;
		scorecardActive = false;
		scorecardAnimValue = 1f;
		scorecardAnimTarget = scorecardAnimValue;
		scorecardObj.SetActive(false);
		float y = scorecardTargetPosY - scorecardAnimValue * scorecardTargetPosY;
		Vector2 anchoredPosition2 = scorecardParentRectTransform.anchoredPosition;
		float num5 = (anchoredPosition2.y = y);
		Vector2 vector5 = (scorecardParentRectTransform.anchoredPosition = anchoredPosition2);
		float z = 360f - (1f - scorecardAnimValue) * 180f;
		Vector3 eulerAngles = scorecardArrowTransform.eulerAngles;
		float num6 = (eulerAngles.z = z);
		Vector3 vector7 = (scorecardArrowTransform.eulerAngles = eulerAngles);
		thisRigidbody.velocity = Vector3.zero;
		thisTransform.position = ballStartPos;
		setBallForPlayer();
		innerMeshTransform.transform.localEulerAngles = new Vector3(0f, 296f, 0f);
		ballGutterShadowObj.SetActive(false);
		termDisplayObj.SetActive(false);
		resetScores();
		resetPins();
		cameraObjTransform.parent = camParentObjInGameTransform;
		float a = 0f;
		Color color = wiperShadowObjRenderer.material.color;
		float num7 = (color.a = a);
		Color color2 = (wiperShadowObjRenderer.material.color = color);
		hideBottomBlinkingText();
		playerNameString = playerNames[0];
		if (playerCount != 1)
		{
			showCurrentTurnDisplay();
		}
		if (showAds)
		{
			AdmobAd.Instance().DestroyBannerAd();
		}
		if (gameMode == GAME_MODES.VS_CPU)
		{
			curSelectedBall[1] = UnityEngine.Random.Range(0, 8);
		}
		else
		{
			curSelectedBall[1] = PlayerPrefs.GetInt("curSelectedBall1", UnityEngine.Random.Range(0, 8));
		}
		if (showHelpScreen)
		{
			switchScreen("Help");
		}
		else
		{
			switchScreen("InGame");
		}
	}

	public virtual void setGameMode(int val)
	{
		gameMode = (GAME_MODES)val;
	}

	public virtual void setPlayerCount(int val)
	{
		playerCount = val;
		for (i = 0; i < 4; i++)
		{
			if (playerNames[i].Trim() == string.Empty)
			{
				playerNames[i] = "Player " + (i + 1);
				enterNamePlayerTexts[i].text = playerNames[i];
			}
			enterNamePlayerTexts[i].gameObject.SetActive(false);
		}
		if (gameMode == GAME_MODES.VS_CPU)
		{
			enterNamePlayerTexts[0].gameObject.SetActive(true);
			return;
		}
		for (i = 0; i < playerCount; i++)
		{
			enterNamePlayerTexts[i].gameObject.SetActive(true);
		}
	}

	public virtual void onSoundEnabledToggle(bool val)
	{
		soundEnabled = val;
	}

	public virtual void onMusicSliderValueChange(float val)
	{
		musicVol = val;
		if (gamePaused)
		{
			setMenuMusicVol(0.6f);
		}
		else
		{
			setMenuMusicVol(1f);
		}
	}

	public virtual void setMenuMusicVol(float val)
	{
		musicAudioSource.volume = musicVol * val;
		if (!(musicVol <= 0f) && !musicAudioSource.isPlaying)
		{
			musicPlayer.playNextTrack = true;
		}
	}

	public virtual void setSpinToggleOption(bool val)
	{
		spinAfterThrow = val;
		spinToggleComponent1.isOn = spinAfterThrow;
		spinToggleComponent2.isOn = !spinAfterThrow;
	}

	public virtual void saveSettings()
	{
		PlayerPrefs.SetInt("soundEnabled", soundEnabled ? 1 : 0);
		PlayerPrefs.SetFloat("musicVol", musicVol);
		PlayerPrefs.SetInt("spinAfterThrow", spinAfterThrow ? 1 : 0);
	}

	public virtual void saveTotalTime()
	{
		totalTimePlayed = (int)((float)totalTimePlayed + Mathf.Floor(Time.timeSinceLevelLoad - (float)timeAlreadySaved));
		timeAlreadySaved = (int)Time.timeSinceLevelLoad;
		PlayerPrefs.SetInt("totalTimePlayed", totalTimePlayed);
		totalTimeFormated = formatTime(totalTimePlayed);
	}

	public virtual void onClickScorecardArrow()
	{
		if (!scorecardActive)
		{
			showScorecard();
			scorecardShowingFromArrow = true;
		}
	}

	public virtual void showScorecard()
	{
		scorecardObj.SetActive(true);
		scorecardActive = true;
		scorecardAnimTarget = 0f;
		scorecardCurrentPlayer = currentTurn;
		setScoreTextsOnScorecard();
	}

	public virtual void hideScorecard()
	{
		scorecardAnimTarget = 1f;
		if (!scorecardShowingFromArrow)
		{
			onScorecardHide();
		}
		scorecardShowingFromArrow = false;
		CancelInvoke("scorecardHideInvoke");
	}

	public virtual void scorecardHideInvoke()
	{
		hideScorecard();
	}

	public virtual void setScoreTextsOnScorecard()
	{
		for (i = 0; i < 21; i++)
		{
			scorecardScoreTexts[i].text = string.Empty;
			if (eachShotScoreString[scorecardCurrentPlayer][i] != string.Empty)
			{
				scorecardScoreTexts[i].text = eachShotScoreString[scorecardCurrentPlayer][i].ToString();
			}
			if (i < 10)
			{
				scorecardTotalTexts[i].text = string.Empty;
				if (runningTotalScoreArray[scorecardCurrentPlayer][i] != -1)
				{
					scorecardTotalTexts[i].text = runningTotalScoreArray[scorecardCurrentPlayer][i].ToString();
				}
			}
		}
		for (i = 0; i < playerCount; i++)
		{
			((Button)scorecardNamesBtnsRectTransform[i].gameObject.GetComponent(typeof(Button))).interactable = true;
		}
		((Button)scorecardNamesBtnsRectTransform[scorecardCurrentPlayer].gameObject.GetComponent(typeof(Button))).interactable = false;
	}

	public virtual void scorecardNamesBtnsOnClick(int val)
	{
		scorecardCurrentPlayer = val;
		setScoreTextsOnScorecard();
		if (playerCount > 1)
		{
			playButtonClickSound();
		}
	}

	public virtual void onScorecardHide()
	{
		if (curShot == 0)
		{
			playerNameString = playerNames[currentTurn];
			if (gameMode == GAME_MODES.VS_CPU)
			{
				if (currentTurn == 1)
				{
					StartCoroutine_Auto(aiStart());
				}
				else
				{
					aiPlaying = false;
				}
			}
		}
		else if (aiPlaying)
		{
			StartCoroutine_Auto(aiStart());
		}
		if (playerCount != 1)
		{
			showCurrentTurnDisplay();
		}
	}

	public virtual void showBottomBlinkingText(string val)
	{
		bottomBlinkingTextObj.SetActive(true);
		bottomBlinkingTextText.text = val;
	}

	public virtual void hideBottomBlinkingText()
	{
		bottomBlinkingTextObj.SetActive(false);
	}

	public virtual void showCurrentTurnDisplay()
	{
		curTurnDisplayText.text = playerNameString;
		curTurnAnimTarget = 0f;
	}

	public virtual void hideCurrentTurnDisplay()
	{
		curTurnAnimTarget = 1f;
	}

	public virtual void throwTheBall()
	{
		if (shotStarted || pinsUpDownAnimValue != 0f)
		{
			return;
		}
		shootForce = tapEndPos.y - tapStartPos.y;
		if (shootForce >= (float)forceCancel)
		{
			strikeSoundPlayed = false;
			tapStarted = false;
			shotStarted = true;
			hitStarted = false;
			ballReachedEnd = false;
			enteredGutterballTrigger = false;
			totalThrowsVal++;
			PlayerPrefs.SetInt("totalThrowsVal", totalThrowsVal);
			shootForce /= TAP_RECT_HEIGHT;
			shootForce = (float)forceCancel + shootForce * (float)SHOOT_FORCE;
			tapEndDuration = tapEndTime - tapStartTime;
			if (!(tapEndDuration <= 1f))
			{
				tapEndDuration = 1f;
			}
			tapEndDuration = Mathf.Abs(tapEndDuration - 1f) * UnityEngine.Random.Range(0.5f, 1f);
			shootForce *= tapEndDuration;
			if (!(shootForce >= (float)minForce))
			{
				shootForce = minForce;
			}
			if (!(shootForce <= (float)maxForce))
			{
				shootForce = maxForce;
			}
			shootAngle = tapEndPos.x - tapStartPos.x;
			shootAngle /= screenWidth;
			thisRigidbody.velocity = new Vector3(shootAngle * (float)MAX_SHOOT_ANGLE, 0f, shootForce);
			if (soundEnabled)
			{
				ballRollingAudioSource.volume = 1f;
			}
			else
			{
				ballRollingAudioSource.volume = 0f;
			}
			ballRollingAudioSource.Play();
		}
	}

	public virtual void resetBall()
	{
		if (playerNames[0] == "Eivaa")
		{
			totalFallenPins = 10;
		}
		ballRollingAudioSource.Stop();
		if (curShot == 0)
		{
			if (totalFallenPins == 10)
			{
				eachShotScoreArray[currentTurn][throwNumber[currentTurn]] = 10;
				throwNumber[currentTurn]++;
				eachShotScoreString[currentTurn][throwNumForString[currentTurn]] = "X";
				throwNumForString[currentTurn]++;
				if (curFrame < 9)
				{
					eachShotScoreString[currentTurn][throwNumForString[currentTurn]] = "-";
					throwNumForString[currentTurn]++;
				}
				if (strikeSpareArray[currentTurn][curFrame] == -1)
				{
					strikeSpareArray[currentTurn][curFrame] = 1;
				}
				resetPins();
				if (playerCount == 1)
				{
					totalStrikesVal++;
					PlayerPrefs.SetInt("totalStrikesVal", totalStrikesVal);
					float num = totalStrikesVal;
				}
			}
			else
			{
				for (i = 0; i < 10; i++)
				{
					if (fallenArray[i] == 1)
					{
						pinsArray[i].SetActive(false);
					}
				}
				eachShotScoreArray[currentTurn][throwNumber[currentTurn]] = totalFallenPins;
				eachShotScoreString[currentTurn][throwNumForString[currentTurn]] = totalFallenPins + string.Empty;
				throwNumber[currentTurn]++;
				throwNumForString[currentTurn]++;
				calculateFrameScores();
				if (nextFrameToCalculate[currentTurn] <= 9)
				{
					curShot = 1;
				}
				else
				{
					resetPins();
				}
			}
		}
		else
		{
			eachShotScoreArray[currentTurn][throwNumber[currentTurn]] = totalFallenPins - eachShotScoreArray[currentTurn][throwNumber[currentTurn] - 1];
			if (totalFallenPins == 10)
			{
				eachShotScoreString[currentTurn][throwNumForString[currentTurn]] = "/";
				if (strikeSpareArray[currentTurn][curFrame] == -1)
				{
					strikeSpareArray[currentTurn][curFrame] = 2;
				}
				if (playerCount == 1)
				{
					totalSparesVal++;
					PlayerPrefs.SetInt("totalSparesVal", totalSparesVal);
					float num2 = totalSparesVal;
				}
			}
			else
			{
				eachShotScoreString[currentTurn][throwNumForString[currentTurn]] = eachShotScoreArray[currentTurn][throwNumber[currentTurn]] + string.Empty;
				if (strikeSpareArray[currentTurn][curFrame] == -1)
				{
					strikeSpareArray[currentTurn][curFrame] = 0;
				}
			}
			throwNumber[currentTurn]++;
			throwNumForString[currentTurn]++;
			resetPins();
		}
		tapStarted = false;
		shotStarted = false;
		hitStarted = false;
		ballReachedEnd = false;
		thisRigidbody.velocity = Vector3.zero;
		thisTransform.position = ballStartPos;
		ballGutterShadowObj.SetActive(false);
		switchTurn();
		if (aiPlaying)
		{
			hideScorecard();
		}
		else if (gameMode == GAME_MODES.VS_CPU && !aiPlaying)
		{
			Invoke("scorecardHideInvoke", 3f);
		}
		setBallForPlayer();
	}

	public virtual void resetPins()
	{
		calculateFrameScores();
		if (strikeSpareArray[currentTurn][curFrame] == 0)
		{
			calculateFrameScores();
		}
		totalFallenPins = 0;
		fallenArray = new int[10];
		curShot = 0;
		for (i = 0; i < 10; i++)
		{
			pinsArray[i].SetActive(true);
			pinsRigidbodyArray[i].velocity = Vector3.zero;
			pinsRigidbodyArray[i].angularVelocity = Vector3.zero;
			pinsArray[i].transform.rotation = Quaternion.identity;
			pinsArray[i].transform.position = pinPosArray[i];
			uiPinsDisplayObjArray[i].SetActive(true);
			pinsRigidbodyArray[i].isKinematic = true;
			int num = 7;
			Vector3 position = pinsArray[i].transform.position;
			float num2 = (position.y = num);
			Vector3 vector = (pinsArray[i].transform.position = position);
		}
		int num3 = 14;
		Vector3 position2 = pinSetterObjTransform.position;
		float num4 = (position2.y = num3);
		Vector3 vector3 = (pinSetterObjTransform.position = position2);
		pinsUpDownAnimValue = 1f;
		CancelInvoke("moveAllPinsDownInvoke");
		InvokeRepeating("moveAllPinsDownInvoke", 1f, 0.006f);
	}

	public virtual void resetScores()
	{
		for (i = 0; i < 4; i++)
		{
			for (j = 0; j < 21; j++)
			{
				eachShotScoreArray[i][j] = -1;
				eachShotScoreString[i][j] = string.Empty;
				if (j < 10)
				{
					runningTotalScoreArray[i][j] = -1;
					strikeSpareArray[i][j] = -1;
				}
			}
		}
	}

	public virtual void saveHighScore(string name, int score)
	{
		int num = default(int);
		string text = null;
		int num2 = default(int);
		string text2 = null;
		num = score;
		text = name;
		for (i = 0; i < 5; i++)
		{
			if (PlayerPrefs.HasKey("highscoresVal" + i))
			{
				if (PlayerPrefs.GetInt("highscoresVal" + i) <= num)
				{
					num2 = PlayerPrefs.GetInt("highscoresVal" + i);
					text2 = PlayerPrefs.GetString("highscoresName" + i);
					PlayerPrefs.SetInt("highscoresVal" + i, num);
					PlayerPrefs.SetString("highscoresName" + i, text);
					num = num2;
					text = text2;
				}
			}
			else if (num > 0)
			{
				PlayerPrefs.SetInt("highscoresVal" + i, num);
				PlayerPrefs.SetString("highscoresName" + i, text);
				num = 0;
				text = string.Empty;
			}
		}
		for (i = 0; i < 5; i++)
		{
			highscoresNamesArray[i] = PlayerPrefs.GetString("highscoresName" + i, "Player");
			highscoresArray[i] = PlayerPrefs.GetInt("highscoresVal" + i, 0);
		}
		setHighScoresText();
	}

	public virtual void setHighScoresText()
	{
		string text = highscoresNamesArray[0] + " :  " + ((highscoresArray[0] <= 0) ? "--" : ((object)highscoresArray[0])) + "\n" + highscoresNamesArray[1] + " :  " + ((highscoresArray[1] <= 0) ? "--" : ((object)highscoresArray[1])) + "\n" + highscoresNamesArray[2] + " :  " + ((highscoresArray[2] <= 0) ? "--" : ((object)highscoresArray[2])) + "\n" + highscoresNamesArray[3] + " :  " + ((highscoresArray[3] <= 0) ? "--" : ((object)highscoresArray[3])) + "\n" + highscoresNamesArray[4] + " :  " + ((highscoresArray[4] <= 0) ? "--" : ((object)highscoresArray[4]));
		highScoreText.text = text;
	}

	public virtual void switchTurn()
	{
		if (curShot != 0)
		{
			return;
		}
		if (curFrame < 9)
		{
			currentTurn++;
		}
		else if (nextFrameToCalculate[currentTurn] > 9)
		{
			currentTurn++;
		}
		if (currentTurn == playerCount)
		{
			currentTurn = 0;
			if (curFrame < 9)
			{
				curFrame++;
			}
		}
	}

	public virtual void calculateFrameScores()
	{
		if (nextFrameToCalculate[currentTurn] > 9)
		{
			return;
		}
		if (strikeSpareArray[currentTurn][nextFrameToCalculate[currentTurn]] == 1)
		{
			if (throwNumber[currentTurn] > nextFrameToCalculateShotNum[currentTurn] + 2)
			{
				runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] = 10 + eachShotScoreArray[currentTurn][nextFrameToCalculateShotNum[currentTurn] + 1] + eachShotScoreArray[currentTurn][nextFrameToCalculateShotNum[currentTurn] + 2];
				if (nextFrameToCalculate[currentTurn] > 0)
				{
					runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] = runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] + runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn] - 1];
				}
				nextFrameToCalculate[currentTurn]++;
				nextFrameToCalculateShotNum[currentTurn] = throwNumber[currentTurn] - 2;
			}
		}
		else if (strikeSpareArray[currentTurn][nextFrameToCalculate[currentTurn]] == 2)
		{
			if (throwNumber[currentTurn] > nextFrameToCalculateShotNum[currentTurn] + 2)
			{
				runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] = 10 + eachShotScoreArray[currentTurn][nextFrameToCalculateShotNum[currentTurn] + 2];
				if (nextFrameToCalculate[currentTurn] > 0)
				{
					runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] = runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] + runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn] - 1];
				}
				nextFrameToCalculate[currentTurn]++;
				nextFrameToCalculateShotNum[currentTurn] = throwNumber[currentTurn] - 1;
			}
		}
		else if (strikeSpareArray[currentTurn][nextFrameToCalculate[currentTurn]] == 0)
		{
			runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] = totalFallenPins;
			if (nextFrameToCalculate[currentTurn] > 0)
			{
				runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] = runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn]] + runningTotalScoreArray[currentTurn][nextFrameToCalculate[currentTurn] - 1];
			}
			nextFrameToCalculate[currentTurn]++;
			nextFrameToCalculateShotNum[currentTurn] = throwNumber[currentTurn];
		}
		setScoreTextsOnScorecard();
		int num = 0;
		for (i = 0; i < playerCount; i++)
		{
			if (nextFrameToCalculate[i] > 9)
			{
				num++;
			}
		}
		if (num != playerCount)
		{
			return;
		}
		gameComplete = true;
		if (playerCount <= 1)
		{
			return;
		}
		num = Mathf.Max(runningTotalScoreArray[0][9], runningTotalScoreArray[1][9], runningTotalScoreArray[2][9], runningTotalScoreArray[3][9]);
		for (i = 0; i < playerCount; i++)
		{
			if (runningTotalScoreArray[i][9] == num)
			{
				passNPlayWinner = i;
			}
		}
	}

	public virtual void onClickBallSelect()
	{
		if (aiPlaying)
		{
			messageBoxOk("BALL CAN NOT BE SELECTED WHEN CPU IS PLAYING.", string.Empty);
			return;
		}
		switchScreen("BallSelect");
		doThisAfterAnim("showBallSelection");
		resumeGameFunction();
	}

	public virtual void showBallSelection()
	{
		ballSelectionActive = true;
		cameraObjTransform.parent = camParentObjBallSelectTransform;
		setBallSelectArrowPos();
		randomBallToggleComponent.isOn = ((randomBallEnabled[currentTurn] != 0) ? true : false);
		ballSelectTitleText.text = "SELECT BALL\n[ " + playerNameString + " ]";
		switchBallSelectSet(ballSelectionGroup[currentTurn]);
		uiAudioSource.PlayOneShot(swooshSound1);
	}

	public virtual void onClickBallSelectOk()
	{
		switchScreen("InGame");
		doThisAfterAnim("hideBallSelection");
		cameraObjTransform.parent = camParentObjInGameTransform;
		PlayerPrefs.SetInt("curSelectedBall" + currentTurn, curSelectedBall[currentTurn]);
		PlayerPrefs.SetInt("randomBallEnabled" + currentTurn, randomBallEnabled[currentTurn]);
		setBallForPlayer();
		ballSelectionGroup[currentTurn] = curSelectedBall[currentTurn] / 8;
		PlayerPrefs.SetInt("ballSelectionGroup" + currentTurn, ballSelectionGroup[currentTurn]);
		uiAudioSource.PlayOneShot(swooshSound1);
	}

	public virtual void hideBallSelection()
	{
		ballSelectionActive = false;
	}

	public virtual void onClickBallSelectArrow(int val)
	{
		switchBallSelectSet(val);
	}

	public virtual void switchBallSelectSet(int val)
	{
		if (val == 0)
		{
			ballSelectionGroup[currentTurn] = 0;
			for (i = 0; i < 8; i++)
			{
				ballSelectionBallArray[i].SetActive(true);
			}
		}
		else
		{
			ballSelectionGroup[currentTurn] = 1;
			for (i = 8; i < 16; i++)
			{
				ballSelectionBallArray[i].SetActive(true);
			}
		}
		ballSelectMoveGroupTarget = ballSelectionGroup[currentTurn];
	}

	public virtual void setBallSelectArrowPos()
	{
		if (randomBallEnabled[currentTurn] == 0)
		{
			ballSelectedArrowObjTransform.SetParent(ballSelectionBallMeshParentArray[curSelectedBall[currentTurn]].transform, true);
			ballSelectedArrowObjTransform.localScale = Vector3.one;
		}
		else
		{
			ballSelectedArrowObjTransform.SetParent(ballSelectedArrowHideParentTransform, true);
			ballSelectedArrowObjTransform.localScale = Vector3.one;
		}
	}

	public virtual void onRandomBallToggle(bool val)
	{
		randomBallEnabled[currentTurn] = (val ? 1 : 0);
		setBallSelectArrowPos();
	}

	public virtual void setBallForPlayer()
	{
		if (randomBallEnabled[currentTurn] == 0)
		{
			innerMesh.GetComponent<Renderer>().material.mainTexture = ballsTextures[curSelectedBall[currentTurn]];
		}
		else if (randomBallEnabled[currentTurn] == 1)
		{
			if (gameMode == GAME_MODES.VS_CPU && currentTurn == 1)
			{
				innerMesh.GetComponent<Renderer>().material.mainTexture = ballsTextures[curSelectedBall[currentTurn]];
			}
			else
			{
				innerMesh.GetComponent<Renderer>().material.mainTexture = ballsTextures[UnityEngine.Random.Range(0, 8)];
			}
		}
	}

	public virtual void ballSelectionUpdate()
	{
		for (i = 0; i < 16; i++)
		{
			if (curSelectedBall[currentTurn] == i)
			{
				ballSelMoveUpAnimValue[i] = Mathf.SmoothDamp(ballSelMoveUpAnimValue[i], ballSelMoveUpAnimTarget[i], ref ballSelMoveUpAnimVel[i], 0.08f);
				float y = 1f * ballSelMoveUpAnimValue[i];
				Vector3 localPosition = ballSelectionBallMeshParentArray[i].transform.localPosition;
				float num = (localPosition.y = y);
				Vector3 vector = (ballSelectionBallMeshParentArray[i].transform.localPosition = localPosition);
			}
			else
			{
				ballSelMoveUpAnimValue[i] = Mathf.SmoothDamp(ballSelMoveUpAnimValue[i], ballSelMoveUpAnimTarget[i], ref ballSelMoveUpAnimVel[i], 0.08f);
				float y2 = 1f * ballSelMoveUpAnimValue[i];
				Vector3 localPosition2 = ballSelectionBallMeshParentArray[i].transform.localPosition;
				float num2 = (localPosition2.y = y2);
				Vector3 vector3 = (ballSelectionBallMeshParentArray[i].transform.localPosition = localPosition2);
			}
		}
		float z = Mathf.SmoothDamp(ballSelectedArrowObjTransform.localPosition.z, 0f, ref ballSelArrowAnimVel, 0.2f);
		Vector3 localPosition3 = ballSelectedArrowObjTransform.localPosition;
		float num3 = (localPosition3.z = z);
		Vector3 vector5 = (ballSelectedArrowObjTransform.localPosition = localPosition3);
		ballSelectedArrowObjTransform.Rotate(Vector3.up * Time.deltaTime * 100f);
		float y3 = Mathf.PingPong(Time.time, 0.4f) + 1.5f;
		Vector3 localPosition4 = ballSelectedArrowObjTransform.localPosition;
		float num4 = (localPosition4.y = y3);
		Vector3 vector7 = (ballSelectedArrowObjTransform.localPosition = localPosition4);
		ballSelectMoveGroupValue = Mathf.SmoothDamp(ballSelectMoveGroupValue, ballSelectMoveGroupTarget, ref ballSelectMoveGroupVel, 0.3f);
		float y4 = 180f * ballSelectMoveGroupValue;
		Quaternion localRotation = ballGroupSelectArrowTransform.localRotation;
		Vector3 eulerAngles = localRotation.eulerAngles;
		float num5 = (eulerAngles.y = y4);
		Vector3 vector9 = (localRotation.eulerAngles = eulerAngles);
		Quaternion quaternion = (ballGroupSelectArrowTransform.localRotation = localRotation);
		if (Input.GetMouseButtonUp(0) && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out rayHit, 1000f) && rayHit.collider.name == "groupSelectArrow")
		{
			onClickBallSelectArrow((ballSelectionGroup[currentTurn] == 0) ? 1 : 0);
			playButtonClickSound();
		}
		if (Input.GetMouseButtonUp(0))
		{
			for (i = 0; i < 16; i++)
			{
				ballSelMoveUpAnimTarget[i] = 0f;
			}
		}
		if (!Input.GetMouseButton(0))
		{
			return;
		}
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out rayHit, 100f))
		{
			if (!(rayHit.collider.tag == "ballSelectTag") || UnityBuiltins.parseInt(rayHit.collider.name) == curSelectedBall[currentTurn])
			{
				return;
			}
			curSelectedBall[currentTurn] = UnityBuiltins.parseInt(rayHit.collider.name);
			randomBallToggleComponent.isOn = false;
			randomBallEnabled[currentTurn] = 0;
			for (i = 0; i < 16; i++)
			{
				if (curSelectedBall[currentTurn] == i)
				{
					ballSelMoveUpAnimTarget[i] = 1f;
				}
				else
				{
					ballSelMoveUpAnimTarget[i] = 0f;
				}
			}
			setBallSelectArrowPos();
		}
		else
		{
			for (i = 0; i < 16; i++)
			{
				ballSelMoveUpAnimTarget[i] = 0f;
			}
		}
	}

	public virtual void onClickChangeAlley()
	{
		switchScreen("ChangeAlley");
		gameNameOut();
		doThisAfterAnim("showChangeAlley");
	}

	public virtual void showChangeAlley()
	{
		cameraObjTransform.parent = camParentObjChangeAlleyTransform;
		changeAlleyParentObj.SetActive(true);
	}

	public virtual void onClickChangeAlleyOk()
	{
		gameNameIn();
		switchScreen("MainMenu");
		doThisAfterAnim("hideChangeAlley");
		cameraObjTransform.parent = camParentObjMainMenuTransform;
		PlayerPrefs.SetInt("selectedGround", selectedGround);
		PlayerPrefs.SetInt("selectedMask", selectedMask);
		PlayerPrefs.SetInt("randomAlleyEnabled", randomAlleyEnabled ? 1 : 0);
	}

	public virtual void hideChangeAlley()
	{
		changeAlleyParentObj.SetActive(false);
	}

	public virtual void onClickGroundSelectArrow(int val)
	{
		selectedGround += val;
		if (selectedGround > Extensions.get_length((System.Array)groundTextureArray) - 1)
		{
			selectedGround = 0;
		}
		else if (selectedGround < 0)
		{
			selectedGround = Extensions.get_length((System.Array)groundTextureArray) - 1;
		}
		groundObjRenderer.material.mainTexture = groundTextureArray[selectedGround];
		randomAlleyToggleComponent.isOn = false;
		onRandomAlleyToggle(false);
	}

	public virtual void onClickMaskSelectArrow(int val)
	{
		selectedMask += val;
		if (selectedMask > Extensions.get_length((System.Array)maskTextureArray) - 1)
		{
			selectedMask = 0;
		}
		else if (selectedMask < 0)
		{
			selectedMask = Extensions.get_length((System.Array)maskTextureArray) - 1;
		}
		maskObjRenderer.material.mainTexture = maskTextureArray[selectedMask];
		randomAlleyToggleComponent.isOn = false;
		onRandomAlleyToggle(false);
	}

	public virtual void onRandomAlleyToggle(bool val)
	{
		randomAlleyEnabled = val;
	}

	public virtual void onClickRandomAlleyToggle()
	{
		if (randomAlleyEnabled)
		{
			setRandomAlley();
		}
	}

	public virtual void setRandomAlley()
	{
		selectedGround = UnityEngine.Random.Range(0, Extensions.get_length((System.Array)groundTextureArray));
		selectedMask = UnityEngine.Random.Range(0, Extensions.get_length((System.Array)maskTextureArray));
		groundObjRenderer.material.mainTexture = groundTextureArray[selectedGround];
		maskObjRenderer.material.mainTexture = maskTextureArray[selectedMask];
	}

	public virtual void changeAlleyUpdate()
	{
		if (Input.GetMouseButtonUp(0) && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out rayHit, 1000f))
		{
			if (rayHit.collider.name == "groundLeftArrow")
			{
				onClickGroundSelectArrow(-1);
				playButtonClickSound();
			}
			else if (rayHit.collider.name == "groundRightArrow")
			{
				onClickGroundSelectArrow(1);
				playButtonClickSound();
			}
			else if (rayHit.collider.name == "maskLeftArrow")
			{
				onClickMaskSelectArrow(-1);
				playButtonClickSound();
			}
			else if (rayHit.collider.name == "maskRightArrow")
			{
				onClickMaskSelectArrow(1);
				playButtonClickSound();
			}
		}
	}

	public virtual void pauseGameFunction()
	{
		if (!ballSelectionActive && !gameComplete)
		{
			switchScreen("Pause");
			gamePaused = true;
			Time.timeScale = 0f;
			ballRollingAudioSource.volume = 0f;
		}
	}

	public virtual void resumeGameFunction()
	{
		gamePaused = false;
		Time.timeScale = 1f;
	}

	public virtual void onClickHelp()
	{
		switchScreen("Help");
		doThisAfterAnim("resumeGameFunction");
	}

	public virtual void decideTerm()
	{
		if (totalFallenPins == 10)
		{
			if (curShot == 0)
			{
				if (throwNumber[currentTurn] > lastTurkeyHappened[currentTurn] + 1)
				{
					if (eachShotScoreArray[currentTurn][throwNumber[currentTurn] - 1] == 10)
					{
						if (eachShotScoreArray[currentTurn][throwNumber[currentTurn] - 2] == 10)
						{
							termScript.termToShow = 3;
							termDisplayObj.SetActive(true);
							lastTurkeyHappened[currentTurn] = throwNumber[currentTurn] + 1;
						}
						else
						{
							termScript.termToShow = 2;
							termDisplayObj.SetActive(true);
						}
					}
					else
					{
						termScript.termToShow = 0;
						termDisplayObj.SetActive(true);
					}
				}
				else if (throwNumber[currentTurn] > lastTurkeyHappened[currentTurn])
				{
					if (eachShotScoreArray[currentTurn][throwNumber[currentTurn] - 1] == 10)
					{
						termScript.termToShow = 2;
						termDisplayObj.SetActive(true);
					}
					else
					{
						termScript.termToShow = 0;
						termDisplayObj.SetActive(true);
					}
				}
				else
				{
					termScript.termToShow = 0;
					termDisplayObj.SetActive(true);
				}
			}
			else
			{
				termScript.termToShow = 1;
				termDisplayObj.SetActive(true);
			}
		}
		else if (enteredGutterballTrigger)
		{
			termScript.termToShow = 4;
			termDisplayObj.SetActive(true);
		}
	}

	public virtual IEnumerator aiStart()
	{
		return new _0024aiStart_0024232(this).GetEnumerator();
	}

	public virtual void gameCompleteEvent()
	{
		if (gameMode == GAME_MODES.NORMAL && playerCount == 1)
		{
			saveHighScore(playerNameString, runningTotalScoreArray[0][9]);
		}
		if (!(musicVol <= 0f))
		{
			musicAudioSource.Stop();
			musicPlayer.playNextTrack = false;
			musicAudioSource.volume = musicVol * 1f;
			musicAudioSource.PlayOneShot(gameCompleteMusic);
		}
		if (soundEnabled)
		{
			thisAudioSource.PlayOneShot(gameCompleteSound);
		}
		gameOverSPNewBestScore.SetActive(false);
		if (gameMode == GAME_MODES.NORMAL && playerCount == 1 && runningTotalScoreArray[0][9] > bestScore)
		{
			gameOverSPNewBestScore.SetActive(true);
		}
		saveTotalTime();
		totalGamesPlayed++;
		PlayerPrefs.SetInt("totalGamesPlayed", totalGamesPlayed);
		totalScore += runningTotalScoreArray[0][9];
		PlayerPrefs.SetInt("totalScore", totalScore);
		if (runningTotalScoreArray[0][9] > bestScore)
		{
			bestScore = runningTotalScoreArray[0][9];
			PlayerPrefs.SetInt("bestScore", bestScore);
		}
		averageScore = ((totalScore <= 0) ? "- -" : (string.Empty + totalScore / totalGamesPlayed));
		gameOverParticleParent1.SetActive(true);
		gameOverParticleParent2.SetActive(true);
		gameOverPanelDraw.SetActive(false);
		gameOverPanelSinglePlayer.SetActive(false);
		gameOverPanelVsCPU.SetActive(false);
		gameOverPanelPassNPlay.SetActive(false);
		if (gameMode == GAME_MODES.NORMAL)
		{
			if (playerCount == 1)
			{
				gameOverPanelSinglePlayer.SetActive(true);
				gameOverSinglePlayerScoreText.text = runningTotalScoreArray[0][9] + string.Empty;
			}
			else if (playerCount == 2 && runningTotalScoreArray[0][9] == runningTotalScoreArray[1][9])
			{
				gameOverPanelDraw.SetActive(true);
			}
			else
			{
				gameOverPanelPassNPlay.SetActive(true);
				int[] array = new UnityScript.Lang.Array(runningTotalScoreArray[0][9], runningTotalScoreArray[1][9], runningTotalScoreArray[2][9], runningTotalScoreArray[3][9]).Sort().Reverse().ToBuiltin(typeof(int)) as int[];
				string[] array2 = new string[4];
				for (i = 0; i < 4; i++)
				{
					for (j = 0; j < 4; j++)
					{
						if (array[i] == runningTotalScoreArray[j][9])
						{
							array2[i] = playerNames[j];
						}
					}
				}
				gameOverPassNPlayAllScoresText.text = array2[0] + " :  " + array[0] + "\n" + array2[1] + " :  " + array[1] + ((playerCount <= 2) ? string.Empty : ("\n" + array2[2] + " :  " + array[2])) + ((playerCount <= 3) ? string.Empty : ("\n" + array2[3] + " :  " + array[3]));
				gameOverPassNPlayNameText.text = playerNames[passNPlayWinner] + string.Empty;
			}
		}
		else if (gameMode == GAME_MODES.VS_CPU)
		{
			if (runningTotalScoreArray[0][9] > runningTotalScoreArray[1][9])
			{
				gameOverPanelVsCPU.SetActive(true);
				gameOverVsCPUP1NameText.text = playerNames[0] + string.Empty;
				gameOverVsCPUScoreP1Text.text = runningTotalScoreArray[0][9] + string.Empty;
				gameOverVsCPUScoreP2Text.text = runningTotalScoreArray[1][9] + string.Empty;
				gameOverVsCPUWinnerNameText.text = playerNames[0] + string.Empty;
			}
			else if (runningTotalScoreArray[0][9] < runningTotalScoreArray[1][9])
			{
				gameOverPanelVsCPU.SetActive(true);
				gameOverVsCPUP1NameText.text = playerNames[0] + string.Empty;
				gameOverVsCPUScoreP1Text.text = runningTotalScoreArray[0][9] + string.Empty;
				gameOverVsCPUScoreP2Text.text = runningTotalScoreArray[1][9] + string.Empty;
				gameOverVsCPUWinnerNameText.text = "CPU";
				gameOverParticleParent1.SetActive(false);
				gameOverParticleParent2.SetActive(false);
			}
			else
			{
				gameOverPanelDraw.SetActive(true);
			}
		}
		switchScreen("GameOver");
		if (showAds)
		{
			Invoke("interstitialAdInvoke", 1.5f);
		}
	}

	public virtual void interstitialAdInvoke()
	{
		AdmobAd.Instance().LoadInterstitialAd(false);
	}

	public virtual void onClickGameOverStats()
	{
		gameOverParticleParent1.SetActive(false);
		gameOverParticleParent2.SetActive(false);
		switchScreen("Stats");
	}

	public virtual void fallTriggerOnExit(int pinName)
	{
		if (pinsUpDownAnimValue != 0f || fallenArray[pinName] != 0)
		{
			return;
		}
		uiPinsDisplayObjArray[pinName].SetActive(false);
		fallenArray[pinName] = 1;
		totalFallenPins++;
		if (totalFallenPins == 10 && soundEnabled)
		{
			if (curShot == 0)
			{
				thisAudioSource.PlayOneShot(strikeCheersSounds[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)strikeCheersSounds))]);
			}
			else
			{
				thisAudioSource.PlayOneShot(spareCheersSounds[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)spareCheersSounds))]);
			}
		}
	}

	public virtual void OnCollisionEnter(Collision collision)
	{
		if (!(collision.collider.tag == "pinTag") || hitStarted)
		{
			return;
		}
		if (!strikeSoundPlayed && soundEnabled)
		{
			if (totalFallenPins < 7)
			{
				thisAudioSource.PlayOneShot(strikeSounds[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)strikeSounds))]);
				if (curShot == 0)
				{
					thisAudioSource.PlayOneShot(strikeSounds[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)strikeSounds))]);
				}
			}
			else
			{
				thisAudioSource.PlayOneShot(onePinFallSound);
			}
			strikeSoundPlayed = true;
		}
		hitStarted = true;
		if (totalFallenPins == 0 && !(Mathf.Abs(thisTransform.position.x) >= 1.5f) && !(Mathf.Abs(thisTransform.position.x) <= 0.4f))
		{
			for (i = 0; i < 10; i++)
			{
				pinsRigidbodyArray[i].AddExplosionForce(UnityEngine.Random.Range(87f, 250f), thisTransform.position, 11f, 3f);
			}
		}
	}

	public virtual void OnTriggerEnter(Collider collision)
	{
		if (collision.GetComponent<Collider>().name == "endTrigger" && !ballReachedEnd)
		{
			ballReachedEnd = true;
			showScorecard();
			scorecardShowingFromArrow = false;
			hideCurrentTurnDisplay();
			wiperAnimatorComponent.SetBool("swipeParameter", false);
			wiperAnimatorComponent.SetBool("fallParameter", true);
			pinsUpDownAnimValue = 0f;
			InvokeRepeating("movePinSetterDownInvoke", 1.5f, 0.006f);
			InvokeRepeating("moveRemainingPinsUpInvoke", 2.5f, 0.006f);
			Invoke("gutterballSoundInvoke", 0.7f);
		}
		if (collision.GetComponent<Collider>().name == "gutterballTrigger")
		{
			enteredGutterballTrigger = true;
			ballGutterShadowObj.SetActive(true);
		}
	}

	public virtual void gutterballSoundInvoke()
	{
		if (enteredGutterballTrigger && soundEnabled)
		{
			thisAudioSource.PlayOneShot(gutterballSounds[0]);
		}
	}

	public virtual void wiperSwipe()
	{
		wiperAnimatorComponent.SetBool("fallParameter", false);
		wiperAnimatorComponent.SetBool("swipeParameter", true);
	}

	public virtual void moveRemainingPinsUpInvoke()
	{
		if (pinsUpDownAnimValue == 0f)
		{
			for (i = 0; i < 10; i++)
			{
				if (fallenArray[i] == 0)
				{
					pinsRigidbodyArray[i].isKinematic = true;
				}
			}
			decideTerm();
		}
		pinsUpDownAnimValue += 0.01f;
		for (i = 0; i < 10; i++)
		{
			if (fallenArray[i] == 0)
			{
				float y = 7f * pinsUpDownAnimValue;
				Vector3 position = pinsArray[i].transform.position;
				float num = (position.y = y);
				Vector3 vector = (pinsArray[i].transform.position = position);
			}
		}
		float y2 = 2f + pinsUpDownAnimValue * 7f;
		Vector3 position2 = pinSetterObjTransform.position;
		float num2 = (position2.y = y2);
		Vector3 vector3 = (pinSetterObjTransform.position = position2);
		if (pinsUpDownAnimValue < 1f)
		{
			return;
		}
		CancelInvoke("moveRemainingPinsUpInvoke");
		if (totalFallenPins == 10 || curShot != 0)
		{
			Invoke("resetBall", 2f);
		}
		else
		{
			for (i = 0; i < 10; i++)
			{
				if (fallenArray[i] == 0)
				{
					pinsRigidbodyArray[i].velocity = Vector3.zero;
					pinsRigidbodyArray[i].angularVelocity = Vector3.zero;
					pinsArray[i].transform.rotation = Quaternion.identity;
					pinsArray[i].transform.position = pinPosArray[i];
					int num3 = 7;
					Vector3 position3 = pinsArray[i].transform.position;
					float num4 = (position3.y = num3);
					Vector3 vector5 = (pinsArray[i].transform.position = position3);
				}
			}
			InvokeRepeating("moveRemainingPinsDownInvoke", 2f, 0.006f);
		}
		wiperSwipe();
	}

	public virtual void moveRemainingPinsDownInvoke()
	{
		pinsUpDownAnimValue -= 0.01f;
		for (i = 0; i < 10; i++)
		{
			if (fallenArray[i] == 0)
			{
				float y = 7f * pinsUpDownAnimValue;
				Vector3 position = pinsArray[i].transform.position;
				float num = (position.y = y);
				Vector3 vector = (pinsArray[i].transform.position = position);
			}
		}
		float y2 = 2f + pinsUpDownAnimValue * 7f;
		Vector3 position2 = pinSetterObjTransform.position;
		float num2 = (position2.y = y2);
		Vector3 vector3 = (pinSetterObjTransform.position = position2);
		if (pinsUpDownAnimValue > 0f)
		{
			return;
		}
		pinsUpDownAnimValue = 0f;
		CancelInvoke("moveRemainingPinsDownInvoke");
		pinSetterUpDownAnimValue = 0f;
		InvokeRepeating("movePinSetterUpInvoke", 0.2f, 0.006f);
		for (i = 0; i < 10; i++)
		{
			if (fallenArray[i] == 0)
			{
				pinsRigidbodyArray[i].isKinematic = false;
			}
		}
		resetBall();
	}

	public virtual void moveAllPinsDownInvoke()
	{
		pinsUpDownAnimValue -= 0.01f;
		for (i = 0; i < 10; i++)
		{
			float y = 7f * pinsUpDownAnimValue;
			Vector3 position = pinsArray[i].transform.position;
			float num = (position.y = y);
			Vector3 vector = (pinsArray[i].transform.position = position);
		}
		float y2 = 2f + pinsUpDownAnimValue * 7f;
		Vector3 position2 = pinSetterObjTransform.position;
		float num2 = (position2.y = y2);
		Vector3 vector3 = (pinSetterObjTransform.position = position2);
		if (pinsUpDownAnimValue > 0f)
		{
			return;
		}
		pinsUpDownAnimValue = 0f;
		CancelInvoke("moveAllPinsDownInvoke");
		pinSetterUpDownAnimValue = 0f;
		InvokeRepeating("movePinSetterUpInvoke", 0.2f, 0.006f);
		for (i = 0; i < 10; i++)
		{
			if (fallenArray[i] == 0)
			{
				pinsRigidbodyArray[i].isKinematic = false;
			}
		}
	}

	public virtual void movePinSetterDownInvoke()
	{
		pinSetterUpDownAnimValue -= 0.01f;
		float y = 2f + pinSetterUpDownAnimValue * 7f;
		Vector3 position = pinSetterObjTransform.position;
		float num = (position.y = y);
		Vector3 vector = (pinSetterObjTransform.position = position);
		if (!(pinSetterUpDownAnimValue > 0f))
		{
			pinSetterUpDownAnimValue = 0f;
			CancelInvoke("movePinSetterDownInvoke");
		}
	}

	public virtual void movePinSetterUpInvoke()
	{
		pinSetterUpDownAnimValue += 0.01f;
		float y = 2f + pinSetterUpDownAnimValue * 7f;
		Vector3 position = pinSetterObjTransform.position;
		float num = (position.y = y);
		Vector3 vector = (pinSetterObjTransform.position = position);
		if (!(pinSetterUpDownAnimValue < 1f))
		{
			pinSetterUpDownAnimValue = 1f;
			CancelInvoke("movePinSetterUpInvoke");
		}
	}

	public virtual void switchScreen(string targetScreen)
	{
		if (btnAnimValue == 1f)
		{
			btnAnimValue = 0f;
		}
		btnAnimTarget = 1f;
		prevScreen = curScreen;
		screenToGoAfterMenuAnim = targetScreen;
	}

	public virtual void doThisAfterAnim(string action)
	{
		if (btnAnimValue == 1f)
		{
			btnAnimValue = 0f;
		}
		btnAnimTarget = 1f;
		whatToDoAfterMenuAnim = action;
	}

	public virtual void switchToPrevScreen()
	{
		if (btnAnimValue == 1f)
		{
			btnAnimValue = 0f;
		}
		btnAnimTarget = 1f;
		screenToGoAfterMenuAnim = prevScreen;
	}

	public virtual void gameNameIn()
	{
		gameNameTargetPos = 0f;
	}

	public virtual void gameNameOut()
	{
		gameNameTargetPos = 1f;
	}

	public virtual void goToEivaaGamesSite()
	{
		Application.OpenURL("http://www.eivaagames.com/");
	}

	public virtual void goToFacebook()
	{
		Application.OpenURL("fb://page/269426263878");
	}

	public virtual void goToTwitter()
	{
		Application.OpenURL("http://twitter.com/eivaagames");
	}

	public virtual void goToGMG()
	{
		Application.OpenURL("market://search?q=pub:EivaaGames");
	}

	public virtual void goToGameCenter()
	{
	}

	public virtual void callbackRateGame()
	{
		PlayerPrefs.SetInt("userRated" + version, 1);
		goToRateThisGame();
	}

	public virtual void goToRateThisGame()
	{
		Application.OpenURL("market://details?id=com.eivaagames.RealBowling3D");
	}

	public virtual string formatTime(int curTime)
	{
		object result;
		if (curTime > 0)
		{
			int num = curTime / 3600;
			int num2 = curTime / 60 % 60;
			int num3 = curTime % 60;
			result = ((num <= 0) ? string.Empty : (num + "h ")) + ((num2 <= 0) ? string.Empty : (num2 + "m ")) + ((num3 <= 0) ? string.Empty : (num3 + "s"));
		}
		else
		{
			result = "- -";
		}
		return (string)result;
	}

	public virtual void playButtonClickSound()
	{
		if (soundEnabled)
		{
			uiAudioSource.PlayOneShot(buttonClickSound);
		}
	}

	public virtual void askToRate()
	{
		if (!PlayerPrefs.HasKey("userRated" + version) && UnityEngine.Random.Range(0, 23) == 10)
		{
			messageBoxCancelYes("LOVE REAL BOWLING 3D?\nPLEASE RATE IT IN THE APP STORE!", string.Empty, "callbackRateGame", new string[2] { "LATER", "RATE NOW" });
		}
	}

	public virtual void askResetStats()
	{
		messageBoxCancelYes("ARE YOU SURE YOU WANT TO RESET THE STATS?", string.Empty, "callbackResetStats", new string[2] { "CANCEL", "YES" });
	}

	public virtual void askRestartGame()
	{
		messageBoxCancelYes("ARE YOU SURE YOU WANT TO RESTART THE GAME? GAME PROGRESS WILL BE LOST.", string.Empty, "callbackRestart", new string[2] { "CANCEL", "YES" });
	}

	public virtual void askQuitGame()
	{
		messageBoxCancelYes("ARE YOU SURE YOU WANT TO QUIT THE GAME?", string.Empty, "callbackQuit", new string[2] { "CANCEL", "YES" });
	}

	public virtual void messageBoxOk(string msg, string callback1)
	{
		messageBoxScript.msgText = msg;
		messageBoxScript.msgConfirmCallback1 = callback1;
		messageBoxScript.messageType = MESSAGE_TYPE.OK;
		switchScreen("MessageBox");
	}

	public virtual void messageBoxCancelYes(string msg, string callback1, string callback2, string[] btnsText)
	{
		messageBoxScript.msgText = msg;
		messageBoxScript.msgConfirmCallback1 = callback1;
		messageBoxScript.msgConfirmCallback2 = callback2;
		messageBoxScript.msgBtnsText[0] = btnsText[0];
		messageBoxScript.msgBtnsText[1] = btnsText[1];
		messageBoxScript.messageType = MESSAGE_TYPE.CANCEL_YES;
		switchScreen("MessageBox");
	}

	public virtual void messageBoxOnCancel()
	{
		if (messageBoxScript.msgConfirmCallback1 != string.Empty)
		{
			Invoke(messageBoxScript.msgConfirmCallback1, 0f);
		}
		switchToPrevScreen();
	}

	public virtual void messageBoxOnYes()
	{
		if (messageBoxScript.msgConfirmCallback2 != string.Empty)
		{
			Invoke(messageBoxScript.msgConfirmCallback2, 0f);
		}
		switchToPrevScreen();
	}

	public virtual void callbackResetStats()
	{
		totalSparesVal = 0;
		totalStrikesVal = 0;
		totalThrowsVal = 0;
		totalGamesPlayed = 0;
		totalScore = 0;
		bestScore = 0;
		averageScore = "- -";
		totalTimePlayed = 0;
		totalTimeFormated = "- -";
		PlayerPrefs.SetInt("totalSparesVal", totalSparesVal);
		PlayerPrefs.SetInt("totalStrikesVal", totalStrikesVal);
		PlayerPrefs.SetInt("totalThrowsVal", totalThrowsVal);
		PlayerPrefs.SetInt("totalGamesPlayed", totalGamesPlayed);
		PlayerPrefs.SetInt("totalScore", totalScore);
		PlayerPrefs.SetInt("bestScore", bestScore);
		PlayerPrefs.SetInt("totalTimePlayed", totalTimePlayed);
	}

	public virtual void callbackRestart()
	{
	}

	public virtual void callbackQuit()
	{
		if (showAds)
		{
			if (!gameComplete)
			{
				AdmobAd.Instance().LoadInterstitialAd(false);
			}
			AdmobAd.Instance().LoadBannerAd(AdmobAd.BannerAdType.Universal_SmartBanner, AdmobAd.AdLayout.Bottom_Centered);
		}
		if (!gameComplete)
		{
			saveTotalTime();
		}
		if (gameComplete)
		{
			musicAudioSource.Stop();
			musicPlayer.playNextTrack = true;
		}
		setMenuMusicVol(1f);
		gamePaused = false;
		gameComplete = false;
		shotStarted = false;
		aiPlaying = false;
		wiperSwipe();
		Time.timeScale = 1f;
		cameraObjTransform.parent = camParentObjMainMenuTransform;
		Camera.main.fieldOfView = 60f;
		hideCurrentTurnDisplay();
		CancelInvoke("resetBall");
		switchScreen("MainMenu");
		gameNameIn();
	}

	public virtual void callbackCloseGame()
	{
		Application.Quit();
	}

	public virtual void OnApplicationPause(bool paused)
	{
		if (!paused && curScreen == "InGame")
		{
			backButtonFunctions();
		}
	}

	public virtual void onClickRemoveAds()
	{
	}

	public virtual void onClickRestorePurchases()
	{
	}

	public virtual void OnEnable()
	{
		AdmobAdAgent.OnFailedToReceiveAd += OnFailedToReceiveAd;
		AdmobAdAgent.OnAdShown += OnAdShown;
		AdmobAdAgent.OnAdHidden += OnAdHidden;
	}

	public virtual void OnDisable()
	{
		AdmobAdAgent.OnFailedToReceiveAd -= OnFailedToReceiveAd;
		AdmobAdAgent.OnAdShown -= OnAdShown;
		AdmobAdAgent.OnAdHidden -= OnAdHidden;
	}

	public virtual void OnFailedToReceiveAd(string err)
	{
		if (_debug)
		{
			Debug.Log(GetType().ToString() + " - OnFailedToReceiveAd() Fired. Error: " + err);
		}
		AdmobAd.Instance().DestroyBannerAd();
		adDisplacement = 0;
	}

	public virtual void OnAdShown()
	{
		if (_debug)
		{
			Debug.Log(GetType().ToString() + " - OnAdShown() Fired.");
		}
		adDisplacement = 100;
	}

	public virtual void OnAdHidden()
	{
		if (_debug)
		{
			Debug.Log(GetType().ToString() + " - OnAdHidden() Fired.");
		}
		adDisplacement = 0;
	}

	public virtual void Main()
	{
	}
}
