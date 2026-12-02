using System;

namespace FarmIdle
{
    // Cómo terminó un anuncio con recompensa. Solo Rewarded da la recompensa.
    public enum AdResult
    {
        Rewarded,   // el jugador completó el anuncio: recompensa ganada
        Closed,     // lo cerró / lo saltó antes de completarlo: nada
        Failed,     // error al cargar o mostrar: nada
        NoFill      // no había anuncio disponible: nada
    }

    // La puerta con quien muestra los anuncios (un SDK, una página web, o un simulador). AdsManager es el ÚNICO que la usa: el
    // resto del juego pide la recompensa a AdsManager y se entera del resultado por sus eventos. Hay tres implementaciones:
    //   - MockAdService:  simulado, configurable (Editor, pruebas y builds de desarrollo sin SDK).
    //   - WebAdService:   WebGL; llama al puente JS (Assets/Plugins/WebGL/FarmIdleWeb.jslib), que muestra un anuncio simulado
    //                     o delega en un adaptador de portal (window.FarmIdleAdAdapter) cuando exista.
    //   - AdMobAdService: Android; necesita el plugin oficial de Google Mobile Ads (define FARMIDLE_ADMOB).
    public interface IAdService
    {
        string Name { get; }

        // true si hay un anuncio listo para ese placement. Nunca muestra nada.
        bool IsReady(string placement);

        // Muestra un anuncio con recompensa y avisa el resultado UNA sola vez con 'onFinished' (puede llamarse dentro de la
        // misma llamada, por ejemplo con NoFill). Si ya hay uno en pantalla, avisa Failed. Nunca tira excepciones por un fallo del SDK.
        void ShowRewarded(string placement, Action<AdResult> onFinished);

        // AdsManager lo llama en cada frame con el tiempo sin escala. Los servicios que simulan una duración lo usan; los SDK
        // reales lo ignoran.
        void Tick(float unscaledDeltaSeconds);
    }

    // Opcional: un servicio que sabe si el jugador tiene un bloqueador de anuncios (la web con CrazyGames). Con bloqueador no se ofrece el
    // video (nunca un botón que no hace nada) y se avisa por qué (regla de CrazyGames para el Full Launch).
    public interface IAdBlockAware
    {
        bool AdBlocked { get; }
    }

    // Opcional: un servicio que avisa cuándo el video EMPIEZA de verdad (no cuando se pide). CrazyGames pide callar el audio recién ahí.
    // Los servicios que no lo implementan se consideran empezados apenas se piden (el audio se calla al pedir).
    public interface IAdPlaybackAware
    {
        // true desde que el video del pedido en curso empezó hasta que termina.
        bool PlaybackStarted { get; }
    }
}
