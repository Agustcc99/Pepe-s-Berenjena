using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FarmIdle.Tests
{
    // V-08: la onda dorada del suelo. Un RingFeedback con su pool propio; el aviso de compra se simula llamando al manejador.
    public class RingFeedbackTests
    {
        private FieldTestWorld _world;
        private GameObject _ring;
        private GameObject _ringObject;
        private RingFeedback _feedback;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _world = FieldTestWorld.Create(1, 0.6f);

            _ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _ring.SetActive(false);

            _ringObject = new GameObject("RingFeedback");
            _ringObject.SetActive(false);
            _feedback = _ringObject.AddComponent<RingFeedback>();
            TestReflection.Set(_feedback, "ringPrefab", _ring);
            TestReflection.Set(_feedback, "prewarm", 2);
            TestReflection.Set(_feedback, "seconds", 0.2f);
            _ringObject.SetActive(true);
            yield return null;
        }

        [TearDown]
        public void TearDown()
        {
            if (_ringObject != null) Object.DestroyImmediate(_ringObject);
            if (_ring != null) Object.DestroyImmediate(_ring);
            _world.Destroy();
        }

        private void Purchase(Vector3 position)
        {
            MethodInfo handler = typeof(RingFeedback).GetMethod("OnPurchased", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(handler, "RingFeedback.OnPurchased");
            handler.Invoke(_feedback, new object[] { position });
        }

        [UnityTest]
        public IEnumerator APurchase_OpensARing_AndItReturnsToThePool()
        {
            Purchase(new Vector3(3f, 0f, 4f));
            Assert.AreEqual(1, _feedback.ActiveRings);

            yield return new WaitForSecondsRealtime(0.4f);

            Assert.AreEqual(0, _feedback.ActiveRings);
            Assert.IsTrue(_world.Pools.TryGetStats(_ring, out PoolStats stats));
            Assert.AreEqual(0, stats.Active);
            Assert.AreEqual(0, stats.Misses, "El Prewarm alcanzó: no debería haber instancias nuevas durante el juego.");
        }

        [UnityTest]
        public IEnumerator MoreRingsThanSlots_DoNotCreateInstances()
        {
            for (int i = 0; i < 4; i++) Purchase(Vector3.zero);   // 4 ondas con 2 lugares

            Assert.AreEqual(2, _feedback.ActiveRings);
            Assert.IsTrue(_world.Pools.TryGetStats(_ring, out PoolStats stats));
            Assert.AreEqual(0, stats.Misses);

            yield return null;
        }

        [UnityTest]
        public IEnumerator DisablingTheFeedback_ReturnsEverythingToThePool()
        {
            Purchase(Vector3.zero);
            _ringObject.SetActive(false);

            Assert.IsTrue(_world.Pools.TryGetStats(_ring, out PoolStats stats));
            Assert.AreEqual(0, stats.Active);

            yield return null;
        }
    }
}
