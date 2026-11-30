using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

// Tâche 6 - Test de configuration : le prefab Gloob_Patrouille doit être prêt à lancer un combat.
public class GloobPrefabConfigTests
{
    // Vérifie ce chemin dans ton projet (clic droit sur le prefab → Copy Path)
    private const string PrefabPath = "Assets/Prefabs/Prefabs_Yasmina/Gloob_Patrouille.prefab";
    private const string EnemyChildName = "gloob";

    [Test]
    public void TestGloobPrefabEstPretPourLeCombat()
    {


        // -------------- Le prefab existe -------------------

        // Act
        GameObject root = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        // Assert
        Assert.IsNotNull(root, $"Aucun prefab trouvé à l'emplacement {PrefabPath}.");




        // ---------- L'ennemi est un enfant "gloob" du prefab -------------
        // Act
        Transform enemyTransform = root.transform.Find(EnemyChildName);
        // Assert
        Assert.IsNotNull(enemyTransform,
            $"Le prefab doit avoir un enfant nommé {EnemyChildName}.");
        GameObject enemy = enemyTransform.gameObject;





        // --------- 1) Tag "Ennemi" : EnemiesAndKeysWin compte les ennemis avec ce tag -------------
        Assert.AreEqual("Ennemi", enemy.tag,
            "gloob doit avoir le tag Ennemi, sinon le niveau peut être gagné sans le battre.");





        // ---------- 2) Collider2D en trigger : BattleTrigger utilise OnTriggerEnter2D --------------
        // Act
        Collider2D collider = enemy.GetComponent<Collider2D>();
        // Assert
        Assert.IsNotNull(collider, "gloob doit avoir un Collider2D.");
        Assert.IsTrue(collider.isTrigger,
            "Le Collider2D doit être un trigger, sinon OnTriggerEnter2D n'est jamais appelé.");





        // --------------  3) BattleTrigger : scène de combat valide + données d'ennemi + patrouille reliée ----------------
        // Arrange
        BattleTrigger trigger = enemy.GetComponent<BattleTrigger>();
        Assert.IsNotNull(trigger, "gloob doit avoir le script BattleTrigger.");
        var serializedTrigger = new SerializedObject(trigger);

        // Act
        string battleSceneName = serializedTrigger.FindProperty("battleSceneName").stringValue;
        bool sceneInBuild = EditorBuildSettings.scenes.Any(s =>
            s.enabled && Path.GetFileNameWithoutExtension(s.path) == battleSceneName);
        var enemyData = serializedTrigger.FindProperty("enemyData").objectReferenceValue as EnemyData;
        Object assignedPatrol = serializedTrigger.FindProperty("patrol").objectReferenceValue;
        EnemyPatrol patrol = enemy.GetComponent<EnemyPatrol>();

        // Assert
        Assert.IsTrue(sceneInBuild,
            $"La scène de combat '{battleSceneName}' doit être activée dans les Build Settings.");
        Assert.IsNotNull(enemyData, "BattleTrigger doit référencer un EnemyData.");
        Assert.Greater(enemyData.maxHealth, 0, "L'EnemyData doit avoir une vie maximale > 0.");
        Assert.IsNotNull(patrol, "gloob doit avoir le script EnemyPatrol.");
        Assert.AreSame(patrol, assignedPatrol,
            "BattleTrigger doit référencer l'EnemyPatrol de gloob pour l'arrêter au contact.");

        



        // ------------------ 4) Animator : BattleTrigger appelle SetTrigger("Attack") ----------------------------
        // Act
        var animator = serializedTrigger.FindProperty("animator").objectReferenceValue as Animator;
        // Assert
        Assert.IsNotNull(animator, "BattleTrigger doit référencer un Animator.");
        var controller = animator.runtimeAnimatorController as AnimatorController;
        Assert.IsNotNull(controller, "L'Animator de gloob doit avoir un AnimatorController.");
        AnimatorControllerParameter attack = Array.Find(controller.parameters, p => p.name == "Attack");
        Assert.IsNotNull(attack, "Le controller doit contenir le paramètre Attack.");
        Assert.AreEqual(AnimatorControllerParameterType.Trigger, attack.type,
            "Attack doit être un Trigger.");






        // ----------------- 5) Patrouille : au moins 2 waypoints, tous à l'intérieur du prefab ----------------------
        // Act
        SerializedProperty waypoints = new SerializedObject(patrol).FindProperty("waypoints");
        // Assert
        Assert.GreaterOrEqual(waypoints.arraySize, 2, "La patrouille doit avoir au moins 2 waypoints.");
        for (int i = 0; i < waypoints.arraySize; i++)
        {
            var waypoint = waypoints.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
            Assert.IsNotNull(waypoint, $"Le waypoint {i} n'est pas assigné.");
            Assert.IsTrue(waypoint.IsChildOf(root.transform),
                $"Le waypoint {i} doit faire partie du prefab, sinon il est perdu dans les autres scènes.");
        }
    }
}
