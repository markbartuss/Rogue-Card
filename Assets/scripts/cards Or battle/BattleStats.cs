using System;
using UnityEngine;

[Serializable]
public class BattleStats
{
    public int health = 10;
    public int energy = 3;
    public int shield = 0;

    public int maxEnergy = 5;

    public void TakeDamage(int damage)
    {
        int blocked = Math.Min(damage, shield);

        shield -= blocked;
        damage -= blocked;

        health = Math.Max(0, health - damage);
    }
    public void Recharge(int amount)
    {
        energy = Math.Min(energy + amount, maxEnergy);
    }
}