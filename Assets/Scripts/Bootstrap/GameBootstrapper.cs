using UnityEngine;
using System.Collections.Generic;

public class GameBootstrapper : MonoBehaviour
{
    [SerializeField] private GameController gameController;

    private void Awake()
    {
        // Infrastructure
        SaveSystem saveSystem = new SaveSystem();

        // Core
        GameService gameService = new GameService(saveSystem.LoadHighScore());

        // State machine
        var states = new Dictionary<GameStateType, IGameState>
        {
            { GameStateType.Playing, new PlayingState(gameService) },
            { GameStateType.GameOver, new GameOverState(gameService) }
        };

        GameStateMachine stateMachine = new GameStateMachine(states);
        gameService.SetStateMachine(stateMachine);

        // Inject
        gameController.Initialize(gameService, saveSystem);

        // Start game
        stateMachine.ChangeState(GameStateType.Playing);
    }
}