using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    private const int MaxRewardOptions = 3;

    [Header("References")]
    [SerializeField] private DungeonManager dungeonManager;
    [SerializeField] private PlayerAbilityManager playerAbilityManager;
    [SerializeField] private RewardSelectionUI rewardSelectionUI;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private RoomTransitionManager roomTransitionManager;
    [SerializeField] private PlayerController playerController;

    [Header("Power Upgrades")]
    [SerializeField] private PowerUpgradeData[] powerUpgradePool;

    [Header("Boss Encounter")]
    [SerializeField] private GameObject bossSetupPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("Scene Management")]
    [SerializeField] private string hubSceneName = "Hub";

    [Header("Permanent Progression")]
    [SerializeField] private SoulBrandCatalog soulBrandCatalog;

    private bool isReturningToHub;

    private GameObject activeBossSetup;

    private readonly List<PowerUpgradeData> selectedPowerUpgrades = new List<PowerUpgradeData>();

    public RunState State { get; private set; } = RunState.Inactive;
    public RunRoomType CurrentRoomType { get; private set; }
    public int CurrentRoomNumber { get; private set; }
    public int RoomsCompleted { get; private set; }

    public RewardCategory PendingRewardCategory { get; private set; } = RewardCategory.None;
    public IReadOnlyList<PowerUpgradeData> SelectedPowerUpgrades => selectedPowerUpgrades;

    public event Action<RunState> OnStateChanged;
    public event Action OnRoomEntered;
    public event Action OnRoomCleared;
    public event Action OnRunVictory;
    public event Action OnRunDefeat;

    private bool tookDamageThisRoom;
    private bool roomGoldAwarded;
    public bool IsRoomHitless => !tookDamageThisRoom;

    private void Start()
    {
        if (dungeonManager.RoomGenerationEnabled)
            StartRun();
    }

    private void OnEnable()
    {
        if (playerStats != null)
        {
            playerStats.OnDamageTaken += HandlePlayerDamage;
            playerStats.OnDied += FailRun;
        }
    }

    private void OnDisable()
    {
        if (playerStats != null)
        {
            playerStats.OnDamageTaken -= HandlePlayerDamage;
            playerStats.OnDied -= FailRun;
        }
    }

    private void HandlePlayerDamage(float damage)
    {
        if (State != RunState.InRoom || damage <= 0f)
            return;

        if (tookDamageThisRoom)
            return;

        tookDamageThisRoom = true;

        Debug.Log("Hitless room bonus lost.");
    }

    public void StartRun()
    {
        if (State != RunState.Inactive)
            return;

        if (!dungeonManager.RoomGenerationEnabled)
            return;

        if (playerStats == null)
        {
            Debug.LogError("RunManager is missing PlayerStats.");
            return;
        }

        if (GoldManager.Instance == null)
        {
            Debug.LogError("RunManager cannot find GoldManager.");
            return;
        }

        CurrentRoomNumber = 0;
        RoomsCompleted = 0;
        PendingRewardCategory = RewardCategory.None;

        GoldManager.Instance.BeginRun();

        selectedPowerUpgrades.Clear();
        playerStats.ResetRunUpgrades();

        playerStats.ApplySoulBrands(soulBrandCatalog != null ? soulBrandCatalog.Brands : null);

        BasicAttackModifiers attackModifiers = playerStats.GetComponent<BasicAttackModifiers>();
        if (attackModifiers != null)
            attackModifiers.Clear();

        dungeonManager.InitializeRoomPool();

        LoadNextRoom();
    }

    // ROOM PROGRESSION

    public void TryAdvanceRoom()
    {
        if (State != RunState.RoomCleared)
            return;

        if (CurrentRoomType == RunRoomType.Boss)
            return;

        if (roomTransitionManager != null && roomTransitionManager.IsPlayerInForcedMovement)
            return;

        if (dungeonManager.IsNextRoomBoss)
        {
            PendingRewardCategory = RewardCategory.None;
            LoadNextRoom();
            return;
        }

        if (GetAvailablePowerUpgrades().Count == 0)
        {
            Debug.LogError("No power upgrades have been configured.");
            return;
        }

        bool canChooseAbility = GetEligibleAbilityRewards().Count > 0;

        SetState(RunState.SelectingDoorReward);

        if (!rewardSelectionUI.ShowDoorRewardSelection(canChooseAbility, SelectDoorReward, CancelDoorReward))
        {
            Debug.LogError("Failed to open door reward selection.");
            SetState(RunState.RoomCleared);
        }
    }

    private void SelectDoorReward(RewardCategory category)
    {
        if (State != RunState.SelectingDoorReward)
            return;

        if (category != RewardCategory.Power && category != RewardCategory.Ability)
            return;

        if (category == RewardCategory.Ability && GetEligibleAbilityRewards().Count == 0)
            return;

        PendingRewardCategory = category;

        Debug.Log($"Next room reward: {PendingRewardCategory}");

        rewardSelectionUI.Close();

        LoadNextRoom();
    }

    private void CancelDoorReward()
    {
        if (State != RunState.SelectingDoorReward)
            return;

        PendingRewardCategory = RewardCategory.None;

        rewardSelectionUI.Close();

        SetState(RunState.RoomCleared);
    }

    private void LoadNextRoom()
    {
        if (State == RunState.LoadingRoom)
            return;

        if (roomTransitionManager == null)
        {
            Debug.LogError("RunManager is missing RoomTransitionManager.");
            SetState(RunState.LoadFailed);
            return;
        }

        SetState(RunState.LoadingRoom);

        CancelPendingAbilityCasts();

        bool startBlack = CurrentRoomNumber == 0;

        if (!roomTransitionManager.TryBegin(
            LoadRoomWhileBlack,
            FinishRoomLoad,
            startBlack))
        {
            Debug.LogError("Failed to begin room transition.");
            SetState(RunState.LoadFailed);
        }
    }

    private bool LoadRoomWhileBlack()
    {
        CancelPendingAbilityCasts();

        RoomTransient.ClearAll();

        if (!dungeonManager.TryLoadNextRoom(out RunRoomType roomType))
            return false;

        CurrentRoomType = roomType;
        CurrentRoomNumber++;

        Debug.Log($"Loaded Room {CurrentRoomNumber}: {CurrentRoomType}");

        return true;
    }

    private void FinishRoomLoad(bool success)
    {
        if (!success)
        {
            SetState(RunState.LoadFailed);
            return;
        }

        tookDamageThisRoom = false;
        roomGoldAwarded = false;

        SetState(RunState.InRoom);

        if (CurrentRoomType != RunRoomType.Boss)
        {
            RoomEnemySpawner spawner = dungeonManager.CurrentRoom.GetComponent<RoomEnemySpawner>();

            if (spawner == null)
            {
                Debug.LogError("Current room is missing a RoomEnemySpawner.");
                SetState(RunState.LoadFailed);
                return;
            }

            if (!spawner.TryBegin(this))
            {
                SetState(RunState.LoadFailed);
                return;
            }
        }
        else
        {
            if (bossSetupPrefab == null || bossSpawnPoint == null)
            {
                Debug.LogError("Boss encounter references are missing.");
                SetState(RunState.LoadFailed);
                return;
            }

            activeBossSetup = Instantiate(bossSetupPrefab, bossSpawnPoint.position, bossSpawnPoint.rotation, bossSpawnPoint);
            AudioManager.Instance?.PlayMusic(MusicTrack.Boss);
        }

        Debug.Log($"Entered Room {CurrentRoomNumber}: {CurrentRoomType}");

        OnRoomEntered?.Invoke();
    }

    // ROOM COMPLETION

    public void MarkRoomCleared()
    {
        if (State != RunState.InRoom)
            return;

        if (CurrentRoomType == RunRoomType.Boss)
            return;

        RoomsCompleted++;

        SetState(RunState.SelectingRoomReward);

        AwardCurrentRoomGold();

        playerStats.HealAfterRoomClear();

        OnRoomCleared?.Invoke();


        bool rewardOpened;

        if (CurrentRoomType == RunRoomType.Starting)
        {
            rewardOpened = rewardSelectionUI.ShowInitialAbilitySelection(
                playerAbilityManager,
                SelectInitialAbility
            );
        }
        else
        {
            rewardOpened = ShowNormalRoomReward();
        }

        if (!rewardOpened)
        {
            Debug.LogError("Failed to open room reward selection.");
            SetState(RunState.LoadFailed);
        }
    }

    // INITIAL ABILITY

    private void SelectInitialAbility(AbilityType abilityType)
    {
        if (State != RunState.SelectingRoomReward)
            return;

        if (CurrentRoomType != RunRoomType.Starting)
            return;

        if (playerAbilityManager.LearnedAbilityCount != 0)
            return;

        if (!TryGetClearedSpawner(out RoomEnemySpawner spawner))
            return;

        if (!playerAbilityManager.LearnAbility(abilityType))
            return;

        Debug.Log($"Initial ability selected: {abilityType}");

        CompleteRoomReward(spawner);
    }

    // NORMAL ROOM REWARDS

    private bool ShowNormalRoomReward()
    {
        List<RewardCardOption> options;

        switch (PendingRewardCategory)
        {
            case RewardCategory.Power:
                options = GeneratePowerRewardOptions();
                break;

            case RewardCategory.Ability:
                options = GenerateAbilityRewardOptions();
                break;

            default:
                Debug.LogError("No reward category selected for this room.");
                return false;
        }

        RandomizeRewardOptions(options);

        return rewardSelectionUI.ShowUpgradeSelection(PendingRewardCategory, options);
    }

    // ABILITY REWARDS

    private List<PlayerAbility> GetEligibleAbilityRewards()
    {
        List<PlayerAbility> eligibleAbilities = new List<PlayerAbility>();

        foreach (AbilityType abilityType in Enum.GetValues(typeof(AbilityType)))
        {
            PlayerAbility ability = playerAbilityManager.GetAbility(abilityType);

            if (ability == null || ability.Data == null)
                continue;

            if (ability.IsUnlocked)
            {
                if (!ability.IsMaxLevel)
                    eligibleAbilities.Add(ability);
            }
            else if (playerAbilityManager.CanLearnNewAbility)
            {
                eligibleAbilities.Add(ability);
            }
        }

        return eligibleAbilities;
    }

    private List<RewardCardOption> GenerateAbilityRewardOptions()
    {
        List<RewardCardOption> options = new List<RewardCardOption>();

        foreach (PlayerAbility ability in GetEligibleAbilityRewards())
        {
            AbilityData data = ability.Data;
            AbilityType abilityType = data.Type;

            bool isUnlocked = ability.IsUnlocked;
            int nextLevel = ability.Level + 1;

            string rewardType = isUnlocked ? $"Level {ability.Level} → {nextLevel}" : "Level 1 - Unlock";
            string buttonLabel = isUnlocked ? "Upgrade Ability" : "Learn Ability";

            options.Add(new RewardCardOption(
                data.AbilityIcon,
                data.AbilityName,
                rewardType,
                data.GetLevelDescription(nextLevel),
                buttonLabel,
                () => SelectAbilityReward(abilityType)
            ));
        }

        return options;
    }

    private void SelectAbilityReward(AbilityType abilityType)
    {
        if (State != RunState.SelectingRoomReward)
            return;

        if (CurrentRoomType != RunRoomType.Normal || PendingRewardCategory != RewardCategory.Ability)
            return;

        if (!TryGetClearedSpawner(out RoomEnemySpawner spawner))
            return;

        PlayerAbility ability = playerAbilityManager.GetAbility(abilityType);

        if (ability == null)
            return;

        bool success;

        if (ability.IsUnlocked)
        {
            success = playerAbilityManager.UpgradeAbility(abilityType);
        }
        else
        {
            success = playerAbilityManager.LearnAbility(abilityType);
        }

        if (!success)
            return;

        AudioManager.Play(SFX.Upgrade);

        Debug.Log($"Ability reward selected: {abilityType}, Level {ability.Level}");

        CompleteRoomReward(spawner);
    }

    // POWER REWARDS

    private List<PowerUpgradeData> GetAvailablePowerUpgrades()
    {
        List<PowerUpgradeData> availableUpgrades = new List<PowerUpgradeData>();

        if (powerUpgradePool == null)
            return availableUpgrades;

        foreach (PowerUpgradeData upgrade in powerUpgradePool)
        {
            if (upgrade != null && !availableUpgrades.Contains(upgrade))
                availableUpgrades.Add(upgrade);
        }

        return availableUpgrades;
    }

    private List<RewardCardOption> GeneratePowerRewardOptions()
    {
        List<RewardCardOption> options = new List<RewardCardOption>();

        foreach (PowerUpgradeData upgrade in GetAvailablePowerUpgrades())
        {
            options.Add(new RewardCardOption(
                upgrade.UpgradeIcon,
                upgrade.UpgradeName,
                "Power Upgrade",
                upgrade.Description,
                "Select Upgrade",
                () => SelectPowerReward(upgrade)
            ));
        }

        return options;
    }

    private void SelectPowerReward(PowerUpgradeData upgrade)
    {
        if (State != RunState.SelectingRoomReward)
            return;

        if (CurrentRoomType != RunRoomType.Normal || PendingRewardCategory != RewardCategory.Power)
            return;

        if (upgrade == null)
            return;

        if (!TryGetClearedSpawner(out RoomEnemySpawner spawner))
            return;

        selectedPowerUpgrades.Add(upgrade);

        playerStats.ApplyPowerUpgrades(selectedPowerUpgrades);

        AudioManager.Play(SFX.Upgrade);

        Debug.Log($"Power upgrade selected: {upgrade.UpgradeName}");

        CompleteRoomReward(spawner);
    }

    // REWARD HELPERS

    private void RandomizeRewardOptions(List<RewardCardOption> options)
    {
        for (int i = 0; i < options.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, options.Count);

            RewardCardOption temporaryOption = options[i];
            options[i] = options[randomIndex];
            options[randomIndex] = temporaryOption;
        }

        if (options.Count > MaxRewardOptions)
            options.RemoveRange(MaxRewardOptions, options.Count - MaxRewardOptions);
    }

    private bool TryGetClearedSpawner(out RoomEnemySpawner spawner)
    {
        spawner = null;

        if (dungeonManager.CurrentRoom == null)
            return false;

        spawner = dungeonManager.CurrentRoom.GetComponent<RoomEnemySpawner>();

        if (spawner == null || !spawner.IsRoomCleared)
        {
            Debug.LogError("Current room is missing a cleared enemy spawner.");
            return false;
        }

        return true;
    }

    private void CompleteRoomReward(RoomEnemySpawner spawner)
    {
        PendingRewardCategory = RewardCategory.None;

        rewardSelectionUI.Close();

        SetState(RunState.RoomCleared);

        spawner.UnlockDoorsAfterReward();
    }

    // RUN COMPLETION

    public void CompleteRun()
    {
        if (State != RunState.InRoom || CurrentRoomType != RunRoomType.Boss)
            return;

        RoomsCompleted++;

        SetState(RunState.Victory);

        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.SetDungeonAmbience(false);

        AudioManager.Play(SFX.Upgrade);

        AwardCurrentRoomGold();

        playerStats.HealAfterRoomClear();

        CancelPendingAbilityCasts();

        playerController.StopPlayerGameplay();

        Time.timeScale = 0f;

        OnRunVictory?.Invoke();
    }

    public void FailRun()
    {
        if (State != RunState.InRoom &&
            State != RunState.RoomCleared &&
            State != RunState.SelectingRoomReward &&
            State != RunState.SelectingDoorReward)
            return;

        SetState(RunState.Defeat);

        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.SetDungeonAmbience(false);

        AudioManager.Play(SFX.Lose);

        if (rewardSelectionUI.IsOpen)
            rewardSelectionUI.Close();

        CancelPendingAbilityCasts();

        playerController.StopPlayerGameplay();

        Time.timeScale = 0f;

        OnRunDefeat?.Invoke();
    }

    public void ReturnToHub()
    {
        if (State != RunState.Victory && State != RunState.Defeat)
            return;

        if (isReturningToHub)
            return;

        if (!Application.CanStreamedLevelBeLoaded(hubSceneName))
        {
            Debug.LogError($"Cannot load hub scene: {hubSceneName}");
            return;
        }

        isReturningToHub = true;

        SceneManager.LoadScene(hubSceneName, LoadSceneMode.Single);
    }

    private void SetState(RunState newState)
    {
        if (State == newState)
            return;

        State = newState;

        Debug.Log($"Run State: {State}");

        OnStateChanged?.Invoke(State);
    }

    private void CancelPendingAbilityCasts()
    {
        foreach (AbilityType abilityType in Enum.GetValues(typeof(AbilityType)))
        {
            PlayerAbility ability = playerAbilityManager.GetAbility(abilityType);

            if (ability != null)
                ability.CancelPendingCast();
        }
    }

    private void AwardCurrentRoomGold()
    {
        if (roomGoldAwarded)
            return;

        if (GoldManager.Instance == null)
        {
            Debug.LogError("Cannot award room gold: GoldManager is missing.");
            return;
        }

        roomGoldAwarded = true;

        int reward = GoldManager.Instance.AwardRoomGold(
            CurrentRoomType,
            IsRoomHitless
        );

        Debug.Log(
            $"Room {CurrentRoomNumber} reward: {reward} gold. " +
            $"Hitless: {IsRoomHitless}"
        );
    }
}