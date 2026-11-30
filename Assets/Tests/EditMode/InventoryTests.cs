using NUnit.Framework;
using UnityEngine;

// Tâche 7 - Tests unitaires : la classe Inventory factorise les règles de l'inventaire
// (5 cases, empilement des objets identiques, limite par pile, retrait sans descendre sous 0).
public class InventoryTests
{
    private ItemData potion;
    private ItemData cle;

    [SetUp]
    public void SetUp()
    {
        // Inventory est static : on part toujours d'un inventaire vide
        Inventory.Vider();

        potion = ScriptableObject.CreateInstance<ItemData>();
        potion.itemName = "Potion";
        potion.maxPile = 99;

        cle = ScriptableObject.CreateInstance<ItemData>();
        cle.itemName = "Cle";
        cle.maxPile = 99;
    }

    [TearDown]
    public void TearDown()
    {
        Inventory.Vider();
        Object.DestroyImmediate(potion);
        Object.DestroyImmediate(cle);
    }

    [Test]
    public void TestInventaireCommenceVide()
    {
        // Arrange (SetUp)

        // Act + Assert
        for (int i = 0; i < Inventory.Capacite; i++)
        {
            Assert.IsNull(Inventory.GetSlot(i),
                $"La case {i} devrait être vide au départ.");
        }
        Assert.AreEqual(0, Inventory.Compter(potion),
            "Le joueur ne devrait avoir aucune potion au départ.");
    }

    [Test]
    public void Test_AjouterItemVaDansCase01()
    {
        // Act
        bool ajoute = Inventory.AjouterItem(potion);

        // Assert
        Assert.IsTrue(ajoute, "AjouterItem devrait réussir dans un inventaire vide.");
        InventorySlot slot = Inventory.GetSlot(0);
        Assert.IsNotNull(slot, "La première case devrait contenir l'objet ajouté.");
        Assert.AreSame(potion, slot.Item, "La première case devrait contenir la potion.");
        Assert.AreEqual(1, slot.Quantite, "La quantité devrait être 1.");
    }



    // ce test va ajouter le même item à la case, ce test va voir si il s'empile dans la même case.
    [Test]
    public void Test_IncrementInstances_sameCase()
    {
        // Act
        Inventory.AjouterItem(potion);
        Inventory.AjouterItem(potion);

        // Assert
        Assert.AreEqual(2, Inventory.GetSlot(0).Quantite,
            "Deux potions devraient s'empiler dans la même case.");
        Assert.IsNull(Inventory.GetSlot(1),
            "Empiler ne devrait pas utiliser une deuxième case.");
    }

    [Test]
    public void Test_AddDifferentItems_DifferentCase()
    {
        // Act
        Inventory.AjouterItem(potion);
        Inventory.AjouterItem(cle);

        // Assert
        Assert.AreSame(potion, Inventory.GetSlot(0).Item, "La potion devrait rester dans la case 0.");
        Assert.AreSame(cle, Inventory.GetSlot(1).Item, "La clé devrait aller dans la case 1.");
    }

    [Test]
    public void Test_MaxCapacityItem()
    {
        // Arrange
        potion.maxPile = 3;

        // Act
        bool ajoute = Inventory.AjouterItem(potion, 5);

        // Assert
        Assert.IsTrue(ajoute, "L'ajout de 5 potions devrait réussir.");
        Assert.AreEqual(3, Inventory.GetSlot(0).Quantite,
            "La première case devrait s'arrêter à maxPile (3).");
        Assert.AreEqual(2, Inventory.GetSlot(1).Quantite,
            "Les 2 potions restantes devraient aller dans la case suivante.");
        Assert.AreEqual(5, Inventory.Compter(potion), "Le total devrait être 5.");
    }

    [Test]
    public void Test_MaxCapacityItem_Fail()
    {
        // Arrange : remplir les 5 cases avec 5 objets différents
        var objets = new ItemData[Inventory.Capacite];
        var extra = ScriptableObject.CreateInstance<ItemData>();
        try
        {
            for (int i = 0; i < objets.Length; i++)
            {
                objets[i] = ScriptableObject.CreateInstance<ItemData>();
                Inventory.AjouterItem(objets[i]);
            }

            // Act
            bool ajoute = Inventory.AjouterItem(extra);

            // Assert
            Assert.IsFalse(ajoute, "AjouterItem devrait échouer quand les 5 cases sont prises.");
            Assert.AreEqual(0, Inventory.Compter(extra),
                "L'objet refusé ne devrait pas être dans l'inventaire.");
        }
        finally
        {
            foreach (var o in objets) if (o != null) Object.DestroyImmediate(o);
            Object.DestroyImmediate(extra);
        }
    }

    [Test]
    public void Test_AddNull_0Item()
    {
        // Act
        bool ajoutNul = Inventory.AjouterItem(null);
        bool ajoutZero = Inventory.AjouterItem(potion, 0);

        // Assert
        Assert.IsFalse(ajoutNul, "On ne devrait pas pouvoir ajouter un objet null.");
        Assert.IsFalse(ajoutZero, "On ne devrait pas pouvoir ajouter 0 objet.");
        Assert.IsNull(Inventory.GetSlot(0), "L'inventaire devrait rester vide.");
    }

    [Test]
    public void Test_RetirerItem_Diminue()
    {
        // Arrange
        Inventory.AjouterItem(potion, 2);

        // Act
        bool retire = Inventory.RetirerItem(potion);

        // Assert
        Assert.IsTrue(retire, "RetirerItem devrait réussir quand il y a une potion.");
        Assert.AreEqual(1, Inventory.Compter(potion), "Il devrait rester 1 potion.");
    }

    [Test]
    public void Test_RetirerLastItem_Empty()
    {
        // Arrange
        Inventory.AjouterItem(potion);

        // Act
        Inventory.RetirerItem(potion);

        // Assert
        Assert.IsNull(Inventory.GetSlot(0),
            "La case devrait redevenir vide quand on retire la dernière potion.");
    }

    [Test]
    public void Test_Retirer0Items_Fail()
    {
        // Arrange
        Inventory.AjouterItem(potion, 1);

        // Act
        bool retire = Inventory.RetirerItem(potion, 2);

        // Assert
        Assert.IsFalse(retire, "On ne devrait pas pouvoir retirer 2 potions quand on en a 1.");
        Assert.AreEqual(1, Inventory.Compter(potion),
            "Un retrait refusé ne devrait rien enlever.");
    }

    [Test]
    public void Test_utiliserEmpty()
    {
        // Act
        ItemData utilise = Inventory.UtiliserItem(0);

        // Assert
        Assert.IsNull(utilise, "Utiliser une case vide ne devrait rien retourner.");
    }

    [Test]
    public void Test_DeleteItemByID()
    {
        // Arrange
        Inventory.AjouterItem(potion);
        Inventory.RamassesIds.Add("level01_potion_a");

        // Act
        Inventory.Vider();

        // Assert
        Assert.AreEqual(0, Inventory.Compter(potion), "Vider devrait enlever toutes les potions.");
        Assert.IsFalse(Inventory.RamassesIds.Contains("level01_potion_a"),
            "Vider devrait aussi oublier les objets déjà ramassés (nouvelle partie).");
    }
}
