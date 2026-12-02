using UnityEngine;

namespace FarmIdle.EditorTools
{
    // V-17: íconos blancos de los botones del HUD, dibujados por código (como el parlante de Phase9SceneBuilder): el botón los tiñe.
    // Coordenadas de 0 a 1 con Y hacia arriba. Más el globito redondo del aviso de "hay algo para reclamar".
    internal static class HudIcons
    {
        internal const string MissionsPath = Phase9SceneBuilder.UiSpritesFolder + "/icon_missions.png";
        internal const string TrophyPath = Phase9SceneBuilder.UiSpritesFolder + "/icon_trophy.png";
        internal const string GiftPath = Phase9SceneBuilder.UiSpritesFolder + "/icon_gift.png";
        internal const string SparklePath = Phase9SceneBuilder.UiSpritesFolder + "/icon_sparkle.png";
        internal const string SproutPath = Phase9SceneBuilder.UiSpritesFolder + "/icon_sprout.png";
        internal const string BadgePath = Phase9SceneBuilder.UiSpritesFolder + "/icon_badge.png";

        internal static void Create()
        {
            Phase9SceneBuilder.WriteSprite(MissionsPath, 128, Missions);
            Phase9SceneBuilder.WriteSprite(TrophyPath, 128, Trophy);
            Phase9SceneBuilder.WriteSprite(GiftPath, 128, Gift);
            Phase9SceneBuilder.WriteSprite(SparklePath, 128, Sparkle);
            Phase9SceneBuilder.WriteSprite(SproutPath, 128, Sprout);
            Phase9SceneBuilder.WriteSprite(BadgePath, 128, (x, y) => Ellipse(x, y, 0.5f, 0.5f, 0.47f, 0.47f, 0f) ? 1f : 0f);
        }

        // Portapapeles: tablero con borde, el broche arriba y dos renglones con su tilde.
        private static float Missions(float x, float y)
        {
            bool board = RoundRect(x, y, 0.5f, 0.46f, 0.31f, 0.4f, 0.08f);
            bool inner = RoundRect(x, y, 0.5f, 0.46f, 0.23f, 0.32f, 0.04f);
            if (board && !inner) return 1f;
            if (RoundRect(x, y, 0.5f, 0.86f, 0.13f, 0.07f, 0.03f)) return 1f;   // broche

            foreach (float row in new[] { 0.6f, 0.34f })
            {
                if (Segment(x, y, 0.3f, row, 0.36f, row - 0.06f, 0.035f) || Segment(x, y, 0.36f, row - 0.06f, 0.46f, row + 0.06f, 0.035f)) return 1f;
                if (Segment(x, y, 0.53f, row, 0.69f, row, 0.03f)) return 1f;
            }

            return 0f;
        }

        // Trofeo: copa (media elipse), dos asas, pie y base.
        private static float Trophy(float x, float y)
        {
            if (y <= 0.88f && Ellipse(x, y, 0.5f, 0.88f, 0.3f, 0.42f, 0f)) return 1f;
            foreach (float side in new[] { -1f, 1f })
            {
                float d = Mathf.Sqrt((x - (0.5f + side * 0.27f)) * (x - (0.5f + side * 0.27f)) + (y - 0.72f) * (y - 0.72f));
                if (Mathf.Abs(d - 0.11f) <= 0.035f && side * (x - 0.5f) > 0.22f) return 1f;
            }

            if (Mathf.Abs(x - 0.5f) <= 0.055f && y >= 0.24f && y <= 0.5f) return 1f;
            if (RoundRect(x, y, 0.5f, 0.17f, 0.21f, 0.07f, 0.03f)) return 1f;
            return 0f;
        }

        // Regalo: caja con tapa, la cinta como un corte y un moño de dos lazos.
        private static float Gift(float x, float y)
        {
            bool ribbon = Mathf.Abs(x - 0.5f) <= 0.045f;
            if (!ribbon && RoundRect(x, y, 0.5f, 0.33f, 0.3f, 0.23f, 0.03f)) return 1f;
            if (!ribbon && RoundRect(x, y, 0.5f, 0.64f, 0.37f, 0.07f, 0.03f)) return 1f;
            foreach (float side in new[] { -1f, 1f })
            {
                bool outer = Ellipse(x, y, 0.5f + side * 0.13f, 0.81f, 0.13f, 0.09f, side * -20f);
                bool hole = Ellipse(x, y, 0.5f + side * 0.13f, 0.81f, 0.07f, 0.04f, side * -20f);
                if (outer && !hole) return 1f;
            }

            return Ellipse(x, y, 0.5f, 0.77f, 0.05f, 0.05f, 0f) ? 1f : 0f;
        }

        // Destello: estrella de cuatro puntas grande y otra chica arriba a la derecha.
        private static float Sparkle(float x, float y)
        {
            return Astroid(x, y, 0.44f, 0.44f, 0.38f) || Astroid(x, y, 0.8f, 0.8f, 0.14f) ? 1f : 0f;
        }

        // Brote: montículo de tierra, tallo y dos hojas.
        private static float Sprout(float x, float y)
        {
            if (y >= 0.08f && Ellipse(x, y, 0.5f, 0.08f, 0.34f, 0.13f, 0f)) return 1f;
            if (Segment(x, y, 0.5f, 0.12f, 0.5f, 0.56f, 0.045f)) return 1f;
            if (Ellipse(x, y, 0.33f, 0.58f, 0.18f, 0.085f, 30f)) return 1f;
            return Ellipse(x, y, 0.67f, 0.7f, 0.19f, 0.09f, -30f) ? 1f : 0f;
        }

        // ---------- Formas ----------

        private static bool Ellipse(float x, float y, float cx, float cy, float rx, float ry, float degrees)
        {
            float a = -degrees * Mathf.Deg2Rad;
            float dx = x - cx, dy = y - cy;
            float u = dx * Mathf.Cos(a) - dy * Mathf.Sin(a);
            float v = dx * Mathf.Sin(a) + dy * Mathf.Cos(a);
            return (u / rx) * (u / rx) + (v / ry) * (v / ry) <= 1f;
        }

        private static bool RoundRect(float x, float y, float cx, float cy, float halfW, float halfH, float radius)
        {
            float qx = Mathf.Abs(x - cx) - (halfW - radius);
            float qy = Mathf.Abs(y - cy) - (halfH - radius);
            float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
            return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) <= radius;
        }

        private static bool Segment(float x, float y, float ax, float ay, float bx, float by, float halfThickness)
        {
            var p = new Vector2(x - ax, y - ay);
            var d = new Vector2(bx - ax, by - ay);
            float t = Mathf.Clamp01(Vector2.Dot(p, d) / d.sqrMagnitude);
            return (p - d * t).magnitude <= halfThickness;
        }

        private static bool Astroid(float x, float y, float cx, float cy, float radius)
        {
            float u = Mathf.Abs(x - cx) / radius, v = Mathf.Abs(y - cy) / radius;
            return Mathf.Pow(u, 0.6f) + Mathf.Pow(v, 0.6f) <= 1f;
        }
    }
}
