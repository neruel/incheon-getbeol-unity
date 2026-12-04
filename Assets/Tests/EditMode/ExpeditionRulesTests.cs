using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Getbeol.Tests
{
    public class ExpeditionRulesTests
    {
        Catalog catalog;

        [SetUp]
        public void Load() => catalog = JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("Data/catalog").text);

        [Test]
        public void CatalogHasThreeCoastsAndEighteenSpecies()
        {
            Assert.AreEqual(3, catalog.stages.Length);
            Assert.AreEqual(18, catalog.creatures.Length);
            Assert.AreEqual(18, catalog.stages.SelectMany(s => s.creatures).Select(c => c.id).Distinct().Count());
            foreach (var s in catalog.stages)
            {
                Assert.AreEqual(6, s.creatures.Length, s.id);
                Assert.AreEqual(300, s.timeLimit, s.id);
                Assert.IsNotNull(s.place, s.id);
                foreach (var spot in s.creatures)
                {
                    var c = catalog.creatures.Single(x => x.id == spot.id);
                    Assert.AreEqual(s.id, c.stage, c.id);
                    Assert.IsFalse(string.IsNullOrEmpty(c.hint), c.id + " needs a clue");
                    Assert.IsFalse(string.IsNullOrEmpty(c.feature), c.id + " needs a feature");
                    Assert.That(spot.x, Is.InRange(3f, 97f), c.id);
                    Assert.That(spot.y, Is.InRange(33f, 90f), c.id + " must sit on the flat, under the horizon");
                    bool underTray = spot.y > 77 && spot.x > 27 && spot.x < 73;
                    Assert.IsFalse(underTray, c.id + " is hidden by the clue tray");
                    Assert.IsTrue(spot.HasAlt, c.id + " needs an alternate spot for replays");
                    Assert.That(spot.ax, Is.InRange(10f, 90f), c.id + " alt x (kept off cropped screen edges)");
                    Assert.That(spot.ay, Is.InRange(33f, 90f), c.id + " alt y");
                    Assert.IsFalse(spot.ay > 77 && spot.ax > 27 && spot.ax < 73, c.id + " alt is hidden by the clue tray");
                    Assert.IsNotNull(Resources.Load<Sprite>("Creatures/" + c.id), c.id + " sprite");
                }
            }
        }

        [Test]
        public void CreatureReferencesExcludeRestUrlsAndUnverifiedPopulationCounts()
        {
            var excludedCounts = new[] { "2,900", "11%", "103마리", "203만" };
            foreach (var creature in catalog.creatures)
            {
                StringAssert.DoesNotContain("/rest/", creature.url ?? "", creature.id);
                foreach (var source in creature.sources ?? System.Array.Empty<string>())
                {
                    foreach (var count in excludedCounts)
                        StringAssert.DoesNotContain(count, source ?? "", creature.id);
                }
            }
        }

        [Test]
        public void JournalMarksSpeciesSeenOnceAndPersistsIt()
        {
            const string id = "specimen";
            var journal = new Journal();
            Assert.IsTrue(journal.MarkSeen(id));
            Assert.IsFalse(journal.MarkSeen(id));

            var loaded = JsonUtility.FromJson<Journal>(JsonUtility.ToJson(journal));
            CollectionAssert.AreEqual(new[] { id }, loaded.seen);
            Assert.IsFalse(loaded.MarkSeen(id));
        }

        [Test]
        public void StarsFollowOriginalRules()
        {
            var stage = catalog.stages[0];
            var run = new FieldRun(stage, new Journal());
            for (int i = 0; i < 6; i++) run.Discover(i);
            Assert.IsTrue(run.Complete);
            Assert.AreEqual(3, run.Stars, "no hints → 3 stars");

            run = new FieldRun(stage, new Journal());
            run.UseHint(); Assert.AreEqual(3, run.Stars, "one hint → 3 stars");
            run.UseHint(); Assert.AreEqual(2, run.Stars, "two hints → 2 stars");
            run.UseHint(); Assert.IsFalse(run.UseHint(), "only three hints");
            Assert.AreEqual(0, run.HintsLeft);

            run = new FieldRun(stage, new Journal());
            bool fired = false;
            for (int i = 0; i < 301; i++) fired |= run.Tick(1);
            Assert.IsTrue(fired && run.TimedOut, "time-out is reported once");
            Assert.IsFalse(run.Tick(1), "and never again");
            Assert.AreEqual(1, run.Stars, "time-out → 1 star, never a failure");
            Assert.AreEqual(0, run.Discover(0) == Discovery.AlreadyFound ? 1 : 0, "can still discover after time-out");
        }

        [Test]
        public void DiscoveriesDistinguishNewAndRevisited()
        {
            var journal = new Journal();
            var stage = catalog.stages[1];
            var run = new FieldRun(stage, journal);
            Assert.AreEqual(Discovery.New, run.Discover(2));
            Assert.AreEqual(Discovery.AlreadyFound, run.Discover(2));
            var again = new FieldRun(stage, journal);
            Assert.AreEqual(Discovery.Revisited, again.Discover(2), "already in the journal → not registered twice");
            Assert.AreEqual(1, journal.found.Count);
        }

        [Test]
        public void SelectionSkipsFoundCreatures()
        {
            var run = new FieldRun(catalog.stages[2], new Journal());
            run.Selected = 0; run.Discover(0);
            Assert.AreEqual(1, run.Selected);
            run.Discover(3); Assert.AreEqual(1, run.Selected, "finding another creature keeps the current clue");
        }

        [Test]
        public void RecordsKeepBestStarsAndTime()
        {
            var j = new Journal();
            j.Finish("songdo", 2, 200);
            j.Finish("songdo", 3, 250);
            j.Finish("songdo", 1, 120);
            var r = j.Best("songdo");
            Assert.AreEqual(3, r.stars); Assert.AreEqual(120, r.seconds);
        }

        [Test]
        public void ExplorerRankGrowsWithCollectionAndStars()
        {
            var j = new Journal();
            Assert.AreEqual(0, ExplorerRank.Index(j));
            Assert.AreEqual(4, ExplorerRank.ToNext(j));
            foreach (var c in catalog.creatures) j.found.Add(c.id);
            foreach (var s in catalog.stages) j.Finish(s.id, 3, 100);
            Assert.AreEqual(ExplorerRank.MaxScore, ExplorerRank.Score(j));
            Assert.AreEqual(ExplorerRank.Names.Length - 1, ExplorerRank.Index(j));
            Assert.AreEqual(0, ExplorerRank.ToNext(j));
            Assert.AreEqual(1f, ExplorerRank.Progress(j));
        }

        [Test]
        public void JournalCategoryFiltersCoverAllEighteenSpeciesWithinSixPerGroup()
        {
            var expectedCounts = new[] { 5, 6, 4, 3 };
            var allIds = new System.Collections.Generic.HashSet<string>();
            for (int c = 0; c < 4; c++)
            {
                var list = JournalBook.FilterSpecies(catalog, 1, 0, c);
                Assert.AreEqual(expectedCounts[c], list.Length, "category " + c);
                Assert.LessOrEqual(list.Length, 6, "fits 3x2 grid without scrolling");
                foreach (var s in list) allIds.Add(s.id);
            }
            Assert.AreEqual(18, allIds.Count);
        }

        [Test]
        public void ReferenceResolutionSwitchesBetweenLandscapeAndPortrait()
        {
            Assert.AreEqual(new Vector2(1280, 720), GameRoot.RefSize(false));
            Assert.AreEqual(new Vector2(720, 1280), GameRoot.RefSize(true));
        }

        [Test]
        public void JournalRoundTripsThroughJson()
        {
            var j = new Journal { music = false, still = true };
            j.found.Add("nongge"); j.records.Add(new Record { id = "ganghwa", stars = 2, seconds = 99 });
            var copy = JsonUtility.FromJson<Journal>(JsonUtility.ToJson(j));
            Assert.AreEqual(2, copy.version);
            CollectionAssert.AreEqual(j.found, copy.found);
            Assert.AreEqual(99, copy.records[0].seconds);
            Assert.IsFalse(copy.music); Assert.IsTrue(copy.still);
        }
    }
}
