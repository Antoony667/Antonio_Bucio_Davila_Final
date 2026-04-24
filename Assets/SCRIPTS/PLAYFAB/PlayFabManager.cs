using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayFabManager : MonoBehaviour
{
    public static PlayFabManager Instance;

    [Header("Crear Cuenta")]
    [SerializeField] private TMP_InputField registerEmailInput;
    [SerializeField] private TMP_InputField registerUsernameInput;
    [SerializeField] private TMP_InputField registerPasswordInput;

    [Header("Iniciar Sesión")]
    [SerializeField] private TMP_InputField loginUsernameInput;
    [SerializeField] private TMP_InputField loginPasswordInput;
    private string loggedInPlayerId;

    [Header("Puntuaciones")]
    [SerializeField] private int currentScore;
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private Transform leaderboardContentParent;
    [SerializeField] private GameObject leaderboardRowPrefab;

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
        }
    }

    private void Start()
    {
        if (string.IsNullOrEmpty(PlayFabSettings.DeveloperSecretKey))
            PlayFabSettings.DeveloperSecretKey = "NNMJ7TMXXFFYFDD7TTXZW484RAM566W5FFD3TA1CNEHZGBJW5H";

        if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
            PlayFabSettings.TitleId = "15ED39";

        if (SceneManager.GetActiveScene().name == "Leaderboards")
        {
            GetLeaderboard();
        }

        if (SceneManager.GetActiveScene().name == "Login y Signin")
        {
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }
    }

    public void RegisterPlayer()
    {
        var request = new RegisterPlayFabUserRequest()
        {
            Username = registerUsernameInput.text,
            Email = registerEmailInput.text,
            Password = registerPasswordInput.text,
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterSuccess, OnError);
    }

    private void OnRegisterSuccess(RegisterPlayFabUserResult result)
    {
        var request = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = registerUsernameInput.text
        };

        PlayFabClientAPI.UpdateUserTitleDisplayName(request,
            (success) =>
            {
                SceneManager.LoadScene("GameScene");
            },
            OnError);
    }

    public void LoginWithPlayFab()
    {
        var request = new LoginWithPlayFabRequest()
        {
            Username = loginUsernameInput.text,
            Password = loginPasswordInput.text,
        };

        PlayFabClientAPI.LoginWithPlayFab(request, OnLoginSuccess, OnError);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        loggedInPlayerId = result.PlayFabId;

        var nameRequest = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = loginUsernameInput.text
        };
        PlayFabClientAPI.UpdateUserTitleDisplayName(nameRequest, null, null);

        SceneManager.LoadScene("GameScene");
    }

    public void UpdateScoreFromGame(int incomingScore)
    {
        currentScore = incomingScore;
        UpdateScore();
    }

    private void UpdateScore()
    {
        var request = new UpdatePlayerStatisticsRequest()
        {
            Statistics = new List<StatisticUpdate>()
            {
                new StatisticUpdate
                {
                    StatisticName = "Score",
                    Value = currentScore
                }
            }
        };

        PlayFabClientAPI.UpdatePlayerStatistics(request,
            (result) => { },
            OnError);
    }

    public void GetLeaderboard()
    {
        if (leaderboardContentParent == null)
        {
            GameObject found = GameObject.Find("Scroll View/Viewport/Content");
            if (found != null)
            {
                leaderboardContentParent = found.transform;
            }
        }

        if (leaderboardContentParent == null)
        {
            return;
        }

        if (leaderboardRowPrefab == null)
        {
            return;
        }

        var request = new GetLeaderboardRequest
        {
            StatisticName = "Score",
            StartPosition = 0,
            MaxResultsCount = 10,
            ProfileConstraints = new PlayerProfileViewConstraints
            {
                ShowDisplayName = true
            }
        };

        PlayFabClientAPI.GetLeaderboard(request, OnGetLeaderboardSuccess, OnError);
    }

    private void OnGetLeaderboardSuccess(GetLeaderboardResult result)
    {
        if (leaderboardContentParent == null) return;

        foreach (Transform item in leaderboardContentParent)
            Destroy(item.gameObject);

        foreach (var item in result.Leaderboard)
        {
            GameObject newRow = Instantiate(leaderboardRowPrefab, leaderboardContentParent);
            LeaderboardRow rowScript = newRow.GetComponent<LeaderboardRow>();

            if (rowScript != null)
            {
                bool isLoggedInPlayer = (item.PlayFabId == loggedInPlayerId);
                string displayName = (item.Profile != null && !string.IsNullOrEmpty(item.Profile.DisplayName))
                    ? item.Profile.DisplayName
                    : "Jugador Anonimo";

                rowScript.Setup(item.Position + 1, displayName, item.StatValue, isLoggedInPlayer);
            }
        }
    }

    private void OnError(PlayFabError error)
    {
        Debug.LogError(error.GenerateErrorReport());
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Leaderboards")
        {
            GameObject foundContent = GameObject.Find("Content");
            if (foundContent != null)
            {
                leaderboardContentParent = foundContent.transform;
            }
            leaderboardPanel = GameObject.Find("Leaderboard");
            GetLeaderboard();
        }
        else if (scene.name == "Login y Signin")
        {
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null) return;

            TMP_InputField[] allInputs = canvas.GetComponentsInChildren<TMP_InputField>(true);

            TMP_InputField loginUser = null, loginPass = null, registerEmail = null, registerUser = null, registerPass = null;

            foreach (var input in allInputs)
            {
                if (input.name == "IniciarSesionUsuario_Campo") loginUser = input;
                if (input.name == "IniciarSesionContra_Campo") loginPass = input;
                if (input.name == "CrearcuentaCorreo_Campo") registerEmail = input;
                if (input.name == "CrearcuentaUsuario_Campo") registerUser = input;
                if (input.name == "CrearcuentaContraseña_Campo") registerPass = input;
            }

            ReconnectUIReferences(loginUser, loginPass, registerEmail, registerUser, registerPass);
        }
    }

    public void RestartGame()
    {
        currentScore = 0;
        SceneManager.LoadScene("GameScene");
    }

    public void ReconnectUIReferences(TMP_InputField loginUser, TMP_InputField loginPass, TMP_InputField registerEmail, TMP_InputField registerUser, TMP_InputField registerPass)
    {
        loginUsernameInput = loginUser;
        loginPasswordInput = loginPass;
        registerEmailInput = registerEmail;
        registerUsernameInput = registerUser;
        registerPasswordInput = registerPass;
    }
}