using UnityEngine;

/// <summary>
/// Управляет игровым процессом: начало игры, ходы, победа/поражение
/// </summary>
public class GameManager : MonoBehaviour
{
    public Player player1;
    public Player player2;  // Опционально для PvP/AI
    public TurnManager turnManager;

    void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        Debug.Log("Игра началась!");

        // Начальная рука из 3 карт
        CardManager cm = FindObjectOfType<CardManager>();
        for (int i = 0; i < 3; i++)
        {
            cm.DrawCard(player1);
        }

        // Первый ход игрока
        player1.StartTurn();
    }
}