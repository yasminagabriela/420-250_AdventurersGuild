using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;

public class Level_03ConfigTests
{
    
    [Test]
    public void TestNpcCharacterConfig()
    {
        // Arrange (ScenePath)
        const string scenePath = "Assets/Scenes/Level_03.unity";
        // Act
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
        // Assert
        Assert.IsNotNull(sceneAsset,
            $"Aucune scène n'a été trouvée à l'emplacement {scenePath}");

        // Act
        var scene = EditorSceneManager.OpenScene(scenePath);
        // Assert
        Assert.IsTrue(scene.isLoaded, "La scène Level_03 n'est pas chargée");
    }
}