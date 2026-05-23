using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject cardPrefab;
    public Transform handPanel;
    public Transform fieldPanel;

    [Header("Коллекция (автозагрузка)")]
    public List<CardData> allCards = new List<CardData>();
    public List<Card> currentDeck;

    private Player localPlayer;
    private AIPlayer aiPlayer; // Добавьте ссылку на AI

    void Start()
    {
        LoadAllCardsFromResources();
        localPlayer = FindFirstObjectByType<Player>();
        aiPlayer = FindFirstObjectByType<AIPlayer>();

        BuildDeck();
        ShuffleDeck();
    }

    // СУЩЕСТВУЮЩИЙ МЕТОД ДЛЯ ИГРОКА
    public void DrawCard(Player player)
    {
        if (currentDeck.Count == 0)
        {
            Debug.Log("Колода пуста! Наносится урон от истощения.");
            player.TakeDamage(1);
            return;
        }

        Card drawnCard = currentDeck[0];
        currentDeck.RemoveAt(0);

        // Добавляем в руку игрока
        player.handCards.Add(drawnCard);

        // Отображаем в UI
        drawnCard.transform.SetParent(handPanel);
        drawnCard.transform.localScale = Vector3.one;
        drawnCard.gameObject.SetActive(true);

        // Позиционируем в руке
        RectTransform rectTransform = drawnCard.GetComponent<RectTransform>();
        if (rectTransform != null)
            rectTransform.anchoredPosition = Vector2.zero;

        // Обновляем счетчик колоды
        BattleManager bm = FindFirstObjectByType<BattleManager>();
        if (bm != null)
            bm.UpdateAllUI();

        Debug.Log($"Игрок {player.name} вытянул карту: {drawnCard.data.cardName}");
    }

    // НОВЫЙ МЕТОД ДЛЯ AI ПРОТИВНИКА
    public void DrawCardForEnemy(AIPlayer enemy)
    {
        if (currentDeck.Count == 0)
        {
            Debug.Log("Колода врага пуста! Наносится урон от истощения.");
            enemy.TakeDamage(1);
            return;
        }

        Card drawnCard = currentDeck[0];
        currentDeck.RemoveAt(0);

        // Добавляем в руку врага
        enemy.handCards.Add(drawnCard);

        // Отображаем в UI (если нужно показать руку врага)
        drawnCard.transform.SetParent(handPanel); // Или отдельная панель для врага
        drawnCard.transform.localScale = Vector3.one;
        drawnCard.gameObject.SetActive(true);

        // Для врага карты показываем рубашкой (опционально)
        if (enemy.hideCards)
        {
            CardUI cardUI = drawnCard.GetComponent<CardUI>();
            if (cardUI != null)
                cardUI.ShowCardBack();
        }

        Debug.Log($"Враг вытянул карту: {drawnCard.data.cardName}");
    }

    // Альтернативный метод с параметром Player (для универсальности)
    public void DrawCardForPlayer(Player player, bool isEnemy = false)
    {
        if (currentDeck.Count == 0)
        {
            Debug.Log("Колода пуста!");
            return;
        }

        Card drawnCard = currentDeck[0];
        currentDeck.RemoveAt(0);

        player.handCards.Add(drawnCard);
        drawnCard.owner = player;

        // Настройка отображения
        drawnCard.transform.SetParent(handPanel);
        drawnCard.transform.localScale = Vector3.one;
        drawnCard.gameObject.SetActive(true);

        // Если это враг и нужно скрыть карты
        if (isEnemy && player is AIPlayer ai && ai.hideCards)
        {
            CardUI cardUI = drawnCard.GetComponent<CardUI>();
            if (cardUI != null)
                cardUI.ShowCardBack();
        }

        BattleManager bm = FindFirstObjectByType<BattleManager>();
        if (bm != null)
            bm.UpdateAllUI();
    }

    // Остальные методы (LoadAllCardsFromResources, BuildDeck, ShuffleDeck и т.д.)
    private void LoadAllCardsFromResources()
    {
        allCards.Clear();
        CardData[] loadedCards = Resources.LoadAll<CardData>("Cards");

        if (loadedCards.Length == 0)
        {
            Debug.LogWarning("Не найдено карт в Resources/Cards!");
            return;
        }

        allCards.AddRange(loadedCards);
        Debug.Log($"Загружено {allCards.Count} карт");
    }

    public void BuildDeck()
    {
        currentDeck.Clear();

        for (int i = 0; i < 30; i++)
        {
            if (allCards.Count > 0)
            {
                CardData randomCard = allCards[Random.Range(0, allCards.Count)];
                Card newCard = CreateCardInstance(randomCard);
                currentDeck.Add(newCard);
            }
        }
    }

    private Card CreateCardInstance(CardData data)
    {
        GameObject cardObj = Instantiate(cardPrefab);
        Card card = cardObj.GetComponent<Card>();
        card.data = data.Clone();
        card.UpdateCardUI();
        cardObj.SetActive(false);
        return card;
    }

    public void ShuffleDeck()
    {
        for (int i = 0; i < currentDeck.Count; i++)
        {
            Card temp = currentDeck[i];
            int randomIndex = Random.Range(i, currentDeck.Count);
            currentDeck[i] = currentDeck[randomIndex];
            currentDeck[randomIndex] = temp;
        }
        Debug.Log("Колода перетасована!");
    }
}