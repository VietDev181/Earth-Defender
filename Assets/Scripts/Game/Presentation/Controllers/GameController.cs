using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private UIGame uiGame;
    [SerializeField] private AudioService audioService;
    [SerializeField] private AsteroidSpawner asteroidSpawner;

    private GameService gameService;
    private SaveSystem saveSystem;

    public void Initialize(GameService service, SaveSystem save)
    {
        gameService = service;
        saveSystem = save;

        gameService.OnScoreChanged += uiGame.UpdateScore;
        gameService.OnLivesChanged += uiGame.UpdateLives;
        gameService.OnGameOver += HandleGameOver;
    }

    private void Start()
    {
        audioService.PlayGameBGM();
    }

    private void Update()
    {
        gameService.StateMachine.Update();
    }

    public void AddScore(int value)
    {
        gameService.AddScore(value);
    }

    public void LoseLife()
    {
        gameService.LoseLife();
    }

    public float GetSpawnInterval()
    {
        return gameService.GetSpawnInterval();
    }

    public void GameOver()
    {
        gameService.StateMachine.ChangeState(GameStateType.GameOver);
    }

    private void HandleGameOver(int current, int high)
    {
        saveSystem.SaveHighScore(high);
        audioService.PlayGameOverBGM();
        uiGame.ShowGameOver(current, high);
    }

    private void OnDestroy()
    {
        if (gameService != null)
        {
            gameService.OnScoreChanged -= uiGame.UpdateScore;
            gameService.OnLivesChanged -= uiGame.UpdateLives;
            gameService.OnGameOver -= HandleGameOver;
        }
    }
}