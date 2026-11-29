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
}