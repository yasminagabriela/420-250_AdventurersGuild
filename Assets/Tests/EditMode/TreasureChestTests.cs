using NUnit.Framework;
using AdventurersGuild;

public class TreasureChestTests
{
    [Test]
    public void TestFormatFoundMessageWhenOneItem()
    {
        //Arrange; préparation des données du test
        const string itemName = "Potion";
        const int count = 1;
        const string expectedMessage = "Tu trouves 1 Potion !";

        //Act; appel de la méthode sous le test
        string actualMessage = TreasureChest.FormatFoundMessage(itemName, count);

        //Assert; vérifications du test
        Assert.AreEqual(expectedMessage, actualMessage);
    }

    [Test]
    public void TestFormatFoundMessageWhenSeveralItems()
    {
        //Arrange; préparation des données du test
        const string itemName = "Potion";
        const int count = 3;
        const string expectedMessage = "Tu trouves 3 Potions !";

        //Act; appel de la méthode sous le test
        string actualMessage = TreasureChest.FormatFoundMessage(itemName, count);

        //Assert; vérifications du test
        Assert.AreEqual(expectedMessage, actualMessage);
    }

    [TestCase(1, "Tu trouves 1 Potion !")]
    [TestCase(2, "Tu trouves 2 Potions !")]
    [TestCase(3, "Tu trouves 3 Potions !")]

    public void FormatFoundMessage_ReturnsExpectedMessage(
    int count, string expectedMessage)
    {
        // Arrange
        const string itemName = "Potion";

        // Act : un seul point d'entrée sous test
        string actualMessage = TreasureChest.FormatFoundMessage(itemName, count);

        // Assert
        Assert.AreEqual(expectedMessage, actualMessage);
    }
}