using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardBattleManager : MonoBehaviour
{
    public RichPresence richPresence;//to get discord script 

    public BattleStats player = new BattleStats();
    public BattleStats enemy = new BattleStats();
    //player
    public TMP_Text playerHealthText;
    public TMP_Text playerEnergyText;
    public TMP_Text playerShieldText;
    //enemy stats
    public TMP_Text enemyHealthText;
    public TMP_Text enemyEnergyText;
    public TMP_Text enemyShieldText;

    public TMP_Text statusText;
    // buttons (connect these to buttons)
    public Button attackButton;
    public Button rechargeButton;
    public Button shieldButton;
    //card actions
    private CardAction attack;
    private CardAction recharge;
    private CardAction shield;

    private bool gameOver = false;

    void Start()
    {
        attack = new AttackCard();
        recharge = new RechargeCard();
        shield = new ShieldCard();

        UpdateUI();
        statusText.text = "pick a card";

    }
    //player choices methods to execute
    public void PlayerAttack()
    {
        PlayCard(attack);
    }

    public void PlayerRecharge()
    {
        PlayCard(recharge);
    }

    public void PlayerShield()
    {
        PlayCard(shield);
    }

    void PlayCard(CardAction card)
    {
        if (gameOver) return;

        int previousEnergy = player.energy;

        string result = card.Execute(player, enemy);
        //check if action cant be executed so it doesnt end turn
        if (result == "Need more energy")
        {
            statusText.text = result;
            return;
        }

        statusText.text = result;
        UpdateUI();
        CheckGameOver();

        if (!gameOver)
            EnemyTurn();
    }
    //enemy turn to choose action
    void EnemyTurn()
    {
        CardAction[] cards = // array for the cards that can be chosen
        {
            attack,
            recharge,
            shield
        };
        CardAction chosenCard = cards[Random.Range(0, cards.Length)];
        //chooses to recharge if not enough energy to attack or shield
        if (chosenCard == attack && enemy.energy < 2)
            chosenCard = recharge;

        if (chosenCard == shield && enemy.energy < 1)
            chosenCard = recharge;

        string result = chosenCard.Execute(enemy, player);

        statusText.text += "\nEnemy: " + result;

        UpdateUI();
        CheckGameOver();

        if (!gameOver)
            statusText.text += "\n\nYour turn!";
    }
    //game manager check it can continue
    void CheckGameOver()
    {
        if (player.health <= 0)//player dead 
        {
            gameOver = true;
            statusText.text = "you lost";
        }
        else if (enemy.health <= 0)//enemy dead
        {
            gameOver = true;
            statusText.text = "nice win";
        }

        UpdateUI();
    }
    //sighh ui updates
    void UpdateUI()
    {
        playerHealthText.text = "Health: " + player.health;//all of player stats 
        playerEnergyText.text = "Energy: " + player.energy;
        playerShieldText.text = "Shield: " + player.shield;

        enemyHealthText.text = "Health: " + enemy.health;//all of enemy stats
        enemyEnergyText.text = "Energy: " + enemy.energy;
        enemyShieldText.text = "Shield: " + enemy.shield;

        attackButton.interactable =
            !gameOver && player.energy >= 2;

        rechargeButton.interactable = !gameOver;

        shieldButton.interactable =
            !gameOver && player.energy >= 1;
    }
}