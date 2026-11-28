using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using UnityEngine;
using UnityEditor.Animations;
using Object = UnityEngine.Object;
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

        // Vérifier que NpcCharacter a un Animator qui utilise le controller NpcController
        // Arrange
        const string expectedControllerPath =
            "Assets/Animation/Animations_Maliha/NPC/NpcController.controller";
        AnimatorController expectedController =
            AssetDatabase.LoadAssetAtPath<AnimatorController>(expectedControllerPath);

        Assert.IsNotNull(expectedController,
            $"Aucun AnimatorController trouvé à l'emplacement {expectedControllerPath}");

        // Act
        Animator npcAnimator = npc.GetComponent<Animator>();

        // Assert
        Assert.IsNotNull(npcAnimator,
            $"{expectedName} doit avoir un Animator pour jouer l'animation Talk.");
        Assert.AreSame(expectedController, npcAnimator.runtimeAnimatorController,
            $"L'Animator de {expectedName} doit utiliser {expectedControllerPath}.");

        // Le controller contient le paramètre bool IsTalking utilisé par NPCInteraction
        // Arrange
        const string expectedParameter = "IsTalking";

        // Act
        AnimatorControllerParameter isTalking = Array.Find(
            expectedController.parameters,
            parameter => parameter.name == expectedParameter);

        // Assert
        Assert.IsNotNull(isTalking,
            $"Le controller doit contenir le paramètre {expectedParameter}.");
        Assert.AreEqual(AnimatorControllerParameterType.Bool, isTalking.type,
            $"Le paramètre {expectedParameter} doit être de type Bool.");

        // NpcCharacter a le script NPCInteraction
        // Act
        NPCInteraction npcInteraction = npc.GetComponent<NPCInteraction>();

        // Assert
        Assert.IsNotNull(npcInteraction,
            $"{expectedName} doit avoir le script NPCInteraction.");

        // Vérifier les références de NPCInteraction assignées dans l'Inspector
        // Arrange
        const string animatorField = "animator";
        const string panelField = "dialoguePanel";
        const string textField = "dialogueText";
        const string linesField = "lines";
        const int minimumLineCount = 1;
        var serializedInteraction = new SerializedObject(npcInteraction);

        // Act
        Object assignedAnimator =
            serializedInteraction.FindProperty(animatorField).objectReferenceValue;
        Object assignedPanel =
            serializedInteraction.FindProperty(panelField).objectReferenceValue;
        Object assignedText =
            serializedInteraction.FindProperty(textField).objectReferenceValue;
        int actualLineCount =
            serializedInteraction.FindProperty(linesField).arraySize;

        // Assert
        Assert.AreSame(npcAnimator, assignedAnimator,
            "NPCInteraction doit référencer l'Animator du NpcCharacter.");
        Assert.IsNotNull(assignedPanel,
            "NPCInteraction doit référencer le DialoguePanel.");
        Assert.IsNotNull(assignedText,
            "NPCInteraction doit référencer le texte du dialogue.");
        Assert.Greater(actualLineCount, minimumLineCount,
            "Le NPC doit avoir au moins une ligne de dialogue.");
    }
}