using NUnit.Framework;
using UnityEngine;

namespace FarmIdle.Tests
{
    // Columna izquierda del HUD: los botones apagados no dejan hueco y los de abajo suben.
    public class LeftButtonColumnTests
    {
        private GameObject _root;

        [TearDown]
        public void TearDown()
        {
            if (_root != null) Object.Destroy(_root);
        }

        private RectTransform Button(string name, float height)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(_root.transform, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.sizeDelta = new Vector2(300f, height);
            rect.anchoredPosition = new Vector2(20f, 0f);
            return rect;
        }

        [Test]
        public void HiddenButton_LeavesNoGap_AndTheOnesBelowMoveUp()
        {
            _root = new GameObject("Column", typeof(RectTransform));
            RectTransform missions = Button("Missions", 84f);
            RectTransform season = Button("Season", 110f);
            RectTransform shop = Button("Shop", 110f);
            var column = _root.AddComponent<LeftButtonColumn>();
            column.Configure(new[] { missions, season, shop }, -208f, 24f);

            Assert.AreEqual(-250f, missions.anchoredPosition.y, 1e-3f, "Misiones va pegado a la barra de nivel.");
            Assert.AreEqual(-371f, season.anchoredPosition.y, 1e-3f, "Temporada, debajo con su espacio.");
            Assert.AreEqual(-505f, shop.anchoredPosition.y, 1e-3f, "Semillas, debajo de Temporada.");

            season.gameObject.SetActive(false);   // todavía no hay temporada que cerrar
            column.Restack();
            Assert.AreEqual(-371f, shop.anchoredPosition.y, 1e-3f, "Sin Temporada, Semillas sube a su lugar.");

            missions.gameObject.SetActive(false);   // misiones del día reclamadas
            column.Restack();
            Assert.AreEqual(-263f, shop.anchoredPosition.y, 1e-3f, "Sin Misiones, Semillas ocupa el primer lugar.");
            Assert.AreEqual(20f, shop.anchoredPosition.x, 1e-3f, "La columna no mueve los botones de costado.");

            missions.gameObject.SetActive(true);
            column.Restack();
            Assert.AreEqual(-250f, missions.anchoredPosition.y, 1e-3f, "Misiones vuelve arriba.");
            Assert.AreEqual(-371f, shop.anchoredPosition.y, 1e-3f, "y Semillas baja de nuevo.");
        }
    }
}
