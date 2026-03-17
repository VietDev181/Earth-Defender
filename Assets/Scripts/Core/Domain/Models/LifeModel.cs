public class LifeModel
{
    public int CurrentLives { get; private set; }
    public int MaxLives { get; }

    public LifeModel(int maxLives)
    {
        MaxLives = maxLives;
        CurrentLives = maxLives;
    }

    public void LoseLife()
    {
        if (CurrentLives > 0)
            CurrentLives--;
    }

    public bool IsDead()
    {
        return CurrentLives <= 0;
    }

    public void Reset()
    {
        CurrentLives = MaxLives;
    }
}