using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class Level_03Tests
{
    // NUnit method that runs after each tests + cleans up after each test, putting things back in place when everything's done.
    [TearDown]
    public void TearDown()
    {
        // Remettre le temps normal après chaque test, même si le test échoue
        Time.timeScale = 1f;
    }
    [UnityTest]
    [MaxTime(5000)]
    public IEnumerator TestKeyDisappearsWhenPlayerTouchesIt()
    {
        // Arrange : charger la scène du niveau 3
        const string scenePath = "Assets/Scenes/Level_03.unity";

        var loading = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        while (!loading.isDone) yield return null;

        Scene scene = SceneManager.GetActiveScene();

        // Assert
        Assert.IsTrue(scene.isLoaded, "La scène Level_03 n'est pas chargée.");

        // Trouver le joueur
        // Arrange
        const string playerName = "Player";

        // Act
        GameObject player = GameObject.Find(playerName);

        // Assert 
        Assert.IsNotNull(player,
            $"Aucun GameObject actif n'a été trouvé avec le nom {playerName}.");

        // Trouver une clé
        // Arrange
        const string keyName = "Key";

        // Act
        GameObject key = GameObject.Find(keyName);

        // Assert 
        Assert.IsNotNull(key,
            $"Aucun GameObject actif n'a été trouvé avec le nom {keyName}.");

        // Trouver une autre clé, que le joueur ne touchera pas
        // Arrange
        const string otherKeyName = "Key (1)";

        // Act
        GameObject otherKey = GameObject.Find(otherKeyName);

        // Assert (garde)
        Assert.IsNotNull(otherKey,
            $"Aucun GameObject actif n'a été trouvé avec le nom {otherKeyName}.");

        // Au départ - la clé est présente sur la carte? 
        // Act
        bool keyActiveAtStart = key.activeInHierarchy;

        // Assert (vérification préalable)
        Assert.IsTrue(keyActiveAtStart,
            "La clé doit être présente sur la carte avant que le joueur la touche.");

        // Scénario automatisé : mettre le joueur sur la clé
        // Arrange : puisque l'intro gèle le jeu (Time.timeScale = 0), on le change pour qu'il soit pas gèlé 
        Time.timeScale = 1f;

        // Act 
        player.transform.position = key.transform.position;

        // Laisser la physique détecter le contact

        // Attendre que la physique détecte le contact, avec une limite de temps
        const float maxWaitSeconds = 1f;
        float elapsedSeconds = 0f;
        while (key.activeInHierarchy && elapsedSeconds < maxWaitSeconds)
        {
            yield return new WaitForFixedUpdate(); // wait for 1 physics step
            elapsedSeconds += Time.fixedDeltaTime; // ajoute 0.02 s to the counter
        }

        // Assert : la clé a été ramassée, elle n'est plus sur la carte
        Assert.IsFalse(key.activeInHierarchy,
            "La clé doit disparaître de la carte quand le joueur la touche.");

        Assert.IsTrue(otherKey.activeInHierarchy,
            "Seule la clé touchée doit disparaître; les autres clés doivent rester sur la carte.");
    }
}