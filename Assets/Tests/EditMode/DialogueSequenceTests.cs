using NUnit.Framework;

public class DialogueSequenceTests
{
    [Test]
    public void TestBeginWhenNoLines()
    {
        // Arrange
        var dialogue = new DialogueSequence(new string[0]);

        // Act
        bool started = dialogue.Begin();

        // Assert
        Assert.IsFalse(started, "Un dialogue sans ligne ne doit pas pouvoir commencer.");
        Assert.IsFalse(dialogue.IsActive, "Le dialogue ne doit pas être actif.");
    }

    [Test]
    public void TestBeginWhenLinesExist()
    {
        // Arrange
        const string firstLine = "Bonjour, aventurer !";
        const string secondLine = "Trouve les clés.";
        var dialogue = new DialogueSequence(new[] { firstLine, secondLine });

        // Act
        bool started = dialogue.Begin();

        // Assert
        Assert.IsTrue(started, "Le dialogue doit commencer quand il y a des lignes.");
        Assert.IsTrue(dialogue.IsActive, "Le dialogue doit être actif après Begin().");
        Assert.AreEqual(firstLine, dialogue.CurrentLine,
            "Begin() doit afficher la première ligne.");
    }
}