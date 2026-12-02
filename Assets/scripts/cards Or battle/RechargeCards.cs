using UnityEngine;

public class RechargeCard : CardAction
{
    public override string Execute
    (
        BattleStats user, BattleStats target
    )
    {
        int oldEnergy = user.energy;

        user.Recharge(3);

        int restored = user.energy - oldEnergy;

        return "Recharged " + restored + " energy";
    }
}