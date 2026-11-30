using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Tâche 8 - Test PlayMode : en combat, « Soigner » utilise une potion de l'inventaire.
public class BattleHealTests
{
    private const string ScenePath = "Assets/Scenes/BattleScene.unity";
    private const int HealChoice = 1;   // 0 = Attaquer, 1 = Soigner, 2 = Fuite

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;
        Inventory.Vider();
    }

    private IEnumerator LoadBattleScene()
    {
        var loading = SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Single);
        while (!loading.isDone) yield return null;
        yield return null;   // laisser Start() s'exécuter
        Time.timeScale = 1f;
    }

    // Lit un champ privé [SerializeField] de BattleController
    private static T GetField<T>(BattleController controller, string fieldName) where T : class
    {
        FieldInfo field = typeof(BattleController).GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(field, $"BattleController n'a pas de champ {fieldName}.");
        return field.GetValue(controller) as T;
    }





    [UnityTest]
    [MaxTime(10000)]
    public IEnumerator TestUsePotion_Heal_DeletePotion()
    {
        // Arrange : charger le combat
        Inventory.Vider();
        yield return LoadBattleScene();

        var battle = Object.FindFirstObjectByType<BattleController>();
        Assert.IsNotNull(battle, "BattleScene doit contenir un BattleController.");

        var player = GetField<HealthManager>(battle, "playerHealth");
        var potion = GetField<ItemData>(battle, "potion");
        Assert.IsNotNull(player, "BattleController doit référencer la vie du joueur.");
        Assert.IsNotNull(potion, "BattleController doit référencer l'item Potion.");
        Assert.Greater(potion.soin, 0, "La potion doit soigner au moins 1 point de vie.");

        // Arrange : le joueur est blessé et a 1 potion
        player.TakeDamage(3);
        int healthBefore = player.currentHealth;
        Assert.Less(healthBefore, player.maxHealth, "Le joueur doit être blessé pour tester le soin.");
        Inventory.AjouterItem(potion, 1);
        int expectedHealth = Mathf.Min(healthBefore + potion.soin, player.maxHealth);

        // Act : choisir « Soigner » dans le menu
        battle.SendMessage("OnChoice", HealChoice);
        yield return null;

        // Assert
        Assert.AreEqual(expectedHealth, player.currentHealth,
            $"Soigner devrait faire passer la vie de {healthBefore} à {expectedHealth}.");
        Assert.AreEqual(0, Inventory.Compter(potion),
            "La potion utilisée doit être retirée de l'inventaire.");
    }






    [UnityTest]
    [MaxTime(10000)]
    public IEnumerator Test_HealNoPotion_Fail()
    {
        // Arrange : combat chargé, joueur blessé, AUCUNE potion
        Inventory.Vider();
        yield return LoadBattleScene();

        var battle = Object.FindFirstObjectByType<BattleController>();
        Assert.IsNotNull(battle, "BattleScene doit contenir un BattleController.");
        var player = GetField<HealthManager>(battle, "playerHealth");
        Assert.IsNotNull(player, "BattleController doit référencer la vie du joueur.");

        player.TakeDamage(3);
        int healthBefore = player.currentHealth;

        // Act : choisir « Soigner » sans potion, puis attendre plus longtemps qu'un tour ennemi
        battle.SendMessage("OnChoice", HealChoice);
        yield return new WaitForSeconds(2f);

        // Assert : pas de soin, et l'ennemi n'a pas attaqué (le tour n'a pas été consommé)
        Assert.AreEqual(healthBefore, player.currentHealth,
            "Sans potion, la vie ne doit pas changer : ni soin, ni attaque ennemie.");
    }
}
