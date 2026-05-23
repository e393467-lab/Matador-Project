using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Управляет экземпляром карты на игровом поле (существо или активная карта)
/// </summary>
public class Card : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Ссылки на компоненты")]
    public CardData data;           // Данные карты
    public Image cardImage;         // Изображение карты
    public Text nameText;           // Текст с именем
    public Text manaText;           // Текст с маной
    public Text attackText;         // Текст с атакой
    public Text healthText;         // Текст со здоровьем

    [Header("Игровые параметры")]
    public int currentHealth;       // Текущее здоровье (для существ)
    public bool isOnField = false;  // На поле или в руке?
    public bool canAttack = true;   // Может ли атаковать в этом ходу
    public bool interactable = true; // Можно ли взаимодействовать с картой
    public Player owner;            // Владелец карты

    private Vector3 originalScale;  // Оригинальный размер для анимации
    private bool hasAttackedThisTurn = false; // Атаковала ли в этом ходу
    private Outline outline;        // Для подсветки

    // Кэшированные ссылки на менеджеры (для оптимизации)
    private BattleManager cachedBattleManager;
    private CardManager cachedCardManager;

    void Start()
    {
        originalScale = transform.localScale;
        outline = GetComponent<Outline>();
        if (data != null)
            UpdateCardUI();

        // Кэшируем менеджеры при старте
        cachedBattleManager = FindFirstObjectByType<BattleManager>();
        cachedCardManager = FindFirstObjectByType<CardManager>();
    }

    /// <summary>Обновляет отображение карты согласно данным</summary>
    public void UpdateCardUI()
    {
        if (cardImage != null && data.cardArt != null)
            cardImage.sprite = data.cardArt;

        if (nameText != null)
            nameText.text = data.cardName;

        if (manaText != null)
            manaText.text = data.manaCost.ToString();

        // Отображаем атаку/здоровье только для существ
        if (data.cardType == CardType.Creature)
        {
            if (attackText != null)
                attackText.text = data.attack.ToString();
            if (healthText != null)
            {
                currentHealth = data.health;
                healthText.text = currentHealth.ToString();
            }
        }
        else
        {
            // Скрываем атаку/здоровье для не-существ
            if (attackText != null) attackText.gameObject.SetActive(false);
            if (healthText != null) healthText.gameObject.SetActive(false);
        }
    }

    /// <summary>Играть карту (потратить ману, активировать эффект)</summary>
    public void PlayCard(Player targetPlayer = null)
    {
        if (owner.currentMana < data.manaCost)
        {
            Debug.Log($"{owner.name}: Недостаточно маны для {data.cardName}!");
            return;
        }

        // Списываем ману
        owner.currentMana -= data.manaCost;

        // Активируем эффект карты
        CardEffect effect = new CardEffect();
        effect.ApplyEffect(this, targetPlayer);

        // Обработка типа карты
        if (data.cardType == CardType.Creature)
        {
            // Существо остаётся на поле
            isOnField = true;
            owner.fieldCards.Add(this);
            canAttack = true; // Новое существо может атаковать в этом ходу (есть "Спешка")
            hasAttackedThisTurn = false;

            // Перемещаем карту на поле (если есть BattleManager)
            if (cachedBattleManager != null && owner.isMyTurn)
            {
                Transform fieldPanel = owner == cachedBattleManager.player ? cachedBattleManager.playerFieldPanel : cachedBattleManager.enemyFieldPanel;
                if (fieldPanel != null)
                {
                    transform.SetParent(fieldPanel);
                    // Ищем свободный слот
                    FieldSlot slot = fieldPanel.GetComponentInChildren<FieldSlot>();
                    if (slot != null)
                        transform.position = slot.transform.position;
                }
            }
        }
        else
        {
            // Заклинание или оружие уходит в сброс
            owner.handCards.Remove(this);
            owner.discardPile.Add(this);
            Destroy(gameObject, 0.5f);
        }

        // Обновляем UI
        if (cachedBattleManager != null)
            cachedBattleManager.UpdateAllUI();
    }

    /// <summary>Попытка атаковать (вызывается при клике на карту на поле)</summary>
    public void AttemptAttack()
    {
        if (!owner.isMyTurn)
        {
            Debug.Log("Не ваш ход!");
            return;
        }

        if (!canAttack)
        {
            Debug.Log($"{data.cardName} не может атаковать в этом ходу!");
            return;
        }

        if (hasAttackedThisTurn)
        {
            Debug.Log($"{data.cardName} уже атаковал в этом ходу!");
            return;
        }

        // Активируем режим выбора цели
        if (cachedBattleManager != null)
        {
            cachedBattleManager.StartTargetSelection(this);
        }
    }

    /// <summary>Выполнить атаку по цели</summary>
    public void AttackTarget(Card target)
    {
        if (target == null)
        {
            Debug.Log("Нет цели для атаки!");
            return;
        }

        hasAttackedThisTurn = true;
        canAttack = false; // После атаки не может атаковать до следующего хода

        if (cachedBattleManager != null)
        {
            cachedBattleManager.PlayerAttack(this, target);
        }
        else
        {
            // Прямая атака без BattleManager
            target.TakeDamage(data.attack);
            TakeDamage(target.data.attack);
        }
    }

    /// <summary>Атака по игроку</summary>
    public void AttackPlayer(Player targetPlayer)
    {
        if (targetPlayer == null) return;

        hasAttackedThisTurn = true;
        canAttack = false;

        targetPlayer.TakeDamage(data.attack);
        Debug.Log($"{data.cardName} атакует игрока и наносит {data.attack} урона!");
    }

    /// <summary>Нанесение урона существу</summary>
    public void TakeDamage(int damage)
    {
        if (data.cardType != CardType.Creature) return;

        currentHealth -= damage;
        healthText.text = currentHealth.ToString();

        // Эффект получения урона (мигание красным)
        StartCoroutine(FlashRed());

        Debug.Log($"{data.cardName} получает {damage} урона. Осталось здоровья: {currentHealth}");

        if (currentHealth <= 0)
        {
            DestroyCard();
        }
    }

    /// <summary>Лечение существа</summary>
    public void Heal(int amount)
    {
        if (data.cardType != CardType.Creature) return;

        currentHealth = Mathf.Min(currentHealth + amount, data.health);
        healthText.text = currentHealth.ToString();
        Debug.Log($"{data.cardName} вылечен на {amount}. Здоровье: {currentHealth}");
    }

    /// <summary>Уничтожение карты</summary>
    private void DestroyCard()
    {
        Debug.Log($"{data.cardName} уничтожен!");
        owner.fieldCards.Remove(this);
        owner.graveyard.Add(this);
        Destroy(gameObject);
    }

    /// <summary>Сброс атак в начале хода</summary>
    public void ResetTurnState()
    {
        hasAttackedThisTurn = false;
        canAttack = true;

        // Подсветка карты (зелёная - может атаковать)
        if (outline != null)
        {
            outline.effectColor = Color.green;
            outline.enabled = true;
        }
    }

    /// <summary>Отключение подсветки в конце хода</summary>
    public void DisableHighlight()
    {
        if (outline != null)
            outline.enabled = false;
    }

    /// <summary>Эффект мигания при получении урона</summary>
    private IEnumerator FlashRed()
    {
        Color originalColor = cardImage.color;
        cardImage.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        cardImage.color = originalColor;
    }

    // --- Обработка наведения мыши ---
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = originalScale * 1.1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Если карта в руке и не на поле - играем
        if (!isOnField && owner.isMyTurn && owner.handCards.Contains(this) && interactable)
        {
            PlayCard();
        }
        // Если карта на поле - атакуем
        else if (isOnField && owner.isMyTurn && interactable)
        {
            AttemptAttack();
        }
    }
}