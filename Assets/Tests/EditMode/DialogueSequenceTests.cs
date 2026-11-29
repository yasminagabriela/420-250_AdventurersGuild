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

    [Test]
    public void TestNextWhenMoreLinesRemain()
    {
        // Arrange
        const string firstLine = "Bonjour, aventurier !";
        const string secondLine = "Trouve les clés.";
        var dialogue = new DialogueSequence(new[] { firstLine, secondLine });
        dialogue.Begin();

        // Act
        bool hasNextLine = dialogue.Next();

        // Assert
        Assert.IsTrue(hasNextLine, "Next() doit réussir quand il reste une ligne.");
        Assert.AreEqual(secondLine, dialogue.CurrentLine,
            "Next() doit afficher la ligne suivante.");
        Assert.IsFalse(dialogue.IsFinished,
            "Le dialogue ne doit pas être terminé s'il affiche encore une ligne.");
    }

    [Test]
    public void TestNextWhenOnLastLine()
    {
        // Arrange
        const string lastLine = "Parle-moi avant de partir.";
        var dialogue = new DialogueSequence(new[] { lastLine });
        dialogue.Begin();

        // Act
        bool hasNextLine = dialogue.Next();

        // Assert
        Assert.IsFalse(hasNextLine, "Next() doit échouer quand il n'y a plus de ligne.");
        Assert.IsTrue(dialogue.IsFinished,
            "Le dialogue doit être terminé après la dernière ligne.");
        Assert.IsFalse(dialogue.IsActive,
            "Le dialogue ne doit plus être actif une fois terminé.");
        Assert.IsNull(dialogue.CurrentLine,
            "Aucune ligne ne doit être affichée une fois le dialogue terminé.");
    }

    [Test]
    public void TestNextWhenNotStarted()
    {
        // Arrange
        const string firstLine = "Bonjour, aventurer !";
        var dialogue = new DialogueSequence(new[] { firstLine });

        // Act
        bool hasNextLine = dialogue.Next();

        // Assert
        Assert.IsFalse(hasNextLine,
            "Next() ne doit rien faire si le dialogue n'a pas commencé.");
        Assert.IsFalse(dialogue.IsActive,
            "Le dialogue ne doit pas devenir actif sans Begin().");
        Assert.IsNull(dialogue.CurrentLine,
            "Aucune ligne ne doit être affichée avant Begin().");
    }

    [Test]
    public void TestCancelWhenDialogueIsActive()
    {
        // Arrange
        const string firstLine = "Bonjour, aventurer !";
        const string secondLine = "Trouve les clés.";
        var dialogue = new DialogueSequence(new[] { firstLine, secondLine });
        dialogue.Begin();

        // Act
        dialogue.Cancel();

        // Assert
        Assert.IsFalse(dialogue.IsActive,
            "Le dialogue ne doit plus être actif après Cancel().");
        Assert.IsFalse(dialogue.IsFinished,
            "Interrompre le dialogue ne doit pas le marquer comme terminé.");
        Assert.IsNull(dialogue.CurrentLine,
            "Aucune ligne ne doit être affichée après Cancel().");
    }

    [Test]
    public void TestConstructorWhenLinesAreNull()
    {
        // Arrange
        string[] noLines = null;

        // Act
        var dialogue = new DialogueSequence(noLines);
        bool started = dialogue.Begin();

        // Assert
        Assert.IsFalse(started,
            "Un dialogue créé sans tableau de lignes ne doit pas pouvoir commencer.");
        Assert.IsFalse(dialogue.IsActive, "Le dialogue ne doit pas être actif.");
        Assert.IsFalse(dialogue.IsFinished, "Le dialogue ne doit pas être terminé.");
    }
}