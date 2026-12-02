using UnityEngine;

public abstract class CardAction
{
    public abstract string Execute
    (
        BattleStats user, BattleStats target
    );
}