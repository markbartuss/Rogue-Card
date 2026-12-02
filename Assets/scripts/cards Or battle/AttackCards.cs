public class AttackCard : CardAction
{
    public override string Execute
    (
        BattleStats user, BattleStats target
    )
    {
        if (user.energy < 2)
            return "Not enough energy";

        user.energy -= 2;

        target.TakeDamage(2);

        return "attacked for 2 dmg";
    }
}