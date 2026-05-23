using UnityEngine;

/// <summary>
/// Хранит статические данные карты (создаётся через Assets/Create/Card Data)
/// Используется как шаблон для создания экземпляров карт в игре
/// </summary>
[CreateAssetMenu(fileName = "New Card", menuName = "Card Game/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Основная информация")]
    public string cardName;        // Имя карты
    public string description;     // Описание карты
    public int manaCost;           // Стоимость маны
    public Sprite cardArt;         // Изображение карты

    [Header("Тип карты")]
    public CardType cardType;      // Существо, заклинание, оружие

    [Header("Только для существ")]
    public int attack;             // Атака
    public int health;             // Здоровье

    [Header("Эффект")]
    public CardEffectType effectType;  // Тип эффекта
    public int effectValue;            // Значение эффекта

    /// <summary>
    /// Создаёт копию данных для новой карты в игре
    /// </summary>
    public CardData Clone()
    {
        CardData clone = ScriptableObject.CreateInstance<CardData>();
        clone.cardName = this.cardName;
        clone.description = this.description;
        clone.manaCost = this.manaCost;
        clone.cardArt = this.cardArt;
        clone.cardType = this.cardType;
        clone.attack = this.attack;
        clone.health = this.health;
        clone.effectType = this.effectType;
        clone.effectValue = this.effectValue;
        return clone;
    }
}

/// <summary>Типы карт</summary>
public enum CardType
{
    Creature,    // Существо
    Spell,       // Заклинание
    Weapon       // Оружие
}

/// <summary>Типы эффектов карт</summary>
public enum CardEffectType
{
    None,        // Без эффекта
    Damage,      // Наносит урон
    Heal,        // Лечит
    DrawCards,   // Тянет карты
    Buff         // Усиление
}