using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using UnityEngine;
public class Level_03ConfigTests
{
    
    [Test]
    public void TestNpcCharacterConfig()
    {
        // Vérifier la scene 
        // Arrange (scenePath)
        const string scenePath = "Assets/Scenes/Level_03.unity";
        // Act
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
        // Assert
        Assert.IsNotNull(sceneAsset,
            $"Aucune scène n'a été trouvée à l'emplacement {scenePath}");

        // Vérifier que la scène charge 
        // Act
        var scene = EditorSceneManager.OpenScene(scenePath);
        // Assert
        Assert.IsTrue(scene.isLoaded, "La scène Level_03 n'est pas chargée");

        // Le GameObject NpcCharacter est présent à la racine de la scène
        // Arrange
        const string expectedName = "NpcCharacter";
        GameObject[] rootObjects = scene.GetRootGameObjects();

        // Act
        GameObject npc = Array.Find(rootObjects,
            gameObject => gameObject.name == expectedName);

        // Assert
        Assert.IsNotNull(npc,
            $"Aucun GameObject racine n'a été trouvé avec le nom {expectedName}");

        // Vérifier que NpcCharacter a un Collider2D configuré en trigger pour détecter l'approche du joueur (OnTriggerEnter2D)

        // Act
        Collider2D npcCollider = npc.GetComponent<Collider2D>();

        // Assert
        Assert.IsNotNull(npcCollider,
            $"{expectedName} doit avoir un Collider2D pour détecter le joueur.");
        Assert.IsTrue(npcCollider.isTrigger,
            $"Le Collider2D de {expectedName} doit être un trigger, " +
            "sinon OnTriggerEnter2D n'est jamais appelé.");
    }
}