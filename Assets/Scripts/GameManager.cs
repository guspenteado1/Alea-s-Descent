using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Linq;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private static bool s_HasInitializedSession = false;

    public BoardManager BoardManager;
    public PlayerController PlayerController;
    public TurnManager TurnManager { get; private set; }

    public TicTacToeController TicTacToeController;
    public RouletteController RouletteController;
    public SlotMachineController SlotMachineController;
    public CrapsController CrapsController;
    public BaccaratController BaccaratController;
    public BlackjackController BlackjackController;
    public SicBoController SicBoController;
    public PickTheSafeController PickTheSafeController;
    public RiskBarController RiskBarController;
    
    [Header("Character Data")]
    public List<CharacterData> AvailableCharacters; 
    private CharacterData m_SelectedCharacter;

    [Header("Bat Event Settings")]
    public BatController BatPrefab;

    [Tooltip("Assign the Bat Question Profile asset here.")]
    public BatQuestionProfile BatQuestionProfile; 
    
    [Tooltip("Introduction shown when the bat first appears (level 1 only). Explains what the bat will do in future encounters.")]
    [TextArea(4, 8)]
    public string batQuestionIntroduction = "Greetings, traveler. I am the Observer of this dungeon.\n\nAs you descend deeper into these cursed halls, I will return to you from time to time. When we meet, I will ask you questions about your choices, your fears, your desires.\n\nYour answers will shape who you become in this place. Choose wisely... or don't. Either way, I'll be watching.";
    
    [Tooltip("Prefix text shown before questions on subsequent levels (level 2+).")]
    [TextArea(2, 4)]
    public string batQuestionPrefix = "We meet again. Now tell me: ";
    
    public float BatSpawnDelay = 1.5f;
    public float PersonaModificationAggression = 0.2f;

    private BatController m_BatInstance;
    private bool m_BatSpawnedThisLevel = false;
    private int m_CurrentLevelTurnCount = 0;
    private int m_BatSpawnTargetTurn = 0;

    private VisualElement m_BatPanel;
    private Label m_BatQuestionLabel;
    private Button m_BatButtonPositive;
    private Button m_BatButtonNegative;
    
    private BatQuestionEntry m_CurrentBatQuestion;
    
    private List<BatQuestionEntry> m_AvailableBatQuestions = new List<BatQuestionEntry>();

    [Header("Game Runs Tracking")]
    [Tooltip("Game attempt number when spawn rate reduction begins")]
    public int SpawnDecreaseStart = 5;
    
    [Tooltip("Game attempt number when spawn rate reaches minimum")]
    public int SpawnDecreaseFinish = 10;
    
    [Tooltip("Number of attempts with guaranteed first minigame win")]
    public int GuaranteedWinUntil = 3;
    
    [Tooltip("Minimum spawn rate multiplier (0.5 = 50% of normal spawns)")]
    [Range(0.1f, 1.0f)]
    public float SpawnRateMinimum = 0.5f;
    private static int s_SessionRunCount = 0; 
    
    private int m_TotalGameAttempts = 0;
    public int TotalGameAttempts { get { return m_TotalGameAttempts; } }
    private float m_SpawnRateMultiplier = 1.0f;
    public float SpawnRateMultiplier { get { return m_SpawnRateMultiplier; } }

    [Header("Potion Prefabs")]
    public PotionObject DoubleGainsPotionPrefab;
    public PotionObject TripleGainsPotionPrefab;
    public PotionObject DoubleObsessionReductionPotionPrefab;
    public PotionObject CutLifeHalfPotionPrefab;
    public PotionObject CutMoneyHalfPotionPrefab;
    public PotionObject CutObsessionHalfPotionPrefab;
    public PotionObject ClearEnemiesPotionPrefab;

    [Header("Artifact Prefabs")]
    public ArtifactObject Restore15EachLevelArtifactPrefab;
    public ArtifactObject MoneyMultiplier1_5ArtifactPrefab;
    public ArtifactObject MoneyMultiplier2_5ArtifactPrefab;
    public ArtifactObject DoubleDamageArtifactPrefab;
    public ArtifactObject ObsessionReduction2xPerPhaseArtifactPrefab;
    public ArtifactObject DoubleGainsOnMinigameWinArtifactPrefab;
    public ArtifactObject PreventLifeBelowOneArtifactPrefab;
    public ArtifactObject BossTalismanPrefab;

    [Header("Mystery Artifacts Configuration")]
    public List<ArtifactObject> MysteryArtifactPrefabs;

    [Header("Shop Settings")]
    public int ShopSlots = 3;
    public float ShopPriceMultiplier = 1.0f;
    public float PriceInflationPerPurchase = 0.2f;
    private float m_CurrentInflationMultiplier = 1.0f;
    private List<ArtifactObject> m_CurrentShopInventory = new List<ArtifactObject>();

    [Header("Narrative Thoughts")]
    private VisualElement m_ThoughtPanel;
    private Label m_ThoughtText;
    private Button m_ThoughtContinueButton;
    private List<string> m_PostRunThoughts = new List<string>()
    {
        "Winning it back won't fix what's broken inside.",
        "The dungeon feeds on hope, not just gold. Maybe it's time to stop.",
        "Is it really about the money anymore? Or just the thrill of the fall?",
        "Another run. Another excuse. When does it end?",
        "The dice have no memory. But you do.",
        "You tell yourself you can quit whenever you want. So why are you here?",
        "Chasing the loss only digs the hole deeper.",
        "The only winning move is to walk away.",
        "Your luck isn't changing. Only your debts are growing."
    };

    [Header("Boss Configuration")]
    public int MoneyForBossSpawn = 10;
    public BossObject BossPrefab; 
    private bool m_BossEventTriggered = false;
    private const string BOSS_ENCOUNTER_KEY = "BossEncountersNoItem";
    private const string GAME_ATTEMPTS_KEY = "TotalGameAttempts";

    [Header("Boss Battle Visuals")]
    private VisualElement m_BossBattlePanel;
    private VisualElement m_BossHealthContainer; 
    private VisualElement m_BossHealthFill;
    private Label m_DamageTextLabel;
    private const string HERO_STRENGTH_KEY = "HeroStrengthLevel";
    
    [Header("Shake Settings")]
    public float BossShakeDuration = 0.8f;
    public float BossShakeIntensity = 0.5f;
    
    public float HealthBarYOffset = 2.0f;

    [Header("UI Templates")]
    public VisualTreeAsset PotionStatusItemTemplate;
    public VisualTreeAsset WorkshopItemTemplate;
    public VisualTreeAsset ArtifactStatusItemTemplate; 
    
    private bool m_IsMinigameActive = false;
    public bool IsMinigameActive { get { return m_IsMinigameActive; } }

    private List<int> m_AvailableMinigameIndices = new List<int>();
    private const int TOTAL_MINIGAMES = 9;
    
    private static int s_EnemiesToSpawn = 0;
    public int EnemiesToSpawn { get { return s_EnemiesToSpawn; } }

    public UIDocument UIDoc;
    private Label m_FoodLabel;
    private int m_FoodAmount = 100;
    
    private int m_maxLife = 100;
    private int m_maxLifeBonus = 0; 

    public int CurrentLife { get { return m_FoodAmount; } }
    public int MaxLife { get { return m_maxLife + m_maxLifeBonus; } }
    private int m_CurrentLevel = 1;
    public int CurrentLevel { get { return m_CurrentLevel; } }

    private Label m_ObsessionLabel;
    private float m_ObsessionAmount = 0f;
    private float m_AlarmTimer = 0f;
    private Label m_MoneyLabel;
    private int m_MoneyAmount = 0;
    public int CurrentMoney { get { return m_MoneyAmount; } }
    public float CurrentObsession { get { return m_ObsessionAmount; } }

    private VisualElement m_TreasurePanel;
    private Label m_TreasureStatusLabel;
    private float m_PityWinChance = 0.0f;
    private Button m_TreasureButtonYes;
    private Button m_TreasureButtonNo;
    private TreasureObject m_CurrentChest;
    private int m_CurrentTreasureCost;
    private VisualElement m_MinigameShufflePanel;
    private Label m_ShuffleMinigameName;
    private VisualElement m_MinigameRulesPanel;
    private Label m_RulesText;
    private Button m_StartMinigameButton;
    private VisualElement m_NextLevelPanel;
    private Label m_NextLevelLabel;
    private Button m_NextLevelButtonYes;
    private Button m_NextLevelButtonNo;
    private Button m_NextLevelWorkshopButton;
    private VisualElement m_WorkshopPanel;
    private Label m_WorkshopMoneyLabel;
    private ScrollView m_WorkshopItemsContainer;
    private Button m_WorkshopButtonBack;
    private int m_PendingMinigameIndex;
    private bool m_PendingForceWin;
    private List<string> m_MinigameNames = new List<string>() 
    {
        "Tic-Tac-Toe", "Roulette", "Slot Machine", "Craps", 
        "Baccarat", "Blackjack", "Sic Bo", "Pick The Safe", "Risk Bar"
    };
    private Dictionary<int, string> m_MinigameRules = new Dictionary<int, string>();

    private int m_gainMultiplier = 1;
    private float m_obsessionRateModifier = 1.0f;
    private List<PotionObject.PotionType> m_activeTimedBuffs = new List<PotionObject.PotionType>();
    private List<ArtifactObject> m_activeArtifacts = new List<ArtifactObject>();
    private VisualElement m_ArtifactInventoryContainer;
    
    private Label m_FoodWarningLabel;
    private Label m_ObsessionWarningLabel;
    public float BlinkInterval = 0.5f;
    private float m_blinkTimer = 0f;
    private bool m_isFoodWarningActive = false;
    private bool m_isObsessionWarningActive = false;

    private VisualElement m_PotionStatusContainer;
    private VisualElement m_GameOverPanel;
    private Label m_GameOverMessage;
    private Label m_FinalMoneyLabel;
    private Label m_FinalMoneyMessage;
    private Button m_GameOverMainMenuButton;

    private int m_InitialBoardWidth;
    private int m_InitialBoardHeight;

    public string MainMenuSceneName = "MainMenu";
    private bool m_IsGamePaused = false;
    private Button m_PauseButton;
    private VisualElement m_PauseMenuPanel;
    private Button m_ResumeButton;
    private Button m_MainMenuButton;
    private float m_PassiveObsessionRate;
    private VisualElement m_DialoguePanel;
    private VisualElement m_IntroPanel;
    private Label m_IntroText;
    private Button m_NextIntroButton;
    private Button m_SkipIntroButton;
    private int m_CurrentIntroIndex = 0;
    private List<string> m_IntroStory = new List<string>()
    {
        "The smell of dust and wood fills the air. You wake up in the entrance of an ancient dungeon of chance and fate.",
        "Once, you had everything. Gold, friends, luck. But you lost it all chasing one more win — one more game that could make it all right again.",
        "They said this dungeon holds treasures beyond imagination. Coins that whisper promises. Cards that turn fate itself.",
        "You told yourself you'd come here just once — get enough gold to pay your debts, rebuild your life, walk away.",
        "But the deeper you go, the louder the whispers become. Every treasure you find fuels a craving you thought was gone.",
        "Down here, luck isn’t a blessing — it’s a curse. The dungeon reshapes itself, trapping those who can’t stop playing.",
        "You’ve forgotten how long you’ve been here. Days? Weeks? The surface feels like a dream, fading further with every gamble.",
        "There’s only one way out now: face the games, conquer the obsession, and maybe — just maybe — win back your soul.",
        "Welcome back to the game, Alea."
    };

    private Label m_DialogueSpeakerLabel;
    private Label m_DialogueTextLabel;
    private NPC m_CurrentNPC;

    private int m_MinigameWinsCount = 0;
    private int m_MinigameLossesCount = 0;
    private int m_ConsecutiveWins = 0;
    private int m_ConsecutiveLosses = 0;
    private int m_ArtifactsPurchasedCount = 0;
    private bool m_HasPassedLevelOne = false;
    private bool m_HasHitCriticalStatus = false;
    private bool m_HasLostFirstMinigame = false;
    private bool m_WonBigPrizeFlag = false; 
    private bool m_IsGameOver = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (!s_HasInitializedSession)
        {
            ResetPersistentGameData();
            s_HasInitializedSession = true;
        }
    }

    private void ResetPersistentGameData()
    {
        Debug.Log("Resetting Persistent Game Data...");
        PlayerPrefs.DeleteKey("PersistentMoney");
        PlayerPrefs.DeleteKey("TotalGameAttempts");
        PlayerPrefs.DeleteKey("BossEncountersNoItem");
        PlayerPrefs.DeleteKey("HeroStrengthLevel");

        
        PlayerPrefs.Save();
    }

    void Start()
    {
        TurnManager = new TurnManager();
        TurnManager.OnTick += OnTurnHappen;

        var root = UIDoc.rootVisualElement;
        
        if (BatPrefab != null)
        {
            m_BatInstance = Instantiate(BatPrefab);
            m_BatInstance.Init();
        }

        m_BatPanel = root.Q<VisualElement>("BatPanel");
        if (m_BatPanel != null)
        {
            m_BatQuestionLabel = m_BatPanel.Q<Label>("BatQuestionLabel");
            m_BatButtonPositive = m_BatPanel.Q<Button>("BatButtonPositive");
            m_BatButtonNegative = m_BatPanel.Q<Button>("BatButtonNegative");

            if(m_BatButtonPositive != null) m_BatButtonPositive.clicked += () => OnBatAnswer(true);
            if(m_BatButtonNegative != null) m_BatButtonNegative.clicked += () => OnBatAnswer(false);
            
            m_BatPanel.style.display = DisplayStyle.None;
        }
        
        RefillBatQuestions();

        m_FoodLabel = root.Q<Label>("FoodLabel");
        m_ObsessionLabel = root.Q<Label>("ObsessionLabel");
        m_MoneyLabel = root.Q<Label>("MoneyLabel");
        m_FoodWarningLabel = root.Q<Label>("FoodWarningLabel");
        m_ObsessionWarningLabel = root.Q<Label>("ObsessionWarningLabel");

        if (m_FoodWarningLabel != null)
        {
            m_FoodWarningLabel.text = "Life level dangerously low";
        }
        if (m_ObsessionWarningLabel != null)
        {
            m_ObsessionWarningLabel.text = "Obsession level dangerously high";
        }

        m_GameOverPanel = root.Q<VisualElement>("GameOverPanel");
        m_GameOverMessage = m_GameOverPanel.Q<Label>("GameOverMessage");
        
        m_FinalMoneyLabel = m_GameOverPanel.Q<Label>("FinalMoneyLabel");
        m_FinalMoneyMessage = m_GameOverPanel.Q<Label>("FinalMoneyMessage");
        m_GameOverMainMenuButton = m_GameOverPanel.Q<Button>("GameOverMainMenuButton");
        
        if (m_GameOverPanel != null)
        {
            m_GameOverPanel.style.display = DisplayStyle.None;
        }

        m_ThoughtPanel = root.Q<VisualElement>("ThoughtPanel");
        if (m_ThoughtPanel != null)
        {
            m_ThoughtText = m_ThoughtPanel.Q<Label>("ThoughtText");
            m_ThoughtContinueButton = m_ThoughtPanel.Q<Button>("ThoughtContinueButton");
            
            if (m_ThoughtContinueButton != null)
                m_ThoughtContinueButton.clicked += GoToMainMenu; 
            
            m_ThoughtPanel.style.display = DisplayStyle.None;
        }


        m_TreasurePanel = root.Q<VisualElement>("TreasurePanel");
        m_TreasureStatusLabel = root.Q<Label>("TreasureStatusLabel");
        m_TreasureButtonYes = root.Q<Button>("TreasureButtonYes");
        m_TreasureButtonNo = root.Q<Button>("TreasureButtonNo");
        
        if (m_TreasurePanel != null)
        {
            m_TreasureButtonYes.clicked += OnTreasureConfirm;
            m_TreasureButtonNo.clicked += OnTreasureCancel;
            m_TreasurePanel.style.display = DisplayStyle.None;
        }

        m_NextLevelPanel = root.Q<VisualElement>("NextLevelPanel");
        if (m_NextLevelPanel != null)
        {
            m_NextLevelLabel = m_NextLevelPanel.Q<Label>("NextLevelLabel");
            m_NextLevelButtonYes = m_NextLevelPanel.Q<Button>("NextLevelButtonYes");
            m_NextLevelButtonNo = m_NextLevelPanel.Q<Button>("NextLevelButtonNo");
            m_NextLevelWorkshopButton = m_NextLevelPanel.Q<Button>("WorkshopButton");
            
            m_NextLevelButtonYes.clicked += OnNextLevelConfirm;
            m_NextLevelButtonNo.clicked += OnNextLevelCancel;
            
            if (m_NextLevelWorkshopButton != null)
            {
                m_NextLevelWorkshopButton.clicked += OpenWorkshop;
            }
            
            m_NextLevelPanel.style.display = DisplayStyle.None;
        }

        m_WorkshopPanel = root.Q<VisualElement>("WorkshopPanel");
        m_WorkshopMoneyLabel = root.Q<Label>("WorkshopMoneyLabel");
        m_WorkshopItemsContainer = m_WorkshopPanel.Q<ScrollView>("WorkshopItemsContainer");
        m_WorkshopButtonBack = m_WorkshopPanel.Q<Button>("WorkshopButtonBack");
        
        if (m_WorkshopPanel != null)
        {
            m_WorkshopButtonBack.clicked += CloseWorkshop;
            m_WorkshopPanel.style.display = DisplayStyle.None;
        }

        m_ArtifactInventoryContainer = root.Q<VisualElement>("ArtifactInventoryContainer");
        if (m_ArtifactInventoryContainer == null)
        {
            Debug.LogError("ArtifactInventoryContainer not found in GameUI.uxml! Please ensure it's added.");
        }


        m_MinigameShufflePanel = root.Q<VisualElement>("MinigameShufflePanel");
        if(m_MinigameShufflePanel != null)
        {
            m_ShuffleMinigameName = m_MinigameShufflePanel.Q<Label>("ShuffleMinigameName");
            m_MinigameShufflePanel.style.display = DisplayStyle.None;
        }

        m_MinigameRulesPanel = root.Q<VisualElement>("MinigameRulesPanel");
        if(m_MinigameRulesPanel != null)
        {
            m_RulesText = m_MinigameRulesPanel.Q<Label>("RulesText");
            m_StartMinigameButton = m_MinigameRulesPanel.Q<Button>("StartMinigameButton");
            m_StartMinigameButton.clicked += OnStartMinigameFromRules;
            m_MinigameRulesPanel.style.display = DisplayStyle.None;
        }
        
        PopulateMinigameRules();


        m_PauseButton = root.Q<Button>("PauseButton");
        m_PauseMenuPanel = root.Q<VisualElement>("PauseMenuPanel");
        m_ResumeButton = root.Q<Button>("ResumeButton");
        m_MainMenuButton = root.Q<Button>("MainMenuButton");

        if (m_PauseMenuPanel != null)
        {
            m_PauseButton.clicked += TogglePauseGame;
            m_ResumeButton.clicked += TogglePauseGame;
            
            m_MainMenuButton.clicked += OnPauseMenuWithdraw;
            
            m_PauseMenuPanel.style.display = DisplayStyle.None; 
        }


        TicTacToeController = GetComponent<TicTacToeController>();
        if (TicTacToeController != null) TicTacToeController.Init(root);
        
        RouletteController = GetComponent<RouletteController>();
        if (RouletteController != null) RouletteController.Init(root);

        SlotMachineController = GetComponent<SlotMachineController>();
        if (SlotMachineController != null) SlotMachineController.Init(root);

        CrapsController = GetComponent<CrapsController>();
        if (CrapsController != null) CrapsController.Init(root);

        BaccaratController = GetComponent<BaccaratController>();
        if (BaccaratController != null) BaccaratController.Init(root);
        
        BlackjackController = GetComponent<BlackjackController>();
        if (BlackjackController != null) BlackjackController.Init(root);
        
        SicBoController = GetComponent<SicBoController>();
        if (SicBoController != null) SicBoController.Init(root);
        
        PickTheSafeController = GetComponent<PickTheSafeController>();
        if (PickTheSafeController != null) PickTheSafeController.Init(root);
        
        RiskBarController = GetComponent<RiskBarController>();
        if (RiskBarController != null) RiskBarController.Init(root);

        m_PotionStatusContainer = root.Q<VisualElement>("PotionStatusContainer");
        m_InitialBoardWidth = BoardManager.Width;
        m_InitialBoardHeight = BoardManager.Height;

        m_DialoguePanel = root.Q<VisualElement>("DialoguePanel");
        if (m_DialoguePanel != null)
        {
            m_DialogueSpeakerLabel = root.Q<Label>("DialogueSpeakerLabel");
            m_DialogueTextLabel = root.Q<Label>("DialogueTextLabel");
            
            m_DialoguePanel.RegisterCallback<MouseDownEvent>(evt => CloseNPCDialogue());
            m_DialoguePanel.style.display = DisplayStyle.None; 
        }

        m_IntroPanel = root.Q<VisualElement>("IntroPanel");
        if (m_IntroPanel != null)
        {
            if (m_FoodLabel != null) m_FoodLabel.style.display = DisplayStyle.None;
            if (m_ObsessionLabel != null) m_ObsessionLabel.style.display = DisplayStyle.None;
            if (m_MoneyLabel != null) m_MoneyLabel.style.display = DisplayStyle.None;

            StartCoroutine(DelayedIntroStart());
        }
        else
        {
            StartNewGame();
        }

        m_BossBattlePanel = root.Q<VisualElement>("BossBattlePanel");
        if (m_BossBattlePanel != null)
        {
            m_BossHealthContainer = m_BossBattlePanel.Q<VisualElement>("BossHealthContainer");
            m_BossHealthFill = m_BossBattlePanel.Q<VisualElement>("BossHealthFill");
            m_DamageTextLabel = m_BossBattlePanel.Q<Label>("DamageText");
            
            m_BossBattlePanel.style.display = DisplayStyle.None;
        }

    }

    private void ShowPostRunThought()
    {
        if (m_ThoughtPanel == null) 
        {
            GoToMainMenu();
            return;
        }

        if (m_PostRunThoughts.Count > 0 && m_ThoughtText != null)
        {
            string randomThought = m_PostRunThoughts[Random.Range(0, m_PostRunThoughts.Count)];
            m_ThoughtText.text = randomThought;
        }

        m_ThoughtPanel.style.display = DisplayStyle.Flex;
        m_ThoughtPanel.BringToFront();
    }
    private void RefillBatQuestions()
    {
        if (BatQuestionProfile != null && BatQuestionProfile.Questions != null)
        {
            m_AvailableBatQuestions = new List<BatQuestionEntry>(BatQuestionProfile.Questions);
        }
        else
        {
            m_AvailableBatQuestions = new List<BatQuestionEntry>();
        }
    }

    private void ScheduleBatSpawn()
    {
        m_CurrentLevelTurnCount = 0;
        m_BatSpawnedThisLevel = false;
        m_BatSpawnTargetTurn = Random.Range(10, 26);
        Debug.Log($"Bat scheduled to spawn at turn: {m_BatSpawnTargetTurn}");
    }

    private bool IsPlayerNearExit(int maxDistance)
    {
        if (PlayerController == null || BoardManager == null) return false;
        
        Vector2Int playerPos = PlayerController.Cell;
        Vector2Int exitPos = BoardManager.ExitCoord;
        
        // Calculate Manhattan distance
        int distance = Mathf.Abs(playerPos.x - exitPos.x) + Mathf.Abs(playerPos.y - exitPos.y);
        
        return distance <= maxDistance;
    }

    public void ShowBatDialogue()
    {
        if (m_BatPanel == null) return;
        
        if (BatQuestionProfile == null || BatQuestionProfile.Questions == null || BatQuestionProfile.Questions.Count == 0)
        {
            Debug.LogWarning("Bat Question Profile is missing or empty in GameManager!");
            return;
        }

        if (m_CurrentBatQuestion == null)
        {
            if (m_AvailableBatQuestions.Count == 0) RefillBatQuestions();
            
            if (m_AvailableBatQuestions.Count > 0)
            {
                int index = Random.Range(0, m_AvailableBatQuestions.Count);
                m_CurrentBatQuestion = m_AvailableBatQuestions[index];
                m_AvailableBatQuestions.RemoveAt(index);
            }
        }

        if (m_CurrentBatQuestion != null)
        {
            if (m_CurrentLevel == 1) {
                m_BatQuestionLabel.text = batQuestionIntroduction;
                m_BatButtonPositive.text = "Got it";
                
                m_BatButtonNegative.style.display = DisplayStyle.None;
                m_BatButtonPositive.style.display = DisplayStyle.Flex; 
            } else {
                string label_text = batQuestionPrefix + m_CurrentBatQuestion.QuestionText;
                m_BatQuestionLabel.text = label_text;
                m_BatButtonPositive.text = m_CurrentBatQuestion.OptionPositiveText;
                m_BatButtonNegative.text = m_CurrentBatQuestion.OptionNegativeText;

                m_BatButtonNegative.style.display = DisplayStyle.Flex;
                m_BatButtonPositive.style.display = DisplayStyle.Flex;
            }
        }
        
        m_IsMinigameActive = true; 

        m_BatPanel.style.display = DisplayStyle.Flex;
    }

    private IEnumerator SpawnBatRoutine(bool immediateSpawn = false)
    {
        m_BatSpawnedThisLevel = true;
        
        // Use zero delay for immediate spawns (level 1 proximity trigger), otherwise use normal delay
        float delay = immediateSpawn ? 0f : BatSpawnDelay;
        yield return new WaitForSeconds(delay);

        if (PlayerController == null) yield break;

        Vector3 playerPos = PlayerController.transform.position;
        float angle = Random.Range(0f, 360f);
        Vector3 spawnOffset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * 15f; 
        Vector3 startPos = playerPos + spawnOffset;
        Vector3 targetPos = playerPos + new Vector3(0, 2f, 0); 

        m_IsMinigameActive = true; 
        m_BatInstance.Spawn(startPos, targetPos);
        
        if (m_AvailableBatQuestions.Count == 0)
        {
            RefillBatQuestions();
        }

        if (m_AvailableBatQuestions.Count > 0)
        {
            int index = Random.Range(0, m_AvailableBatQuestions.Count);
            m_CurrentBatQuestion = m_AvailableBatQuestions[index];
            m_AvailableBatQuestions.RemoveAt(index);
        }
    }

    private void OnBatAnswer(bool isPositive)
    {
        m_BatPanel.style.display = DisplayStyle.None;
        
        if(m_CurrentBatQuestion != null)
        {
            if (isPositive) ApplyPersonaModification(m_CurrentBatQuestion.PositiveOutcome);
            else ApplyPersonaModification(m_CurrentBatQuestion.NegativeOutcome);
        }
        
        m_CurrentBatQuestion = null;

        if(m_BatInstance != null && PlayerController != null)
        {
            Vector3 exitDirection = (m_BatInstance.transform.position - PlayerController.transform.position).normalized;
            Vector3 exitPos = m_BatInstance.transform.position + (exitDirection * 20f);
            m_BatInstance.Leave(exitPos);
        }

        m_IsMinigameActive = false; 
    }

    private void ApplyPersonaModification(PersonaStatModifiers modifiers)
    {
        if (m_SelectedCharacter == null || m_SelectedCharacter.LinkedPersona == null) return;
        
        PersonaProfile persona = m_SelectedCharacter.LinkedPersona;

        float monsterAggressionModifier = modifiers.MonsterAggression * PersonaModificationAggression;
        float coinCollectionModifier = modifiers.CoinCollection * PersonaModificationAggression;
        float healthPickupThresholdModifier = modifiers.HealthPickupThreshold * PersonaModificationAggression / 2.0f;
        float gamblingMechanicUsageModifier = modifiers.GamblingMechanicUsage * PersonaModificationAggression;
        float riskSliderBetModifier = modifiers.RiskSliderBet * PersonaModificationAggression;
        float coinObsessionGainModifier = modifiers.CoinObsessionGain * PersonaModificationAggression;

        persona.monsterAggressionMultiplier = Mathf.Clamp(persona.monsterAggressionMultiplier + monsterAggressionModifier, 0.0f, 2.0f);
        persona.coinCollectionMultiplier = Mathf.Clamp(persona.coinCollectionMultiplier + coinCollectionModifier, 0.0f, 2.0f);
        persona.healthPickupThreshold = Mathf.Clamp01(persona.healthPickupThreshold + healthPickupThresholdModifier);
        persona.gamblingMechanicUsage = Mathf.Clamp(persona.gamblingMechanicUsage + gamblingMechanicUsageModifier, 0.0f, 1.0f);
        persona.riskSliderBetMultiplier = Mathf.Clamp(persona.riskSliderBetMultiplier + riskSliderBetModifier, 0.0f, 2.0f);
        persona.coinObsessionGainMultiplier = Mathf.Clamp(persona.coinObsessionGainMultiplier + coinObsessionGainModifier, 0.0f, 2.0f);

        Debug.Log($"Persona Profile Updated by Bat Interaction: " +
              $"MonstAggr={persona.monsterAggressionMultiplier:F2}(added {monsterAggressionModifier:F2}), " +
              $"CoinMult={persona.coinCollectionMultiplier:F2}(added {coinCollectionModifier:F2}), " +
              $"HealthPickupThresh={persona.healthPickupThreshold:F2}(added {healthPickupThresholdModifier:F2}), " +
              $"GambleUsage={persona.gamblingMechanicUsage:F2}(added {gamblingMechanicUsageModifier:F2}), " +
              $"RiskBetMult={persona.riskSliderBetMultiplier:F2}(added {riskSliderBetModifier:F2}), " +
              $"CoinObsessionGainMult={persona.coinObsessionGainMultiplier:F2}(added {coinObsessionGainModifier:F2})");
    }

    private void OnNextIntroClicked()
    {
        m_CurrentIntroIndex++;

        if (m_CurrentIntroIndex < m_IntroStory.Count)
        {
            DisplayTextWithTypewriterEffect(m_IntroStory[m_CurrentIntroIndex]);
        }
        else
        {
            m_IntroPanel.style.display = DisplayStyle.None;

            if (m_FoodLabel != null) m_FoodLabel.style.display = DisplayStyle.Flex;
            if (m_ObsessionLabel != null) m_ObsessionLabel.style.display = DisplayStyle.Flex;
            if (m_MoneyLabel != null) m_MoneyLabel.style.display = DisplayStyle.Flex;

            StartNewGame();
        }
    }
    
    private void OnSkipIntroClicked()
    {
        if (m_TypewriterCoroutine != null)
            StopCoroutine(m_TypewriterCoroutine);

        m_IntroPanel.style.display = DisplayStyle.None;

        if (m_FoodLabel != null) m_FoodLabel.style.display = DisplayStyle.Flex;
        if (m_ObsessionLabel != null) m_ObsessionLabel.style.display = DisplayStyle.Flex;
        if (m_MoneyLabel != null) m_MoneyLabel.style.display = DisplayStyle.Flex;

        StartNewGame();
    }

    private Coroutine m_TypewriterCoroutine;
    private IEnumerator TypewriterCoroutine(string fullText)
    {
        if (m_IntroText == null) yield break;

        m_IntroText.text = "";
        m_NextIntroButton?.SetEnabled(false);

        foreach (char c in fullText)
        {
            m_IntroText.text += c;
            yield return new WaitForSeconds(0.02f);
        }

        m_NextIntroButton?.SetEnabled(true);
    }

    private void DisplayTextWithTypewriterEffect(string fullText)
    {
        if (m_TypewriterCoroutine != null)
            StopCoroutine(m_TypewriterCoroutine);
        m_TypewriterCoroutine = StartCoroutine(TypewriterCoroutine(fullText));
    }

    private IEnumerator DelayedIntroStart()
    {
        yield return null;
        yield return new WaitForSeconds(0.1f);

        if (AudioManager.Instance != null && AudioManager.Instance.IntroTheme != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.IntroTheme);
        }

        if (m_IntroPanel != null)
        {
            m_IntroPanel.style.display = DisplayStyle.Flex;
            m_IntroPanel.pickingMode = PickingMode.Position;
            m_IntroPanel.BringToFront();

            if (m_FoodLabel != null) m_FoodLabel.style.display = DisplayStyle.None;
            if (m_ObsessionLabel != null) m_ObsessionLabel.style.display = DisplayStyle.None;
            if (m_MoneyLabel != null) m_MoneyLabel.style.display = DisplayStyle.None;
            if (m_GameOverPanel != null) m_GameOverPanel.style.display = DisplayStyle.None;

            m_CurrentIntroIndex = 0;
            if (m_IntroText == null) m_IntroText = m_IntroPanel.Q<Label>("IntroText");
            if (m_NextIntroButton == null) m_NextIntroButton = m_IntroPanel.Q<Button>("NextIntroButton");
            if (m_SkipIntroButton == null) m_SkipIntroButton = m_IntroPanel.Q<Button>("SkipIntroButton");

            if (m_SkipIntroButton != null)
            {
                m_SkipIntroButton.clicked -= OnSkipIntroClicked;
                m_SkipIntroButton.clicked += OnSkipIntroClicked;
            }

            if (m_NextIntroButton != null)
            {
                try { m_NextIntroButton.clicked -= OnNextIntroClicked; } catch { }
                m_NextIntroButton.clicked += OnNextIntroClicked;
                m_NextIntroButton.SetEnabled(false);
            }

            if (m_IntroText != null)
            {
                DisplayTextWithTypewriterEffect(m_IntroStory[m_CurrentIntroIndex]);
            }
        }
        else
        {
            StartNewGame();
        }
    }

    private void PopulateMinigameRules()
    {
        m_MinigameRules.Add(0, "TIC-TAC-TOE\n\nGet three 'X's in a row, column, or diagonal to win. You play first.");
        m_MinigameRules.Add(1, "ROULETTE\n\nBet on Red, Black, or a Dozen (1-12, 13-24, 25-36). If it lands on 0 (Green), you'll get another shot!");
        m_MinigameRules.Add(2, "SLOT MACHINE\n\nPull the lever! Match three symbols to win. Different symbols have different payouts.");
        m_MinigameRules.Add(3, "CRAPS\n\nBet on the outcome of two dice:\n- UNDER 7 (2-6)\n- EQUAL TO 7\n- OVER 7 (8-12)\n'Equal to 7' has a higher payout.");
        m_MinigameRules.Add(4, "BACCARAT\n\nBet on whose hand (Player or Banker) will be closest to nine wins. If the total exceeds nine, only the second digit of the total is counted (for example, if the total is 15, the hand value is 5).");
        m_MinigameRules.Add(5, "BLACKJACK\n\nGet closer to 21 than the dealer without going over. 'HIT' to take a card, 'STAND' to keep your hand. Aces can be 1 or 11.");
        m_MinigameRules.Add(6, "SIC BO\n\nBet on the outcome of three dice:\n- SMALL (Total 4-10)\n- BIG (Total 11-17)\n- ANY TRIPLE (e.g., 2-2-2)\n- SPECIFIC TRIPLE (e.g., 4-4-4)\nHigher payouts for riskier bets.");
        m_MinigameRules.Add(7, "PICK THE SAFE\n\nChoose one of the three safes. One contains a big prize and the other 2 have nothing inside. Good luck!");
        m_MinigameRules.Add(8, "RISK BAR\n\nSet your desired payout. A smaller 'win zone' gives a bigger reward. Press 'STOP' when the marker is in the green zone to win.");
    }

    void Update()
    {
        if (m_IsGamePaused || m_IsMinigameActive)
        {
            return;
        }

        bool hasObsessionImmunityArtifact = m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.ObsessionReduction2xPerPhase && false);

        float currentObsessionRate = m_PassiveObsessionRate;
        if (currentObsessionRate < 0)
        {
            currentObsessionRate *= m_obsessionRateModifier;
        }

        if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.ObsessionCurse))
        {
            currentObsessionRate *= 1.5f; 
        }

        if (!hasObsessionImmunityArtifact)
        {
            m_ObsessionAmount += currentObsessionRate * Time.deltaTime;
        }

        m_ObsessionAmount = Mathf.Max(0f, m_ObsessionAmount);
        UpdateObsessionUI();

        CheckWarningConditions();

        m_blinkTimer += Time.deltaTime;
        bool isBlinkVisible = (m_blinkTimer % (BlinkInterval * 2)) < BlinkInterval;

        if (m_FoodWarningLabel != null)
        {
            if (m_isFoodWarningActive) m_FoodWarningLabel.style.visibility = isBlinkVisible ? Visibility.Visible : Visibility.Hidden;
            else m_FoodWarningLabel.style.visibility = Visibility.Hidden;
        }

        if (m_ObsessionWarningLabel != null)
        {
            if (m_isObsessionWarningActive) m_ObsessionWarningLabel.style.visibility = isBlinkVisible ? Visibility.Visible : Visibility.Hidden;
            else m_ObsessionWarningLabel.style.visibility = Visibility.Hidden;
        }

        if (m_isObsessionWarningActive && !m_IsGamePaused && !m_IsMinigameActive && !m_IsGameOver)
        {
            m_AlarmTimer -= Time.deltaTime;
            if (m_AlarmTimer <= 0f)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.ObsessionAlarm);
                }
            m_AlarmTimer = 10f; 
            }
        }
    }

    private void CheckWarningConditions()
    {
        m_isFoodWarningActive = (m_FoodAmount < 20);
        m_isObsessionWarningActive = (m_ObsessionAmount > 80f);
        
        if (m_isFoodWarningActive && m_isObsessionWarningActive && !m_HasHitCriticalStatus)
        {
            m_HasHitCriticalStatus = true;
        }
    }

    private void CheckGameOverConditions()
    {
        if (m_GameOverPanel.style.display == DisplayStyle.Flex) return;

        if (m_FoodAmount <= 0 || m_ObsessionAmount >= 100f)
        {
            PlayerController.GameOver();
            StartCoroutine(ShowFinalScreen(false));
        }
    }

    private IEnumerator ShowFinalScreen(bool isWithdrawal)
    {
        if (isWithdrawal)
        {
            PlayerPrefs.SetInt("PersistentMoney", m_MoneyAmount);
            PlayerPrefs.Save();
        }
        else
        {
            PlayerPrefs.SetInt("PersistentMoney", 0);
            PlayerPrefs.Save();
        }

        m_IsGameOver = true;
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.GameOverTheme);
        }

        if (m_FoodLabel != null) m_FoodLabel.style.display = DisplayStyle.None;
        if (m_ObsessionLabel != null) m_ObsessionLabel.style.display = DisplayStyle.None;
        if (m_MoneyLabel != null) m_MoneyLabel.style.display = DisplayStyle.None;
        
        if (m_FoodWarningLabel != null) m_FoodWarningLabel.style.visibility = Visibility.Hidden;
        if (m_ObsessionWarningLabel != null) m_ObsessionWarningLabel.style.visibility = Visibility.Hidden;
        
        m_GameOverPanel.BringToFront();
        m_GameOverPanel.style.display = DisplayStyle.Flex;
        m_GameOverPanel.style.opacity = 0f;
        
        if (m_FinalMoneyLabel != null) m_FinalMoneyLabel.style.display = DisplayStyle.None;
        if (m_FinalMoneyMessage != null) m_FinalMoneyMessage.style.display = DisplayStyle.None;
        if (m_GameOverMainMenuButton != null) m_GameOverMainMenuButton.style.display = DisplayStyle.None; 

        float duration = 2.0f; 
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            m_GameOverPanel.style.opacity = Mathf.Lerp(0f, 1f, elapsed / duration);
            yield return null;
        }
        m_GameOverPanel.style.opacity = 1f;

        string headerMessage = isWithdrawal ? "ADVENTURE RETIRED" : "GAME OVER";
        m_GameOverMessage.text = headerMessage;
        m_GameOverMessage.style.display = DisplayStyle.Flex;
        
        if (m_FinalMoneyLabel != null)
        {
            m_FinalMoneyLabel.text = $"FINAL MONEY: {m_MoneyAmount}";
            m_FinalMoneyLabel.style.display = DisplayStyle.Flex;
        }
        
        if (m_FinalMoneyMessage != null)
        {
            string moneyMessage;
            if (m_MoneyAmount == 0) moneyMessage = "The house took everything. You left with nothing but dust.";
            else if (m_MoneyAmount <= 100) moneyMessage = "You managed to save a few coins, but barely enough to rebuild.";
            else moneyMessage = "A true champion! You walk away rich, beating the odds.";
            
            m_FinalMoneyMessage.text = moneyMessage;
            m_FinalMoneyMessage.style.display = DisplayStyle.Flex;
        }
        
        m_GameOverMessage.text += $"\n\nSurvived {m_CurrentLevel} days";

        if (m_GameOverMainMenuButton != null)
        {
            m_GameOverMainMenuButton.style.display = DisplayStyle.Flex; 
            m_GameOverMainMenuButton.clicked -= GoToMainMenu;
            m_GameOverMainMenuButton.clicked -= ShowPostRunThought;
            m_GameOverMainMenuButton.clicked += ShowPostRunThought;
        }
    }

    private IEnumerator ShowInstantEffectUI(string message, float duration)
    {
        if (PotionStatusItemTemplate == null) yield break;

        VisualElement statusInstance = PotionStatusItemTemplate.Instantiate();
        m_PotionStatusContainer.Add(statusInstance);

        Label effectLabel = statusInstance.Q<Label>("PotionEffectLabel");
        Label timerLabel = statusInstance.Q<Label>("PotionTimerLabel");

        if (effectLabel != null) effectLabel.text = message;
        if (timerLabel != null) timerLabel.text = "Instant Effect";

        float timer = duration;
        while (timer > 0)
        {
            timer -= Time.unscaledDeltaTime;
            yield return null;
        }

        m_PotionStatusContainer.Remove(statusInstance);
    }
    
    private int GetPotionPriority(PotionObject.PotionType type)
    {
        switch (type)
        {
            case PotionObject.PotionType.DoubleObsessionReduction: return 1; 
            case PotionObject.PotionType.TripleGains: return 2;
            case PotionObject.PotionType.DoubleGains: return 2;
            default: return 3;
        }
    }

    public List<PotionObject> GetPotionsToSpawn()
    {
        List<PotionObject> potentialPotions = new List<PotionObject>();

        if (m_CurrentLevel >= 3 && (m_FoodAmount < 15 || m_MoneyAmount < 15) && DoubleGainsPotionPrefab != null)
            potentialPotions.Add(DoubleGainsPotionPrefab);
        if (m_CurrentLevel >= 3 && (m_FoodAmount < 10 || m_MoneyAmount < 10) && TripleGainsPotionPrefab != null)
            potentialPotions.Add(TripleGainsPotionPrefab);
        if (m_ObsessionAmount > 85f && DoubleObsessionReductionPotionPrefab != null)
            potentialPotions.Add(DoubleObsessionReductionPotionPrefab);
        if (m_CurrentLevel >= 3 && m_FoodAmount > MaxLife * 0.75f && CutLifeHalfPotionPrefab != null)
            potentialPotions.Add(CutLifeHalfPotionPrefab);
        if (m_MoneyAmount > 500 && CutMoneyHalfPotionPrefab != null)
            potentialPotions.Add(CutMoneyHalfPotionPrefab);
        if (m_ObsessionAmount > 80f && m_FoodAmount < 20 && CutObsessionHalfPotionPrefab != null)
            potentialPotions.Add(CutObsessionHalfPotionPrefab);
        if (s_EnemiesToSpawn >= 7 && ClearEnemiesPotionPrefab != null)
            potentialPotions.Add(ClearEnemiesPotionPrefab);

        List<PotionObject> potionsToSpawn = new List<PotionObject>();

        if (potentialPotions.Count == 0) return potionsToSpawn; 

        if (m_activeTimedBuffs.Count > 0)
        {
            for (int i = potentialPotions.Count - 1; i >= 0; i--)
            {
                PotionObject.PotionType prefabType = potentialPotions[i].potionType;
                if (m_activeTimedBuffs.Contains(prefabType))
                {
                    potentialPotions.RemoveAt(i);
                }
            }
        }

        if (potentialPotions.Count == 0) return potionsToSpawn; 
        
        potentialPotions.Sort((a, b) => GetPotionPriority(a.potionType).CompareTo(GetPotionPriority(b.potionType)));

        int countToSpawn = (potentialPotions.Count >= 3) ? 2 : 1;

        for (int i = 0; i < countToSpawn && i < potentialPotions.Count; i++)
        {
            potionsToSpawn.Add(potentialPotions[i]);
        }

        return potionsToSpawn;
    }
    
    public void ApplyPotionEffect(PotionObject.PotionType type)
    {
        const float instantEffectDuration = 15f;

        switch (type)
        {
            case PotionObject.PotionType.DoubleGains:
                StartCoroutine(StartGainBuff(type, 2, Random.Range(30f, 90f)));
                break;
                
            case PotionObject.PotionType.TripleGains:
                StartCoroutine(StartGainBuff(type, 3, Random.Range(10f, 40f)));
                break;
                
            case PotionObject.PotionType.DoubleObsessionReduction:
                StartCoroutine(StartObsessionBuff(type, 2.0f, Random.Range(30f, 90f)));
                break;
                
            case PotionObject.PotionType.CutLifeHalf:
                ChangeFood(-m_FoodAmount / 2);
                StartCoroutine(ShowInstantEffectUI("Life Halved!", instantEffectDuration));
                break;
                
            case PotionObject.PotionType.CutMoneyHalf:
                ChangeMoney(-m_MoneyAmount / 2);
                StartCoroutine(ShowInstantEffectUI("Money Halved!", instantEffectDuration));
                break;
                
            case PotionObject.PotionType.CutObsessionHalf:
                ChangeObsession(-m_ObsessionAmount / 2);
                StartCoroutine(ShowInstantEffectUI("Obsession Halved!", instantEffectDuration));
                break;
                
            case PotionObject.PotionType.ClearEnemies:
                s_EnemiesToSpawn = 0;
                Debug.Log("Enemy counter for this phase was reset!");
                
                if (BoardManager != null) BoardManager.ClearAllEnemies();
                
                StartCoroutine(ShowInstantEffectUI("Enemies Cleared!", instantEffectDuration));
                break;
        }
    }

    private IEnumerator StartGainBuff(PotionObject.PotionType potionType, int multiplier, float duration)
    {
        if (PotionStatusItemTemplate == null) yield break;

        m_activeTimedBuffs.Add(potionType);

        VisualElement statusInstance = PotionStatusItemTemplate.Instantiate();
        m_PotionStatusContainer.Add(statusInstance);

        Label effectLabel = statusInstance.Q<Label>("PotionEffectLabel");
        Label timerLabel = statusInstance.Q<Label>("PotionTimerLabel");
        
        if(effectLabel != null) effectLabel.text = (multiplier == 2) ? "Double Gains!" : "Triple Gains!";
        
        int gainAmount = (multiplier == 2) ? 1 : 2;
        m_gainMultiplier += gainAmount;

        float timer = duration;
        while (timer > 0)
        {
            timer -= Time.unscaledDeltaTime;
            if (timerLabel != null) timerLabel.text = string.Format("{0:D1}:{1:D2}", (int)timer / 60, (int)timer % 60);
            yield return null;
        }

        m_gainMultiplier -= gainAmount;
        
        m_activeTimedBuffs.Remove(potionType);
        m_PotionStatusContainer.Remove(statusInstance);
    }

    private IEnumerator StartObsessionBuff(PotionObject.PotionType potionType, float modifier, float duration)
    {
        if (PotionStatusItemTemplate == null) yield break;

        m_activeTimedBuffs.Add(potionType);

        VisualElement statusInstance = PotionStatusItemTemplate.Instantiate();
        m_PotionStatusContainer.Add(statusInstance);

        Label effectLabel = statusInstance.Q<Label>("PotionEffectLabel");
        Label timerLabel = statusInstance.Q<Label>("PotionTimerLabel");

        if(effectLabel != null) effectLabel.text = "Double Obsession Reduction!";
        
        float obsessionBonus = modifier - 1.0f; 
        m_obsessionRateModifier += obsessionBonus;

        float timer = duration;
        while (timer > 0)
        {
            timer -= Time.unscaledDeltaTime;
            if (timerLabel != null) timerLabel.text = string.Format("{0:D1}:{1:D2}", (int)timer / 60, (int)timer % 60);
            yield return null;
        }

        m_obsessionRateModifier -= obsessionBonus;
        m_activeTimedBuffs.Remove(potionType);
        m_PotionStatusContainer.Remove(statusInstance);
    }

    void UpdateObsessionUI()
    {
        if (m_ObsessionLabel != null)
        {
            m_ObsessionLabel.text = "Obsession : " + m_ObsessionAmount.ToString("F1");
            float minThreshold = 50f;
            float maxThreshold = 80f;
            float opacity = Mathf.InverseLerp(minThreshold, maxThreshold, m_ObsessionAmount);
            m_ObsessionLabel.style.opacity = opacity;
        }
    }

    public void ChangeObsession(float amount)
    {
        m_ObsessionAmount += amount;
        m_ObsessionAmount = Mathf.Max(0f, m_ObsessionAmount);
        UpdateObsessionUI();
        CheckGameOverConditions();
    }

    void OnTurnHappen()
    {
        ChangeFood(-1);

        if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.GoldenTouch))
        {
            ChangeMoney(1);
        }

        if (!m_BatSpawnedThisLevel && !m_IsMinigameActive && !m_BossEventTriggered)
        {
            m_CurrentLevelTurnCount++;
            
            // Force bat spawn in level 1 if player is within 4 squares of exit
            if (m_CurrentLevel == 1 && IsPlayerNearExit(2))
            {
                if (BatPrefab != null && BatQuestionProfile != null && BatQuestionProfile.Questions.Count > 0)
                {
                    Debug.Log("Player near exit in level 1 - forcing bat spawn with zero delay");
                    StartCoroutine(SpawnBatRoutine(true));
                }
            }
            else if (m_CurrentLevelTurnCount >= m_BatSpawnTargetTurn)
            {
                if (BatPrefab != null && BatQuestionProfile != null && BatQuestionProfile.Questions.Count > 0)
                {
                    StartCoroutine(SpawnBatRoutine());
                }
            }
        }
    }

public void ChangeFood(int amount)
    {
        if (amount < 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.GlassCannon))
            {
                amount *= 2; 
            }

        }

        else if (amount > 0) 
        {
            amount *= m_gainMultiplier;
        }

        m_FoodAmount += amount;

        bool preventBelowOne = m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.PreventLifeBelowOne);
        if (preventBelowOne && m_FoodAmount < 1) m_FoodAmount = 1;
        
        if (m_FoodLabel != null) m_FoodLabel.text = "Life : " + m_FoodAmount;
        
        CheckGameOverConditions();
    }
    
    public void ChangeMoney(int amount)
    {
        if (amount > 0)
        {
            amount *= m_gainMultiplier;

            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.ObsessionCurse)) 
                amount *= 2;

            bool has1_5 = m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.MoneyMultiplier1_5);
            bool has2_5 = m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.MoneyMultiplier2_5);

            if (has2_5) amount = Mathf.CeilToInt(amount * 2.5f);
            else if (has1_5) amount = Mathf.CeilToInt(amount * 1.5f);
        }

        m_MoneyAmount += amount;
        m_MoneyAmount = Mathf.Max(0, m_MoneyAmount);

        if (amount > 0)
        {
            float obsessionRelief = amount * 0.05f; 
            ChangeObsession(-obsessionRelief);
        }

        if (m_MoneyLabel != null) m_MoneyLabel.text = "Money : " + m_MoneyAmount;
        
        if (m_MoneyAmount >= MoneyForBossSpawn && !m_BossEventTriggered)
        {
            m_BossEventTriggered = true; 
        
            StartCoroutine(ShowInstantEffectUI("THE GUARDIAN AWAITS...", 4.0f));
        }
    }

    private void TogglePauseGame()
    {
        if (!m_IsGamePaused && m_IsMinigameActive) return;
        
        m_IsGamePaused = !m_IsGamePaused;

        if (m_IsGamePaused)
        {
            Time.timeScale = 0f;
            m_PauseMenuPanel.style.display = DisplayStyle.Flex;
            m_IsMinigameActive = true;
        }
        else
        {
            Time.timeScale = 1f;
            m_PauseMenuPanel.style.display = DisplayStyle.None;
            m_IsMinigameActive = false;
        }
    }

    private void OnPauseMenuWithdraw()
    {
        TogglePauseGame();
        
        StartCoroutine(ShowFinalScreen(true));
    }

    private void GoToMainMenu()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
        }
        Time.timeScale = 1f;
        m_IsGamePaused = false;
        s_EnemiesToSpawn = 0;
        SceneManager.LoadScene(MainMenuSceneName);
    }
    
    public void StartMinigameSequence(int minigameIndex, bool forceWin)
    {
        m_PendingMinigameIndex = minigameIndex;
        m_PendingForceWin = forceWin;

        StartCoroutine(MinigameShuffleRoutine(minigameIndex));
    }

    private IEnumerator MinigameShuffleRoutine(int finalIndex)
    {
        m_MinigameShufflePanel.style.display = DisplayStyle.Flex;
        m_MinigameRulesPanel.style.display = DisplayStyle.None;
        m_IsMinigameActive = true; 

        float shuffleTime = 3.0f;
        float elapsed = 0f;
        float tick = 0.1f;
        int currentIndex = 0;

        while (elapsed < shuffleTime)
        {
            currentIndex = Random.Range(0, m_MinigameNames.Count);
            m_ShuffleMinigameName.text = m_MinigameNames[currentIndex];
            
            yield return new WaitForSeconds(tick);
            elapsed += tick;
            
            if (elapsed > shuffleTime * 0.7f) tick = 0.2f;
            if (elapsed > shuffleTime * 0.9f) tick = 0.4f;
        }

        m_ShuffleMinigameName.text = m_MinigameNames[finalIndex];
        
        yield return new WaitForSeconds(1.5f); 

        m_MinigameShufflePanel.style.display = DisplayStyle.None;
        
        m_RulesText.text = m_MinigameRules[finalIndex];
        m_MinigameRulesPanel.style.display = DisplayStyle.Flex;
    }

    private void OnStartMinigameFromRules()
    {
        m_MinigameRulesPanel.style.display = DisplayStyle.None;
        m_IsMinigameActive = true;

        bool finalForceWin = m_PendingForceWin;
        
        if (!finalForceWin)
        {
            if (Random.value < m_PityWinChance)
            {
                finalForceWin = true;
                Debug.Log($"Pity System Activated! Chance was: {m_PityWinChance * 100}%");
            }
        }

        switch (m_PendingMinigameIndex)
        {
            case 0: StartTicTacToeMinigame(finalForceWin); break;
            case 1: StartRouletteMinigame(finalForceWin); break;
            case 2: StartSlotMachineMinigame(finalForceWin); break;
            case 3: StartCrapsMinigame(finalForceWin); break;
            case 4: StartBaccaratMinigame(finalForceWin); break;
            case 5: StartBlackjackMinigame(finalForceWin); break;
            case 6: StartSicBoMinigame(finalForceWin); break;
            case 7: StartPickTheSafeMinigame(finalForceWin); break;
            case 8: StartRiskBarMinigame(finalForceWin); break;
        }
    }

    private void TrackMinigameResult(int lifeChange, int moneyChange)
    {
        if (moneyChange >= 50) m_WonBigPrizeFlag = true;

        if (lifeChange > 0 || moneyChange > 0)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.MinigameWin);
            }
            
            m_MinigameWinsCount++;
            m_ConsecutiveWins++;
            m_ConsecutiveLosses = 0;

            m_PityWinChance = 0.0f;
        }
        else if (lifeChange < 0)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.MinigameLose);
            }
            
            m_MinigameLossesCount++;
            m_ConsecutiveLosses++;
            m_ConsecutiveWins = 0;
            
            if (m_MinigameLossesCount == 1) m_HasLostFirstMinigame = true;

            s_EnemiesToSpawn += m_ConsecutiveLosses*2;
            Debug.Log($"Loss #{m_ConsecutiveLosses}: Adding {m_ConsecutiveLosses} enemies. Total pending: {s_EnemiesToSpawn}");

            m_PityWinChance += 0.10f;
        }
        else
        {
            m_ConsecutiveWins = 0;
            m_ConsecutiveLosses = 0;
        }
    }

    public void StartTicTacToeMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        TicTacToeController.StartGame(forceWin);
    }

    public void StartRouletteMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        RouletteController.StartGame(forceWin);
    }

    public void StartSlotMachineMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        SlotMachineController.StartGame(forceWin);
    }
    
    public void StartCrapsMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        CrapsController.StartGame(forceWin);
    }

    public void StartBaccaratMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        BaccaratController.StartGame(forceWin);
    }

    public void StartBlackjackMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        BlackjackController.StartGame(forceWin);
    }

    public void StartSicBoMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        SicBoController.StartGame(forceWin);
    }

    public void StartPickTheSafeMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        PickTheSafeController.StartGame(forceWin);
    }

    public void StartRiskBarMinigame(bool forceWin = false)
    {
        m_IsMinigameActive = true;
        RiskBarController.StartGame(forceWin);
    }

    public void EndTicTacToeMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndRouletteMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndSlotMachineMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndCrapsMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndBaccaratMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndBlackjackMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndSicBoMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndPickTheSafeMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    public void EndRiskBarMinigame(int lifeChange, float obsessionChange, int moneyChange)
    {
        TrackMinigameResult(lifeChange, moneyChange); 
        if (lifeChange != 0) ChangeFood(lifeChange);
        if (obsessionChange != 0) ChangeObsession(obsessionChange);
        if (moneyChange != 0)
        {
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin) && moneyChange > 0) moneyChange *= 2;
            ChangeMoney(moneyChange);
        }
        m_IsMinigameActive = false;
    }

    private void RefillMinigameList()
    {
        m_AvailableMinigameIndices.Clear();
        for (int i = 0; i < TOTAL_MINIGAMES; i++)
        {
            if (m_CurrentLevel == 1)
            {
                if (i == 0 || i == 1 || i == 5 || i == 8) continue;
            }
            m_AvailableMinigameIndices.Add(i);
        }
    }
    
    public int GetRandomMinigameIndex()
    {
        if (m_AvailableMinigameIndices.Count == 0) RefillMinigameList();

        int listIndex = Random.Range(0, m_AvailableMinigameIndices.Count);
        int minigameIndex = m_AvailableMinigameIndices[listIndex];
        m_AvailableMinigameIndices.RemoveAt(listIndex);
        return minigameIndex;
    }

    public void NewLevel()
    {
        ScheduleBatSpawn();

        m_IsMinigameActive = false; 

        if (m_BossEventTriggered)
        {
            LoadBossArena();
            return;
        }
        
        m_CurrentLevel++;
        RefreshShopInventory();
        m_PassiveObsessionRate += 0.05f;

        if (m_CurrentLevel > 1) m_HasPassedLevelOne = true;

        if (m_CurrentLevel == 2)
        {
            if (!m_AvailableMinigameIndices.Contains(0)) m_AvailableMinigameIndices.Add(0);
            if (!m_AvailableMinigameIndices.Contains(1)) m_AvailableMinigameIndices.Add(1);
            if (!m_AvailableMinigameIndices.Contains(5)) m_AvailableMinigameIndices.Add(5);
            if (!m_AvailableMinigameIndices.Contains(8)) m_AvailableMinigameIndices.Add(8);
        }
        
        ApplyArtifactEffectsForNewLevel();

        BoardManager.Clean();

        int newWidth = m_InitialBoardWidth + m_CurrentLevel - 1;
        int newHeight = m_InitialBoardHeight + m_CurrentLevel - 1;

        BoardManager.Init(newWidth, newHeight, m_CurrentLevel);

        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
    }

    private void LoadBossArena()
    {
        BoardManager.Clean();

        if (AudioManager.Instance != null && AudioManager.Instance.BossTheme != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.BossTheme);
        }

        int arenaSize = 10;
        BoardManager.InitBossLevel(arenaSize, arenaSize, BossPrefab);

        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
    
        StartCoroutine(ShowInstantEffectUI("FINISH IT.", 3.0f));
    }

    private void ApplyArtifactEffectsForNewLevel()
    {
        int restoreCount = m_activeArtifacts.FindAll(a => a.artifactType == ArtifactObject.ArtifactType.Restore15EachLevel).Count;
        for (int i = 0; i < restoreCount; i++) ChangeFood(15);

        int obsessionReductionCount = m_activeArtifacts.FindAll(a => a.artifactType == ArtifactObject.ArtifactType.ObsessionReduction2xPerPhase).Count;
        for (int i = 0; i < obsessionReductionCount; i++)
        {
            float reduction = Mathf.Abs(m_PassiveObsessionRate) * 2f;
            ChangeObsession(-reduction);
        }

        UpdateArtifactInventoryUI();
    }
    
    public void StartNewGame()
    {
        m_IsGameOver = false;
        m_PityWinChance = 0.0f;
        ScheduleBatSpawn();

        string currentCharacterName = CharacterSelectionManager.SelectedCharacterDataName;
        string lastPlayedCharacter = PlayerPrefs.GetString("LastPlayedCharacterName", "");

        if (!string.IsNullOrEmpty(lastPlayedCharacter) && currentCharacterName != lastPlayedCharacter)
        {
            Debug.Log($"Character changed from {lastPlayedCharacter} to {currentCharacterName}. Resetting run.");
            ResetPersistentGameData();
        }

        PlayerPrefs.SetString("LastPlayedCharacterName", currentCharacterName);
        PlayerPrefs.Save();
        int savedRuns = PlayerPrefs.GetInt("TotalGameAttempts", 0);
        savedRuns++;
        PlayerPrefs.SetInt("TotalGameAttempts", savedRuns);
        PlayerPrefs.Save();

        m_TotalGameAttempts = savedRuns;
        
        Debug.Log($"Game Attempt #{m_TotalGameAttempts}");
        
        if (m_TotalGameAttempts >= SpawnDecreaseFinish)
        {
            m_SpawnRateMultiplier = SpawnRateMinimum;
            Debug.Log($"Spawn rate reduced to minimum {m_SpawnRateMultiplier * 100}% for attempts {m_TotalGameAttempts}");
        }
        else if (m_TotalGameAttempts >= SpawnDecreaseStart && m_TotalGameAttempts < SpawnDecreaseFinish)
        {
            m_SpawnRateMultiplier = 1.0f - (m_TotalGameAttempts - SpawnDecreaseStart) / (float)(SpawnDecreaseFinish - SpawnDecreaseStart) * (1.0f - SpawnRateMinimum);
            Debug.Log($"Spawn rate adjusted to {m_SpawnRateMultiplier * 100}% for attempts {m_TotalGameAttempts}");
        } 
        else
        {
            m_SpawnRateMultiplier = 1.0f;
        }
        
        RefillBatQuestions();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.DungeonTheme);
        }

        if (m_BatPanel != null) m_BatPanel.style.display = DisplayStyle.None;
        if (m_BatInstance != null) m_BatInstance.gameObject.SetActive(false);

        if (m_GameOverPanel != null) m_GameOverPanel.style.display = DisplayStyle.None;
        if(m_PauseMenuPanel != null) m_PauseMenuPanel.style.display = DisplayStyle.None;
        if (m_MinigameShufflePanel != null) m_MinigameShufflePanel.style.display = DisplayStyle.None;
        if (m_MinigameRulesPanel != null) m_MinigameRulesPanel.style.display = DisplayStyle.None;
        if (m_NextLevelPanel != null) m_NextLevelPanel.style.display = DisplayStyle.None;
        if (m_WorkshopPanel != null) m_WorkshopPanel.style.display = DisplayStyle.None;

        m_IsGamePaused = false;
        m_IsMinigameActive = false; 
        Time.timeScale = 1f;
        m_PassiveObsessionRate = 0.5f;

        StopAllCoroutines(); 
        if (m_PotionStatusContainer != null) m_PotionStatusContainer.Clear();
        
        m_activeTimedBuffs.Clear(); 
        m_activeArtifacts.Clear();
        m_maxLifeBonus = 0;
        
        m_gainMultiplier = 1;
        m_obsessionRateModifier = 1.0f;

        if (AvailableCharacters != null && PlayerController != null)
        {
            string selectedAssetFileName = CharacterSelectionManager.SelectedCharacterDataName; 
            m_SelectedCharacter = AvailableCharacters.Find(c => c != null && c.name == selectedAssetFileName);

            if (m_SelectedCharacter == null && AvailableCharacters.Count > 0 && AvailableCharacters[0] != null)
            {
                m_SelectedCharacter = AvailableCharacters[0];
            }

            if (m_SelectedCharacter != null) PlayerController.ApplyCharacterAppearance(m_SelectedCharacter);
        }

        m_CurrentLevel = 1;
        m_FoodAmount = 100;
        m_FoodLabel.text = "Life : " + m_FoodAmount;

        m_ObsessionAmount = 0f;
        UpdateObsessionUI();
        
        m_MoneyAmount = PlayerPrefs.GetInt("PersistentMoney", 0);

        m_MoneyLabel.text = "Money : " + m_MoneyAmount;
        m_isFoodWarningActive = false;
        m_isObsessionWarningActive = false;
        
        if (m_FoodWarningLabel != null) m_FoodWarningLabel.style.visibility = Visibility.Hidden;
        if (m_ObsessionWarningLabel != null) m_ObsessionWarningLabel.style.visibility = Visibility.Hidden;
        CheckWarningConditions();

        BoardManager.Clean();
        BoardManager.Init(m_InitialBoardWidth, m_InitialBoardHeight, m_CurrentLevel);

        RefreshShopInventory();

        PlayerController.Init();
        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
        
        RefillMinigameList();
        s_EnemiesToSpawn = 0;
        
        UpdateArtifactInventoryUI();

        m_MinigameWinsCount = 0;
        m_MinigameLossesCount = 0;
        m_ConsecutiveWins = 0;
        m_ConsecutiveLosses = 0;
        m_ArtifactsPurchasedCount = 0;
        m_HasPassedLevelOne = false;
        m_HasHitCriticalStatus = false;
        m_HasLostFirstMinigame = false;
        m_WonBigPrizeFlag = false;

        if (m_NextLevelWorkshopButton != null)
        {
            m_NextLevelWorkshopButton.style.display = DisplayStyle.Flex; 
        }

        if (m_NextLevelLabel != null)
        {
            m_NextLevelLabel.text = "Are you ready to go to the next level and find unexplored treasures, or do you want to withdraw from the adventure?";
        }

        if (m_NextLevelButtonYes != null)
        {
            m_NextLevelButtonYes.clicked -= StartFutileAttack; 
            m_NextLevelButtonYes.clicked -= OnNextLevelConfirm;
            m_NextLevelButtonYes.clicked += OnNextLevelConfirm;
            m_NextLevelButtonYes.text = "Next Level";
        }

        if (m_NextLevelButtonNo != null)
        {
            m_NextLevelButtonNo.clicked -= ChooseTrueEnding;
            m_NextLevelButtonNo.clicked -= OnNextLevelCancel;
            m_NextLevelButtonNo.clicked += OnNextLevelCancel;
            m_NextLevelButtonNo.text = "Withdraw";
        }

    }

    public void ShowTreasureConfirmation(int cost, TreasureObject chest)
    {
        m_CurrentChest = chest;
        cost = Mathf.RoundToInt(cost * 0.7f);
        m_CurrentTreasureCost = cost;
        
        m_TreasureStatusLabel.text = $"Do you want to open the treasure?\nCost: {cost} Money";
        m_TreasurePanel.style.display = DisplayStyle.Flex;
        m_IsMinigameActive = true; 
    }

    private void OnTreasureCancel()
    {
        m_TreasurePanel.style.display = DisplayStyle.None;
        m_IsMinigameActive = false;
        m_CurrentChest = null;
    }

    private void OnTreasureConfirm()
    {
        if (m_MoneyAmount >= m_CurrentTreasureCost)
        {
            if (AudioManager.Instance != null) 
            AudioManager.Instance.PlaySFX(AudioManager.Instance.ChestOpen);
            ChangeMoney(-m_CurrentTreasureCost);
            m_TreasurePanel.style.display = DisplayStyle.None;
            
            m_CurrentChest.OpenTreasure();
            
        }
        else
        {
            m_TreasureStatusLabel.text = "You don't have enough money!";
            Invoke(nameof(OnTreasureCancel), 1.5f);
        }
    }

    public void ShowNextLevelConfirmation()
    {
        m_NextLevelLabel.text = "Are you ready to go to the next phase and find new unexplored treasures, or do you want to withdraw from the adventure?";
        m_NextLevelPanel.style.display = DisplayStyle.Flex;
        m_IsMinigameActive = true;
    }

    private void OnNextLevelConfirm()
    {
        m_NextLevelPanel.style.display = DisplayStyle.None;
        NewLevel(); 
    }

    private void OnNextLevelCancel()
    {
        m_NextLevelPanel.style.display = DisplayStyle.None;
        int encounters = PlayerPrefs.GetInt(BOSS_ENCOUNTER_KEY, 0);

        if (encounters >= 3)
        {
            StartCoroutine(ShowTrueEndingScreen());
        }
        else
        {
            StartCoroutine(ShowFinalScreen(true)); 
        }
    }

    public void OpenWorkshop()
    {
        m_NextLevelPanel.style.display = DisplayStyle.None;
        m_WorkshopPanel.style.display = DisplayStyle.Flex;
        PopulateWorkshop();
        m_IsMinigameActive = true; 
    }

    public void CloseWorkshop()
    {
        m_WorkshopPanel.style.display = DisplayStyle.None;
        m_NextLevelPanel.style.display = DisplayStyle.Flex;
        m_IsMinigameActive = true; 
    }

private void RefreshShopInventory()
    {
        m_CurrentShopInventory.Clear();

        List<ArtifactObject> allPotentialItems = new List<ArtifactObject>();
        allPotentialItems.Add(Restore15EachLevelArtifactPrefab);
        allPotentialItems.Add(MoneyMultiplier1_5ArtifactPrefab);
        allPotentialItems.Add(MoneyMultiplier2_5ArtifactPrefab);
        allPotentialItems.Add(DoubleDamageArtifactPrefab);
        allPotentialItems.Add(ObsessionReduction2xPerPhaseArtifactPrefab);
        allPotentialItems.Add(DoubleGainsOnMinigameWinArtifactPrefab);
        allPotentialItems.Add(PreventLifeBelowOneArtifactPrefab);

        if (MysteryArtifactPrefabs != null)
        {
            allPotentialItems.AddRange(MysteryArtifactPrefabs);
        }

        List<ArtifactObject> candidates = new List<ArtifactObject>();
        
        foreach(var item in allPotentialItems)
        {
            if (item == null) continue;
            if (m_activeArtifacts.Exists(a => a.artifactType == item.artifactType)) continue;
            if (candidates.Exists(c => c.artifactType == item.artifactType)) continue;
            candidates.Add(item);
        }

        for (int i = 0; i < ShopSlots; i++)
        {
            if (candidates.Count == 0) break;
            int randomIndex = Random.Range(0, candidates.Count);
            m_CurrentShopInventory.Add(candidates[randomIndex]);
            candidates.RemoveAt(randomIndex);
        }

        int totalAttempts = PlayerPrefs.GetInt("TotalGameAttempts", 1);
        int bossEncounters = PlayerPrefs.GetInt(BOSS_ENCOUNTER_KEY, 0);

        if (totalAttempts >= 2 || bossEncounters >= 1)
        {
            if (!m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.BossTalisman))
            {
                if (BossTalismanPrefab != null) m_CurrentShopInventory.Add(BossTalismanPrefab);
            }
        }
    }
    
    private void PopulateWorkshop()
    {
        m_WorkshopItemsContainer.Clear();
        m_WorkshopMoneyLabel.text = "Money: " + m_MoneyAmount;
        
        if (WorkshopItemTemplate == null) return;

        foreach (var artifactPrefab in m_CurrentShopInventory)
        {
            if (artifactPrefab == null) continue;

            if (m_activeArtifacts.Exists(a => a.artifactType == artifactPrefab.artifactType)) continue;

            VisualElement itemInstance = WorkshopItemTemplate.Instantiate();

            VisualElement spriteElement = itemInstance.Q<VisualElement>("ArtifactSprite");
            if (spriteElement != null && artifactPrefab.spriteTexture != null)
                spriteElement.style.backgroundImage = new StyleBackground(artifactPrefab.spriteTexture);

            string displayName;
            string displayDesc;
            
            int totalAttempts = PlayerPrefs.GetInt("TotalGameAttempts", 1);
            bool isKnown = PlayerPrefs.GetInt("ArtifactKnown_" + artifactPrefab.artifactID, 0) == 1;

            if (!artifactPrefab.isMysteryItem || (isKnown && totalAttempts > 1))
            {
                displayName = artifactPrefab.trueName;
                displayDesc = artifactPrefab.trueDescription;
            }
            else
            {
                displayName = artifactPrefab.visibleName;
                displayDesc = artifactPrefab.unknownDescription;
            }

            itemInstance.Q<Label>("ArtifactName").text = displayName;
            itemInstance.Q<Label>("ArtifactDescription").text = displayDesc;

            float currentMultiplier = ShopPriceMultiplier;
            
            if (m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DiscountCard))
            {
                currentMultiplier *= 0.8f;
            }

            int finalCost = (artifactPrefab.artifactType == ArtifactObject.ArtifactType.BossTalisman) 
                            ? artifactPrefab.cost 
                            : Mathf.RoundToInt(artifactPrefab.cost * currentMultiplier);
            
            itemInstance.Q<Label>("ArtifactCost").text = "Cost: " + finalCost + " Money";

            Button buyButton = itemInstance.Q<Button>("BuyButton");
            
            buyButton.clicked += () => PurchaseArtifact(artifactPrefab, finalCost);
            
            if (m_MoneyAmount < finalCost)
            {
                buyButton.SetEnabled(false);
                buyButton.text = "BUY"; 
                buyButton.style.backgroundColor = new StyleColor(new Color(0.5f, 0.5f, 0.5f)); 
            }

            m_WorkshopItemsContainer.Add(itemInstance);
        }
    }

    public void PurchaseArtifact(ArtifactObject artifactPrefab, int cost)
    {
        if (m_MoneyAmount >= cost)
        {
            if (AudioManager.Instance != null) 
                AudioManager.Instance.PlaySFX(AudioManager.Instance.ShopBuy);
            
            ChangeMoney(-cost);
            m_activeArtifacts.Add(artifactPrefab);
            m_ArtifactsPurchasedCount++;

            if (artifactPrefab.isMysteryItem)
            {
                PlayerPrefs.SetInt("ArtifactKnown_" + artifactPrefab.artifactID, 1);
                PlayerPrefs.Save();
            }

            if (artifactPrefab.artifactType != ArtifactObject.ArtifactType.BossTalisman)
            {
                m_CurrentInflationMultiplier += PriceInflationPerPurchase;
            }
            
            PopulateWorkshop();
            UpdateArtifactInventoryUI(); 
        }
    }
    
    private void ApplyPermanentArtifactEffect(ArtifactObject artifact)
    {
        if (artifact.artifactType == ArtifactObject.ArtifactType.HPPerLevel)
        {
            m_maxLifeBonus += 10;
            m_FoodAmount = Mathf.Min(m_FoodAmount, MaxLife); 
            m_FoodLabel.text = "Life : " + m_FoodAmount; 
        }
    }

private void UpdateArtifactInventoryUI()
    {
        if (m_ArtifactInventoryContainer == null || ArtifactStatusItemTemplate == null) return;
        m_ArtifactInventoryContainer.Clear();

        foreach (var artifact in m_activeArtifacts)
        {
            VisualElement statusInstance = ArtifactStatusItemTemplate.Instantiate();
            
            string name = artifact.trueName; 

            switch (artifact.artifactType)
            {
                case ArtifactObject.ArtifactType.Restore15EachLevel: name += " (+15 Life/Level)"; break;
                case ArtifactObject.ArtifactType.MoneyMultiplier1_5: name += " (Money x1.5)"; break;
                case ArtifactObject.ArtifactType.MoneyMultiplier2_5: name += " (Money x2.5)"; break;
                case ArtifactObject.ArtifactType.DoubleDamage: name += " (Dmg x2)"; break;
                case ArtifactObject.ArtifactType.ObsessionReduction2xPerPhase: name += " (Obsession Relief x2)"; break;
                case ArtifactObject.ArtifactType.DoubleGainsOnMinigameWin: name += " (Minigame x2)"; break;
                case ArtifactObject.ArtifactType.PreventLifeBelowOne: name += " (Guardian Angel)"; break;
                
                case ArtifactObject.ArtifactType.LuckyCharm: name += " (Luck Up)"; break;
                case ArtifactObject.ArtifactType.GoldenTouch: name += " (Gold Walk)"; break;
                case ArtifactObject.ArtifactType.ObsessionCurse: name += " (Curse of Greed)"; break;
                case ArtifactObject.ArtifactType.GlassCannon: name += " (Glass Cannon)"; break;
                case ArtifactObject.ArtifactType.LifeDrainer: name += " (Blood Stone)"; break;
                case ArtifactObject.ArtifactType.DiscountCard: name += " (VIP)"; break;
            }

            statusInstance.Q<Label>("ArtifactStatusName").text = name;
            m_ArtifactInventoryContainer.Add(statusInstance);
        }
    }

    public float GetDamageMultiplier()
    {
        return m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.DoubleDamage) ? 2.0f : 1.0f;
    }

    public void StartNPCDialogue(NPC npc)
    {
        if (m_DialoguePanel == null || m_DialoguePanel.style.display == DisplayStyle.Flex) return;

        m_CurrentNPC = npc;
        m_IsMinigameActive = true; 

        string dialogueText = GetDialogueForNPC(npc.DialogueData);

        m_DialogueSpeakerLabel.text = npc.DialogueData.NpcName;
        m_DialogueTextLabel.text = dialogueText;
        m_DialoguePanel.style.display = DisplayStyle.Flex; 
    }
    
    private void CloseNPCDialogue()
    {
        if (m_DialoguePanel == null || m_DialoguePanel.style.display == DisplayStyle.None) return;

        m_DialoguePanel.style.display = DisplayStyle.None;
        m_IsMinigameActive = false; 
        m_CurrentNPC = null;
    }
    
    private bool HasDialogues(List<string> dialogues)
    {
        return dialogues != null && dialogues.Count > 0;
    }
    
    private string GetDialogueForNPC(NPCDialogueData dialogueData)
    {
        List<string> potentialDialogues = null;
        
        if (m_CurrentLevel == 1 && HasDialogues(dialogueData.Level1Dialogues))
        {
            potentialDialogues = dialogueData.Level1Dialogues;
        }
        else
        {
            if (m_ConsecutiveLosses >= 2 && HasDialogues(dialogueData.TwoConsecutiveLosses))
            {
                potentialDialogues = dialogueData.TwoConsecutiveLosses;
                m_ConsecutiveLosses = 0; 
            }
            else if (m_ConsecutiveWins >= 2 && HasDialogues(dialogueData.TwoConsecutiveWins))
            {
                potentialDialogues = dialogueData.TwoConsecutiveWins;
                m_ConsecutiveWins = 0; 
            }
            else if (m_WonBigPrizeFlag && HasDialogues(dialogueData.WonBigPrize))
            {
                potentialDialogues = dialogueData.WonBigPrize;
                m_WonBigPrizeFlag = false; 
            }
            else if (m_HasLostFirstMinigame && HasDialogues(dialogueData.FirstMinigameLoss))
            {
                potentialDialogues = dialogueData.FirstMinigameLoss;
                m_HasLostFirstMinigame = false; 
            }
            else if (m_MinigameWinsCount == 2 && HasDialogues(dialogueData.SecondMinigameWin))
            {
                potentialDialogues = dialogueData.SecondMinigameWin;
            }
            else if (m_ArtifactsPurchasedCount >= 2 && HasDialogues(dialogueData.PurchasedTwoOrMoreArtifacts))
            {
                potentialDialogues = dialogueData.PurchasedTwoOrMoreArtifacts;
            }
            else if (m_ArtifactsPurchasedCount == 1 && HasDialogues(dialogueData.PurchasedOneArtifact))
            {
                potentialDialogues = dialogueData.PurchasedOneArtifact;
            }
            else if (m_CurrentLevel > 7 && HasDialogues(dialogueData.PassedLevel7))
            {
                potentialDialogues = dialogueData.PassedLevel7;
            }
            else if (m_HasHitCriticalStatus && HasDialogues(dialogueData.CriticalStatusHit))
            {
                potentialDialogues = dialogueData.CriticalStatusHit;
            }
            else if (m_HasPassedLevelOne && HasDialogues(dialogueData.AfterLevel1Win))
            {
                potentialDialogues = dialogueData.AfterLevel1Win;
                m_HasPassedLevelOne = false; 
            }
            
            if (potentialDialogues == null || potentialDialogues.Count == 0)
            {
                float lifeRatio = (float)CurrentLife / MaxLife;
                float obsessionRatio = CurrentObsession / 100f; 

                if (lifeRatio > 0.75f && obsessionRatio < 0.2f && HasDialogues(dialogueData.GoodProgressDialogues))
                    potentialDialogues = dialogueData.GoodProgressDialogues;
                else if ((lifeRatio < 0.25f || obsessionRatio > 0.8f) && HasDialogues(dialogueData.BadProgressDialogues))
                    potentialDialogues = dialogueData.BadProgressDialogues;
                else
                    potentialDialogues = dialogueData.NeutralProgressDialogues;
            }
        }
        
        if (potentialDialogues != null && potentialDialogues.Count > 0)
        {
            int randomIndex = Random.Range(0, potentialDialogues.Count);
            return potentialDialogues[randomIndex];
        }

        return "Hello. I have nothing useful to say right now."; 
    }

    public void StartBossSequence(BossObject boss)
    {
        m_IsMinigameActive = true; 

        bool hasTalisman = m_activeArtifacts.Exists(a => a.artifactType == ArtifactObject.ArtifactType.BossTalisman);
        
        string bossDialogue = "";
        
        if (hasTalisman)
        {
            bossDialogue = "You hold the Truth Mirror... Very well. The curse cannot hold one who sees clearly. Be gone, rich soul. But remember what you leave behind.";
        }
        else
        {
            bossDialogue = "You accumulated wealth, but you lack the vision to leave. The dungeon claims you.";
            boss.PlayAttackAnimation(); 
        }

        if (m_DialoguePanel != null)
        {
            m_DialoguePanel.style.display = DisplayStyle.Flex;
            if (m_DialogueSpeakerLabel != null) m_DialogueSpeakerLabel.text = "THE GUARDIAN";
            if (m_DialogueTextLabel != null) m_DialogueTextLabel.text = bossDialogue;

            m_DialoguePanel.UnregisterCallback<MouseDownEvent>(evt => CloseNPCDialogue());
            m_DialoguePanel.RegisterCallback<MouseDownEvent>(evt => EndBossSequence(hasTalisman));
        }
    }

    private void EndBossSequence(bool hasTalisman)
    {
        if (m_DialoguePanel != null) m_DialoguePanel.style.display = DisplayStyle.None;

        if (hasTalisman)
        {
            ShowFinalChoiceDialogue();
        }
        else
        {
            if(PlayerController != null) PlayerController.PlayTakeDamageAnimation();
            
            int encounters = PlayerPrefs.GetInt(BOSS_ENCOUNTER_KEY, 0);
            if (encounters == 0)
            {
                PlayerPrefs.SetInt(BOSS_ENCOUNTER_KEY, 1);
                PlayerPrefs.Save();
            }

            m_GameOverMessage.text = "YOU ARE NOT READY";
            m_FinalMoneyMessage.text = "The Guardian strikes you down.\nOnly those who possess the Truth Mirror may stand a chance.";
            StartCoroutine(ShowFinalScreen(false));
        }
    }

    private void ShowFinalChoiceDialogue()
    {
        m_NextLevelPanel.style.display = DisplayStyle.Flex;
        
        m_NextLevelLabel.text = "You hold the Truth Mirror.\nThe Guardian pauses, waiting for your move.\n\nWill you end this by force?";
        
        if (m_NextLevelWorkshopButton != null)
        {
            m_NextLevelWorkshopButton.style.display = DisplayStyle.None;
        }

        m_NextLevelButtonYes.text = "ATTACK";
        m_NextLevelButtonYes.clicked -= OnNextLevelConfirm;
        m_NextLevelButtonYes.clicked -= StartFutileAttack;
        m_NextLevelButtonYes.clicked += StartFutileAttack;

        m_NextLevelButtonNo.text = "WITHDRAW";
        m_NextLevelButtonNo.clicked -= OnNextLevelCancel;
        m_NextLevelButtonNo.clicked -= ChooseTrueEnding;
        m_NextLevelButtonNo.clicked += ChooseTrueEnding;
        
        m_IsMinigameActive = true;
    }

    private void StartFutileAttack()
    {
        m_NextLevelPanel.style.display = DisplayStyle.None;
        StartCoroutine(ShowBossFightSequence());
    }

    private void ChooseTrueEnding()
    {
        if (m_NextLevelPanel != null) m_NextLevelPanel.style.display = DisplayStyle.None;
        StartCoroutine(ShowTrueEndingScreen());
    }

private IEnumerator ShowBossFightSequence()
    {
        BossObject boss = FindFirstObjectByType<BossObject>();
        Transform bossTransform = (boss != null) ? boss.transform : null;
        Vector3 originalPos = (bossTransform != null) ? bossTransform.position : Vector3.zero;
        SpriteRenderer bossSprite = (boss != null) ? boss.GetComponentInChildren<SpriteRenderer>() : null;

        int currentStrength = PlayerPrefs.GetInt(HERO_STRENGTH_KEY, 1);
        int damageDealt = currentStrength * Random.Range(500, 999); 
        
        if (m_BossBattlePanel != null)
        {
            m_BossBattlePanel.style.display = DisplayStyle.Flex;
            if (m_DamageTextLabel != null) m_DamageTextLabel.text = damageDealt.ToString();
            
            if (m_BossHealthFill != null) m_BossHealthFill.style.width = Length.Percent(100); 
        }

        float elapsed = 0f;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.MinigameWin);

        while (elapsed < BossShakeDuration)
        {
            elapsed += Time.deltaTime;
            
            if (bossTransform != null)
            {
                float x = Random.Range(-1f, 1f) * BossShakeIntensity;
                float y = Random.Range(-1f, 1f) * BossShakeIntensity;
                bossTransform.position = originalPos + new Vector3(x, y, 0);
                
                Vector3 screenPos = Camera.main.WorldToScreenPoint(bossTransform.position + new Vector3(0, HealthBarYOffset, 0));
                
                float uiX = screenPos.x;
                float uiY = Screen.height - screenPos.y;

                if (m_BossHealthContainer != null)
                {
                    m_BossHealthContainer.style.left = uiX - 35;
                    m_BossHealthContainer.style.top = uiY;
                }

                if (m_DamageTextLabel != null)
                {
                    m_DamageTextLabel.style.left = uiX; 
                    m_DamageTextLabel.style.top = uiY + 20;
                }
            }

            if (bossSprite != null)
            {
                bossSprite.color = (elapsed % 0.1f > 0.05f) ? Color.red : Color.white;
            }

            if (m_BossHealthFill != null)
            {
                float percent = Mathf.Lerp(100f, 80f, elapsed / BossShakeDuration);
                m_BossHealthFill.style.width = Length.Percent(percent);
            }

            yield return null;
        }

        if (bossTransform != null) bossTransform.position = originalPos;
        if (bossSprite != null) bossSprite.color = Color.white;
        if (m_BossBattlePanel != null) m_BossBattlePanel.style.display = DisplayStyle.None;

        yield return new WaitForSeconds(1.0f);

        PlayerPrefs.SetInt(HERO_STRENGTH_KEY, currentStrength + 1);
        PlayerPrefs.Save();

        if(PlayerController != null) PlayerController.PlayTakeDamageAnimation();

        m_GameOverMessage.text = "IT IS USELESS";
        string failMessage = $"You dealt {damageDealt} DAMAGE.\nThe Guardian didn't even flinch.\n\nViolence is not the answer.";
        m_FinalMoneyMessage.text = failMessage;
        StartCoroutine(ShowFinalScreen(false));
    }

    private IEnumerator ShowTrueEndingScreen()
    {
        Debug.Log("WIN: Lancement de la séquence de victoire.");

        m_IsGameOver = true;

        if (m_BossBattlePanel != null) m_BossBattlePanel.style.display = DisplayStyle.None;
        if (m_NextLevelPanel != null) m_NextLevelPanel.style.display = DisplayStyle.None;
        if (m_WorkshopPanel != null) m_WorkshopPanel.style.display = DisplayStyle.None;
        if (m_DialoguePanel != null) m_DialoguePanel.style.display = DisplayStyle.None;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.TrueEndingMusic);
        }

        PlayerPrefs.SetInt("PersistentMoney", 0);
        PlayerPrefs.Save();
        if (m_GameOverPanel != null)
        {
            m_GameOverPanel.BringToFront();
            m_GameOverPanel.style.display = DisplayStyle.Flex;
            m_GameOverPanel.style.opacity = 0f;

            if (m_GameOverMessage != null) 
                m_GameOverMessage.text = "FREEDOM";

            if (m_FinalMoneyLabel != null) 
                m_FinalMoneyLabel.style.display = DisplayStyle.None;

            if (m_FinalMoneyMessage != null)
            {
                m_FinalMoneyMessage.text = "The Mirror reveals your true reflection.\nNot a hero, but a soul trapped by the gamble.\n\n" + 
                            "You realize the dungeon is not a challenge to beat,\nbut a trap to escape.\n\n" + 
                            "The only way to win is to stop playing.\n\n" + 
                            "You walk away.\n\nYOU WIN.";
                m_FinalMoneyMessage.style.display = DisplayStyle.Flex;
            }

            if (m_GameOverMainMenuButton != null)
            {
                m_GameOverMainMenuButton.style.display = DisplayStyle.Flex;
                m_GameOverMainMenuButton.text = "Leave the Dungeon";
                m_GameOverMainMenuButton.clicked -= GoToMainMenu;
                m_GameOverMainMenuButton.clicked -= ShowPostRunThought;
                m_GameOverMainMenuButton.clicked += GoToMainMenu;
            }

            float duration = 2.0f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                m_GameOverPanel.style.opacity = Mathf.Lerp(0f, 1f, elapsed / duration);
                yield return null;
            }
            m_GameOverPanel.style.opacity = 1f;
        }
        else
        {
            yield return new WaitForSeconds(10.0f);
            GoToMainMenu();
        }
    }
}