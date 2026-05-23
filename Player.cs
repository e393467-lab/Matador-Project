using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Хранит состояние игрока: здоровье, ману, руку, поле
/// </summary>
public class Player : MonoBehaviour
{
    [Header("Параметры игрока")]
    public string playerName = "Player"; // ДОБАВЛЕНО: Имя игрока
    public int maxHealth = 30;
    public int currentHealth;
    public int maxMana = 10;
    public int currentMana;
    public bool isMyTurn = false;

    [Header("Коллекции карт")]
    public List<Card> handCards = new List<Card>();      // Рука
    public List<Card> fieldCards = new List<Card>();     // Существа на поле
    public List<Card> graveyard = new List<Card>();      // Кладбище
    public List<Card> discardPile = new List<Card>();    // Сброс

    private CardManager cardManager;

    void Start()
    {
        currentHealth = maxHealth;
        currentMana = 0;
        cardManager = FindFirstObjectByType<CardManager>();
    }

    /// <summary>Начать ход (восстановление маны)</summary>
    public void StartTurn()
    {
        isMyTurn = true;
        currentMana = Mathf.Min(maxMana, currentMana + 1);
        currentMana = maxMana; // Полное восстановление маны (опционально)

        // Тянем карту в начале хода
        if (cardManager != null)
            cardManager.DrawCard(this);

        // Сбрасываем состояние атаки всех существ на поле
        foreach (Card card in fieldCards)
        {
            if (card != null)
                card.ResetTurnState();
        }

        Debug.Log($"{playerName}: Ход начался. Мана: {currentMana}, Здоровье: {currentHealth}");
    }

    /// <summary>Завершить ход</summary>
    public void EndTurn()
    {
        isMyTurn = false;

        // Отключаем подсветку существ
        foreach (Card card in fieldCards)
        {
            if (card != null)
                card.DisableHighlight();
        }

        Debug.Log($"{playerName}: Ход завершён");
    }

    /// <summary>Получение урона</summary>
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{playerName} получил {damage} урона. Осталось {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>Лечение игрока</summary>
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log($"{playerName} вылечен на {amount}. Здоровье: {currentHealth}");
    }

    private void Die()
    {
        Debug.Log($"{playerName} проиграл!");
        // Логика окончания игры
        BattleManager bm = FindFirstObjectByType<BattleManager>();
        if (bm != null)
        {
            bool playerWon = (this != bm.player);
            bm.GameOver(playerWon);
        }
    }
}