using System.Collections.Generic;
using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event Action<GameState> OnStateChanged;

    public enum GameState
    {
        RealWorld_Desk,
        RealWorld_Bed,
        Dream1_Room,
        Dream1_LivingRoom,
        Dream1_Violin,
        FalseAwake_Exam,
        Dream2_LivingRoom,
        Dream2_Room,
        Awake_RealWorld,
        RealWorld_Exam,
        GameEnd
    }

    [Header("State")]
    public GameState CurrentState;

    [Header("External References")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private TVRemoteController tvRemoteController;
    [SerializeField] private float violinDurationSeconds = 60f;

    public GameJSONData currentData;

    private bool hasFood;
    private bool hasDream1Key;
    private bool hasNotes;
    private bool hasDream2Key;
    private bool dream1IntroSeen;
    private bool dream1LivingRoomSeen;
    private bool dream2PromptShown;
    private bool isWaitingForSceneClick;
    private bool waitingForGlobalTransitionAfterViolin;
    private float violinTimer;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        Screen.SetResolution(640, 360, FullScreenMode.Windowed);

        TextAsset jsonTextFile = Resources.Load<TextAsset>("GameData");
        if (jsonTextFile != null)
        {
            currentData = JsonUtility.FromJson<GameJSONData>(jsonTextFile.text);
            Debug.Log("JSON Basariyla yuklendi. Fake soru sayisi: " + currentData.fakeExamQuestions.Length);
        }
        else
        {
            Debug.LogError("HATA: Resources klasorunde GameData.json bulunamadi.");
        }

        if (dialogueManager == null)
        {
            dialogueManager = FindFirstObjectByType<DialogueManager>();
        }

        if (tvRemoteController == null)
        {
            tvRemoteController = FindFirstObjectByType<TVRemoteController>();
        }

        if (tvRemoteController != null)
        {
            tvRemoteController.OnChannelChanged += HandleChannelChanged;
        }
    }

    private void OnDestroy()
    {
        if (tvRemoteController != null)
        {
            tvRemoteController.OnChannelChanged -= HandleChannelChanged;
        }
    }

    private void Start()
    {
        UpdateState(GameState.RealWorld_Desk);
    }

    private void Update()
    {
        if (CurrentState == GameState.Dream1_Violin && violinTimer > 0f)
        {
            violinTimer -= Time.deltaTime;
            if (violinTimer <= 0f && !waitingForGlobalTransitionAfterViolin)
            {
                waitingForGlobalTransitionAfterViolin = true;
                dialogueManager?.ShowSingleLine("Neler oluyor?!", null);
                isWaitingForSceneClick = true;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            bool dialogueConsumed = dialogueManager != null && dialogueManager.OnGlobalAdvanceClick();

            if (!dialogueConsumed && !IsPointerOverClickable())
            {
                ProcessGlobalClick();
            }

            dialogueManager?.MarkInteraction();
        }
    }

    public void UpdateState(GameState newState)
    {
        CurrentState = newState;
        isWaitingForSceneClick = false;
        OnStateChanged?.Invoke(CurrentState);

        Debug.Log(">>> YENI SAHNE/DURUM: " + CurrentState + " <<<");
        EnterState(newState);

        if (newState == GameState.FalseAwake_Exam)
        {
            ExamManager.StartExam(true);
        }

        if (newState == GameState.RealWorld_Exam)
        {
            ExamManager.StartExam(false);
        }

        if (newState == GameState.GameEnd)
        {
            ShowFinalScore();
        }
    }

    private void EnterState(GameState state)
    {
        switch (state)
        {
            case GameState.RealWorld_Desk:
                dialogueManager?.ShowSingleLine("Çizge çalışmak ne kadar da yorucu aklım çok karışık yatsam iyi olacak.", null);
                isWaitingForSceneClick = true;
                break;

            case GameState.RealWorld_Bed:
                dialogueManager?.ShowSingleLine("Biraz sonra kalkıcam derken...", null);
                isWaitingForSceneClick = true;
                break;

            case GameState.Dream1_Room:
                if (!dream1IntroSeen)
                {
                    dialogueManager?.StartDialogue(new List<string>
                    {
                        "Neler oluyor? Nasıl eski evimize geldim?",
                        "Salonda birileri var mı acaba?"
                    }, null);
                    dream1IntroSeen = true;
                }
                break;

            case GameState.Dream1_LivingRoom:
                if (!dream1LivingRoomSeen)
                {
                    dialogueManager?.ShowSingleLine("Salatalık ve havuç var, Kumpir bunlara bayılır.", null);
                    dream1LivingRoomSeen = true;
                }
                break;

            case GameState.Dream1_Violin:
                violinTimer = violinDurationSeconds;
                waitingForGlobalTransitionAfterViolin = false;
                break;

            case GameState.FalseAwake_Exam:
                dialogueManager?.ShowSingleLine("Eyvah sinav! Cizge kurami sorulari...", null);
                break;

            case GameState.Dream2_LivingRoom:
                dream2PromptShown = false;
                if (tvRemoteController != null)
                {
                    tvRemoteController.ResetChannel();
                    tvRemoteController.ExitTVMode();
                }
                break;

            case GameState.Awake_RealWorld:
                dialogueManager?.StartDialogue(new List<string>
                {
                    "Sinava yetismem lazim!",
                    "Sinava girmek icin ekrana tiklayin."
                }, null);
                isWaitingForSceneClick = true;
                break;

            case GameState.RealWorld_Exam:
                dialogueManager?.ShowSingleLine("Ben bu sorulari ruyamda cozmustum.", null);
                break;
        }
    }

    public void ProcessClick(ItemId clickedObjectID)
    {
        dialogueManager?.MarkInteraction();

        switch (CurrentState)
        {
            case GameState.RealWorld_Desk:
                if (IsObject(clickedObjectID, ItemId.Homework, ItemId.Desk, ItemId.Screen))
                {
                    UpdateState(GameState.RealWorld_Bed);
                }
                break;

            case GameState.RealWorld_Bed:
                if (IsObject(clickedObjectID, ItemId.Bed, ItemId.Pillow))
                {
                    UpdateState(GameState.Dream1_Room);
                }
                break;

            case GameState.Dream1_Room:
                if (IsObject(clickedObjectID, ItemId.Door, ItemId.LivingRoomDoor) && !hasNotes)
                {
                    UpdateState(GameState.Dream1_LivingRoom);
                }
                else if (IsObject(clickedObjectID, ItemId.Bird, ItemId.Kumpir) && hasFood && !hasDream1Key)
                {
                    hasDream1Key = true;
                    dialogueManager?.ShowSingleLine("Bu anahtar elime nasıl geldi?", null);
                }
                else if (IsObject(clickedObjectID, ItemId.Drawer) && hasDream1Key && !hasNotes)
                {
                    hasNotes = true;
                    dialogueManager?.StartDialogue(new List<string>
                    {
                        "Bir acmayi deneyeyim bari.",
                        "Keman notalari buldum."
                    }, () => UpdateState(GameState.Dream1_Violin));
                }
                break;

            case GameState.Dream1_LivingRoom:
                if (IsObject(clickedObjectID, ItemId.Carrot, ItemId.Cucumber, ItemId.Food, ItemId.Vegetables) && !hasFood)
                {
                    hasFood = true;
                    dialogueManager?.ShowSingleLine("Salatalık ve havuç alındı.", null);
                }
                else if (IsObject(clickedObjectID, ItemId.Door, ItemId.RoomDoor))
                {
                    UpdateState(GameState.Dream1_Room);
                }
                break;

            case GameState.Dream1_Violin:
                if (IsObject(clickedObjectID, ItemId.Violin))
                {
                    Debug.Log("Keman mini-game aktif.");
                }
                break;

            case GameState.Dream2_LivingRoom:
                if (IsObject(clickedObjectID, ItemId.Remote, ItemId.TvRemote) && tvRemoteController != null)
                {
                    tvRemoteController.EnterTVMode();
                    dialogueManager?.ShowSingleLine("Kanal degistirmek icin W/S kullan.", null);
                }
                break;

            case GameState.Dream2_Room:
                if (IsObject(clickedObjectID, ItemId.Poster) && !hasDream2Key)
                {
                    dialogueManager?.StartDialogue(new List<string>
                    {
                        "Poster burada...",
                        "Salep dolaba sicradi, kutuyu dusurdu!",
                        "Yine anahtar buldum bunlari koleksiyondu sanirim."
                    }, () => hasDream2Key = true);
                }
                else if (IsObject(clickedObjectID, ItemId.Door) && hasDream2Key)
                {
                    UpdateState(GameState.Awake_RealWorld);
                }
                break;
        }
    }

    private void ProcessGlobalClick()
    {
        if (!isWaitingForSceneClick)
        {
            return;
        }

        switch (CurrentState)
        {
            case GameState.RealWorld_Desk:
                UpdateState(GameState.RealWorld_Bed);
                break;

            case GameState.RealWorld_Bed:
                UpdateState(GameState.Dream1_Room);
                break;

            case GameState.Dream1_Violin:
                if (waitingForGlobalTransitionAfterViolin)
                {
                    UpdateState(GameState.FalseAwake_Exam);
                }
                break;

            case GameState.Dream2_LivingRoom:
                if (dream2PromptShown)
                {
                    UpdateState(GameState.Dream2_Room);
                }
                break;

            case GameState.Awake_RealWorld:
                UpdateState(GameState.RealWorld_Exam);
                break;
        }

        isWaitingForSceneClick = false;
    }

    private void HandleChannelChanged(int channel)
    {
        if (CurrentState != GameState.Dream2_LivingRoom)
        {
            return;
        }

        if (channel == 7)
        {
            Debug.Log("Kanal 7: Normal yayin.");
        }
        else if (channel == 8)
        {
            Debug.Log("Kanal 8: Karincali ekran bzzz...");
        }
        else if (channel == 9 && !dream2PromptShown)
        {
            dream2PromptShown = true;
            dialogueManager?.ShowSingleLine("Aa en sevdiğim çizgi film adı neydi bunun sanki odamda posteri vardı gidip bir bakayım.", null);
            isWaitingForSceneClick = true;
        }
    }

    private bool IsPointerOverClickable()
    {
        if (Camera.main == null)
        {
            return false;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);
        return hit.collider != null;
    }

    private static bool IsObject(ItemId clickedObjectID, params ItemId[] expectedIds)
    {
        if (expectedIds == null)
        {
            return false;
        }

        for (int i = 0; i < expectedIds.Length; i++)
        {
            if (clickedObjectID == expectedIds[i])
            {
                return true;
            }
        }

        return false;
    }

    public void NotifyPostExamScreenReady()
    {
        if (CurrentState == GameState.FalseAwake_Exam)
        {
            UpdateState(GameState.Dream2_LivingRoom);
        }
    }

    public void RestartGame()
    {
        hasFood = false;
        hasDream1Key = false;
        hasNotes = false;
        hasDream2Key = false;
        dream1IntroSeen = false;
        dream1LivingRoomSeen = false;
        dream2PromptShown = false;
        waitingForGlobalTransitionAfterViolin = false;
        violinTimer = 0f;

        if (tvRemoteController != null)
        {
            tvRemoteController.ResetChannel();
            tvRemoteController.ExitTVMode();
        }

        UpdateState(GameState.RealWorld_Desk);
    }

    private void ShowFinalScore()
    {
        int score = ExamManager.currentScore;
        if (score == 0)
        {
            Debug.Log("EKRAN: Puan 0. (Tekrar Dene Butonu Cikar)");
        }
        else if (score == 50)
        {
            Debug.Log("EKRAN: Puan 50. Bravo!");
        }
        else if (score == 100)
        {
            Debug.Log("EKRAN: Puan 100! Mukemmel! (Konfetiler patlar)");
        }
    }
}