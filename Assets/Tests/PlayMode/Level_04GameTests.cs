using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class Level_04GameTests
{

    [UnityTest]
    [MaxTime(10000)]
    public IEnumerator TestPlayerOpensOneChest()
    {
        //Arrange
        //Charge la scène du jeu
        const string scenePath =
            "Assets/Scenes/Level_04.unity";

        var op = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        while (!op.isDone) yield return null;

        Scene scene = SceneManager.GetActiveScene();

        Assert.IsTrue(scene.isLoaded, "La scène n'est pas chargée");

        // Récupère le GO player
        string playerName = "Player_Ninja";

        //Act
        var player = GameObject.Find(playerName);

        //Assert
        Assert.IsNotNull(
            player,
            $"Aucun GameObject actif n'a été trouvé avec le nom {playerName}"
        );

        // Récupère le GO du coffre
        const string chestName = "Coffre_Ruines";

        //Act
        GameObject chest = GameObject.Find(chestName);

        //Assert
        Assert.IsNotNull(
            chest,
            $"Aucun GameObject actif n'a été trouvé avec le nom {chestName}."
        );

        // Deuxième séquence AAA; observe l'effet de l'ouverture
        // Arrange
        //Il faut lire le sprite initial avant d'ouvrir le coffre
        yield return null;
        Sprite initialSprite =
            chest.GetComponent<SpriteRenderer>().sprite;

        //Le coffre doit être fermé au début du niveau
        const string expectedClosedSprite = "coffre_ferme";
        Assert.IsNotNull(initialSprite, $"Le coffre {chest.name} n'a pas de sprite au début.");
        Assert.AreEqual(expectedClosedSprite, initialSprite.name,
            "Le coffre doit être fermé au début du niveau.");

        var playerBody = player.GetComponent<Rigidbody2D>();
        var keyboard = InputSystem.AddDevice<Keyboard>();

        //Act; place le joueur sur le coffre
        Vector2 chestPosition = chest.transform.position;
        playerBody.position = chestPosition;
        player.transform.position = chestPosition;

        yield return new WaitForFixedUpdate();
        yield return null;//Unity avance le jeu pour que le coffre détecte le joueur

        //Act; appuie sur E puis relâche la touche
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;

        Sprite actualSprite =
            chest.GetComponent<SpriteRenderer>().sprite;

        InputSystem.RemoveDevice(keyboard);

        // Assert
        Assert.AreNotEqual(
            initialSprite,
            actualSprite,
            $"Aucun effet d'ouverture n'a été observé sur le coffre {chest.name}."
        );

        //Renforcement : un sprite vide ou le mauvais sprite ne doit pas passer
        const string expectedOpenSprite = "coffre_ouvert";
        Assert.IsNotNull(actualSprite,
            $"Le coffre {chest.name} n'a plus de sprite après l'ouverture.");
        Assert.AreEqual(expectedOpenSprite, actualSprite.name,
            $"Le coffre {chest.name} doit afficher le sprite {expectedOpenSprite}.");
    }
}