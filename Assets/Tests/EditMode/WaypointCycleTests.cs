using NUnit.Framework;

public class WaypointCycleTests
{
    // Appelle Next() plusieurs fois et vérifie chaque index attendu, dans l'ordre
    private static void AssertSequence(WaypointCycle cycle, int[] expected, string mode)
    {
        for (int i = 0; i < expected.Length; i++)
        {
            int actual = cycle.Next();
            Assert.AreEqual(expected[i], actual,
                $"[{mode}] Appel {i + 1} de Next() : attendu le waypoint {expected[i]}, obtenu {actual}.");
        }
    }

    [Test]
    public void TestPingPongFaitDemiTourAuDernierWaypoint()
    {
        // Arrange
        var cycle = new WaypointCycle(3, true);

        // Act + Assert : 0 → 1 → 2, puis retour vers 1
        AssertSequence(cycle, new[] { 1, 2, 1 }, "ping-pong");
    }

    [Test]
    public void TestPingPongFaitDemiTourAuPremierWaypoint()
    {
        // Arrange
        var cycle = new WaypointCycle(3, true);

        // Act + Assert : aller-retour complet, puis repartir vers l'avant après le waypoint 0
        AssertSequence(cycle, new[] { 1, 2, 1, 0, 1, 2 }, "ping-pong");
    }

    [Test]
    public void TestPingPongResteDansLesLimitesSurPlusieursCycles()
    {
        // Arrange
        const int count = 3;
        var cycle = new WaypointCycle(count, true);

        // Act + Assert : sur 20 appels, l'index ne sort jamais du tableau de waypoints
        for (int i = 0; i < 20; i++)
        {
            int index = cycle.Next();
            Assert.That(index, Is.InRange(0, count - 1),
                $"Appel {i + 1} : l'index {index} sort des waypoints (0 à {count - 1}).");
        }
    }

    [Test]
    public void TestBoucleRevientAuPremierWaypoint()
    {
        // Arrange
        var cycle = new WaypointCycle(3, false);

        // Act + Assert : 1 → 2 → 0 → 1 (pas de demi-tour)
        AssertSequence(cycle, new[] { 1, 2, 0, 1 }, "boucle");
    }

    [Test]
    public void TestPingPongAvecDeuxWaypoints()
    {
        // Arrange : cas limite, seulement 2 points
        var cycle = new WaypointCycle(2, true);

        // Act + Assert : va-et-vient entre 0 et 1
        AssertSequence(cycle, new[] { 1, 0, 1, 0 }, "ping-pong 2 points");
    }
}