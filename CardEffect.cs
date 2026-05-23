using UnityEngine;

/// <summary>
/// Реализует различные эффекты карт
/// </summary>
public class CardEffect
{
    /// <summary>Применить эффект карты</summary>
    public void ApplyEffect(Card card, Player targetPlayer = null)
    {
        switch (card.data.effectType)
        {
            case CardEffectType.Damage:
                if (targetPlayer != null)
                    targetPlayer.TakeDamage(card.data.effectValue);
                else
                    Debug.Log("Нет цели для урона!");
                break;

            case CardEffectType.Heal:
                if (targetPlayer != null)
                    targetPlayer.currentHealth += card.data.effectValue;
                break;

            case CardEffectType.DrawCards:
                CardManager cm = GameObject.FindObjectOfType<CardManager>();
                for (int i = 0; i < card.data.effectValue; i++)
                    cm.DrawCard(card.owner);
                break;

            case CardEffectType.Buff:
                if (card.data.cardType == CardType.Creature && targetPlayer != null)
                {
                    card.attackText.text = (card.data.attack + card.data.effectValue).ToString();
                }
                break;
        }
    }
}