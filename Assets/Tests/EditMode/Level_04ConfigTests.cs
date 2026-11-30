using NUnit.Framework;
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class Level_04ConfigTests
{
    [Test]
    public void TestLevel04SceneConfig()
    {
        // Pls séquences AAA pour chaque élément de configuration
        // Step 2; La configuration de la scène (son nom de fichier dans les Assets)
        // Arrange
        const string scenePath =
            "Assets/Scenes/Level_04.unity";

        //Act
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);

        //Assert
        Assert.IsNotNull(
            sceneAsset,
            $"Aucune scène n'a été trouvée à l'emplacement {scenePath}"
        );

        // Step 2; suppression de SampleScene
        // Arrange
        const string sampleScenePath =
            "Assets/Scenes/SampleScene.unity";

        // Act
        SceneAsset sampleScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(
                sampleScenePath
            );

        // Assert
        Assert.IsNull(
            sampleScene,
            $"La scène {sampleScenePath} devait être supprimée."
        );

        /* Pour vérifier normalement le contenu et la configuration d'une scène, 
         * il faut la charger afin que Unity désérialise son fichier .unity 
         * et reconstruise ses GameObjects et leurs composants en mémoire.
         */
        //Act
        var scene = EditorSceneManager.OpenScene(scenePath);

        // Assert
        Assert.IsTrue(scene.isLoaded, "La scène n'est pas chargée");

        // Step 3; Le GameObject racine Objects (il contient les ennemis du niveau)
        // Arrange
        string expectedName = "Objects";
        GameObject[] rootObjects = scene.GetRootGameObjects();

        // Act
        GameObject objects = Array.Find(
            rootObjects,
            gameObject => gameObject.name == expectedName
        );

        Assert.IsNotNull(
            objects,
            $"Aucun GameObject racine n'a été trouvé avec le nom {expectedName}"
        );

        // Step 4; La configuration du boss (son nom, issu d'un asset, sa position, son trigger et ses composants)
        // Arrange
        expectedName = "Enemy_sirene_boss";

        // Act
        Transform boss = objects.transform.Find(expectedName);

        //Assert
        Assert.IsNotNull(
            boss,
            $"Aucun GameObject n'a été trouvé avec le nom {expectedName}"
        );

        // Step 4; le boss est issu d'un asset (prefab) présent dans Assets/Prefabs/Prefabs_Talyssa/
        // Arrange
        const string expectedBossFolder =
            "Assets/Prefabs/Prefabs_Talyssa/";

        // Act
        string actualBossPrefabPath =
            PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(boss.gameObject);

        // Assert
        //Vérification qu'il s'agit bien d'un asset
        Assert.IsFalse(
            string.IsNullOrEmpty(actualBossPrefabPath),
            $"Le GameObject {boss.name} ne provient pas d'un prefab."
        );

        //Vérification du path
        Assert.IsTrue(
            actualBossPrefabPath.StartsWith(expectedBossFolder),
            $"Le prefab du boss devait provenir du dossier " +
            $"{expectedBossFolder}, mais il provient de " +
            $"{actualBossPrefabPath}."
        );

        //Arrange
        var expectedPosition = new Vector3(22.03f, 3.26f, 0);

        //Act
        var actualPosition = boss.localPosition;

        //Assert
        Assert.AreEqual(expectedPosition, actualPosition);

        // Step 5; Le boss a un Collider2D en trigger
        //Act
        var bossCollider = boss.GetComponent<Collider2D>();

        //Assert
        Assert.IsNotNull(
            bossCollider,
            $"Le GameObject {boss.name} n'a pas de Collider2D."
        );
        Assert.IsTrue(
            bossCollider.isTrigger,
            $"Le Collider2D de {boss.name} doit être un trigger."
        );

        // Step 6; Le boss a les composants BattleTrigger et BossGate
        //Act
        var battleTrigger = boss.GetComponent("BattleTrigger");
        var bossGate = boss.GetComponent("BossGate");

        //Assert
        Assert.IsNotNull(
            battleTrigger,
            $"Le GameObject {boss.name} n'a pas de BattleTrigger."
        );
        Assert.IsNotNull(
            bossGate,
            $"Le GameObject {boss.name} n'a pas de BossGate."
        );

        // Step 7; Cohérence : l'identifiant du combat du boss est celui attendu par les objectifs
        // Arrange
        const string expectedEnemyId = "sirene_boss";

        // Act
        var battleTriggerData = new SerializedObject(battleTrigger);
        string actualEnemyId = battleTriggerData.FindProperty("enemyId").stringValue;

        // Assert
        Assert.AreEqual(
            expectedEnemyId,
            actualEnemyId,
            $"Le BattleTrigger de {boss.name} doit avoir l'identifiant {expectedEnemyId}."
        );

        // Step 8; Cohérence : le BossGate est relié au suivi des objectifs
        // Act
        var bossGateData = new SerializedObject(bossGate);
        var actualObjectives = bossGateData.FindProperty("objectives").objectReferenceValue;

        // Assert
        Assert.IsNotNull(
            actualObjectives,
            $"Le BossGate de {boss.name} n'est pas relié à un ObjectiveTracker."
        );
    }

    [Test]
    public void TestLevel04Project()
    {
        //La version
        //Arrange; préparation des données du test
        const string expectedVersion = "6000.3.24f1";

        //Act; appel de la méthode sous le test
        //et création d'une variable pour stocker la valeur actuelle
        var actualVersion = Application.unityVersion;

        //Assert; vérifications du test
        Assert.AreEqual(expectedVersion, actualVersion);

        //Step 1; Le nom de projet
        //Arrange
        const string expectedProjectName = "Game01_turnbased-RPG";

        //Act
        string actualProjectName = Application.productName;

        //Assert
        Assert.AreEqual(expectedProjectName, actualProjectName);

        //Step 1; Le mode 2D
        //Arrange
        var expectedMode = EditorBehaviorMode.Mode2D;

        //Act; 
        var actualMode = EditorSettings.defaultBehaviorMode;

        //Assert
        Assert.AreEqual(expectedMode, actualMode);
    }

    [Test]
    public void TestFeeLumiConfig()
    {
        // Step 1; La scène est chargée
        // Arrange
        const string scenePath =
            "Assets/Scenes/Level_04.unity";

        //Act
        var scene = EditorSceneManager.OpenScene(scenePath);

        // Assert
        Assert.IsTrue(scene.isLoaded, "La scène n'est pas chargée");

        // Step 2; La fée est un enfant du GameObject racine Objects
        // Arrange
        string expectedName = "Objects";
        GameObject[] rootObjects = scene.GetRootGameObjects();

        // Act
        GameObject objects = Array.Find(
            rootObjects,
            gameObject => gameObject.name == expectedName
        );

        // Assert
        Assert.IsNotNull(
            objects,
            $"Aucun GameObject racine n'a été trouvé avec le nom {expectedName}"
        );

        // Arrange
        expectedName = "Fee_Lumi";

        // Act
        Transform fee = objects.transform.Find(expectedName);

        // Assert
        Assert.IsNotNull(
            fee,
            $"Aucun GameObject n'a été trouvé avec le nom {expectedName}"
        );

        // Step 3; La fée est issue d'un asset (prefab) présent dans Assets/Prefabs/Prefabs_Talyssa/
        // Arrange
        const string expectedFeeFolder =
            "Assets/Prefabs/Prefabs_Talyssa/";

        // Act
        string actualFeePrefabPath =
            PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(fee.gameObject);

        // Assert
        //Vérification qu'il s'agit bien d'un asset
        Assert.IsFalse(
            string.IsNullOrEmpty(actualFeePrefabPath),
            $"Le GameObject {fee.name} ne provient pas d'un prefab."
        );

        //Vérification du path
        Assert.IsTrue(
            actualFeePrefabPath.StartsWith(expectedFeeFolder),
            $"Le prefab de la fée devait provenir du dossier " +
            $"{expectedFeeFolder}, mais il provient de " +
            $"{actualFeePrefabPath}."
        );

        // Step 4; La fée a le composant NpcDialogue
        // Act
        var dialogue = fee.GetComponent("NpcDialogue");

        // Assert
        Assert.IsNotNull(
            dialogue,
            $"Le GameObject {fee.name} n'a pas de NpcDialogue."
        );

        // Step 5; La fée attend la défaite du boss
        // Arrange
        const string expectedRequiredEnemy = "sirene_boss";
        var dialogueData = new SerializedObject(dialogue);

        // Act
        string actualRequiredEnemy = dialogueData.FindProperty("requiredDefeatedEnemy").stringValue;

        // Assert
        Assert.AreEqual(
            expectedRequiredEnemy,
            actualRequiredEnemy,
            $"La fée doit attendre la défaite de {expectedRequiredEnemy}."
        );

        // Step 6; La récompense est donnée seulement après la victoire
        // Act
        bool actualRewardOnlyAfterVictory = dialogueData.FindProperty("rewardOnlyAfterVictory").boolValue;

        // Assert
        Assert.IsTrue(
            actualRewardOnlyAfterVictory,
            "rewardOnlyAfterVictory doit être coché sur la fée."
        );

        // Step 7; La fée est reliée au VictoryManager
        // Act
        var actualVictoryManager = dialogueData.FindProperty("victoryManager").objectReferenceValue;

        // Assert
        Assert.IsNotNull(
            actualVictoryManager,
            "La fée n'est pas reliée au VictoryManager."
        );
    }
}