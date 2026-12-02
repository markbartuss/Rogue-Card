using UnityEngine;

public class ShieldCard : CardAction
{
    public override string Execute(
        BattleStats user, BattleStats target
    )
    {
        if (user.energy < 1)
            return "Not enough energy";

        user.energy -= 1;
        user.shield += 1;

        return "Gained 1 shield";
    }
}