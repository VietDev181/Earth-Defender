using System;

public class GameService
{
    public GameStateMachine StateMachine { get; private set; }
    private ScoreModel scoreModel;
    private LifeModel lifeModel;

    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<int, int> OnGameOver;

    public GameService(int highScore)
    {
        scoreModel = new ScoreModel(highScore);
        lifeModel = new LifeModel(3);
    }

    public void SetStateMachine(GameStateMachine machine)
    {
        StateMachine = machine;
    }

    public void AddScore(int value)
    {
        scoreModel.AddScore(value);
        OnScoreChanged?.Invoke(scoreModel.CurrentScore);
    }
    
    public void LoseLife()
    {
        lifeModel.LoseLife();
        OnLivesChanged?.Invoke(lifeModel.CurrentLives);

        if (lifeModel.IsDead())
        {
            OnGameOver?.Invoke(scoreModel.CurrentScore, scoreModel.HighScore);
        }
    }
    public void ResetGame()
    {
        scoreModel.Reset();
        lifeModel.Reset();
        OnScoreChanged?.Invoke(scoreModel.CurrentScore);
        OnLivesChanged?.Invoke(lifeModel.CurrentLives);
    }

    public void GameOver()
    {
        OnGameOver?.Invoke(scoreModel.CurrentScore, scoreModel.HighScore);
    }

    public int GetHighScore() => scoreModel.HighScore;
    
    public float GetSpawnInterval()
    {
        float baseInterval = 2f;
        float decrease = scoreModel.CurrentScore * 0.05f;

        return (float)Math.Max(0.5f, baseInterval - decrease);
    }
}