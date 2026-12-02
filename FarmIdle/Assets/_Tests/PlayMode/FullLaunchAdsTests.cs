using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FarmIdle.Tests
{
    // Reglas de CrazyGames para el Full Launch (docs.crazygames.com, requirements/ads y sdk/game, leídas el 2026-11-30), con el servicio web
    // real (WebAdService) sobre un puente falso, el AdsManager, el PortalManager y el AudioManager sin cargar el nivel:
    //   - con bloqueador de anuncios no se ofrece el video (nunca un botón que no hace nada) y el motivo es AdBlocked (el pad avisa);
    //   - el audio se calla cuando el video EMPIEZA (aviso "started"), no al pedirlo; sin anuncio nunca se calla;
    //   - el silencio del portal (muteAudio) calla el juego y se levanta al sacarlo.
    public class FullLaunchAdsTests
    {
        private sealed class FakeBridge : IWebAdBridge
        {
            public bool Ready = true;
            public bool Blocked;
            public int Shown;
            public int LastRequestId;

            public bool IsReady(string placement) { return Ready; }

            public bool AdBlocked => Blocked;

            public void Show(string placement, int requestId, string gameObjectName, string methodName)
            {
                Shown++;
                LastRequestId = requestId;
            }
        }

        private FieldTestWorld _world;
        private AdsRig _rig;
        private FakeBridge _bridge;
        private PortalManager _portal;
        private AudioManager _audio;
        private bool _portalMuted;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _world = FieldTestWorld.Create(1, 5f);
            _bridge = new FakeBridge();
            _rig = AdsRig.Create(_world, new WebAdService(_bridge, "AdsManager", "OnWebAdResult"));
            _portalMuted = false;

            _portal = new GameObject("PortalManager").AddComponent<PortalManager>();
            _portal.transform.SetParent(_world.Root.transform, false);
            _portal.Initialize(_ => { }, () => _portalMuted);

            // El audio escucha al AdsManager y al PortalManager que ya existen (por eso va último, como en el Bootstrapper).
            _audio = new GameObject("AudioManager").AddComponent<AudioManager>();
            _audio.transform.SetParent(_world.Root.transform, false);
            _audio.Initialize(_rig.Config, seed: 1);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_audio != null) Object.DestroyImmediate(_audio.gameObject);
            if (_portal != null) Object.DestroyImmediate(_portal.gameObject);
            _rig.Destroy();
            _world.Destroy();
            Time.timeScale = 1f;
            AudioListener.pause = false;
            yield return null;
        }

        [UnityTest]
        public IEnumerator WithAnAdBlocker_TheVideoIsNotOffered_AndTheReasonIsAdBlocked()
        {
            _bridge.Blocked = true;

            Assert.AreEqual(AdRequestStatus.AdBlocked, _rig.Ads.Evaluate(_rig.Fert));
            Assert.AreEqual(AdRequestStatus.AdBlocked, _rig.Ads.TryRequest(_rig.Fert));
            Assert.AreEqual(0, _bridge.Shown, "No se pide ningún anuncio.");
            Assert.AreEqual(GameState.Playing, _world.Game.State, "El juego sigue: nunca se bloquea a quien usa bloqueador.");

            _bridge.Blocked = false;
            Assert.AreEqual(AdRequestStatus.Ready, _rig.Ads.Evaluate(_rig.Fert), "Sin bloqueador vuelve a ofrecerse.");
            yield break;
        }

        [UnityTest]
        public IEnumerator TheAudio_GoesSilentWhenTheVideoStarts_NotWhenItIsRequested()
        {
            // Sin anuncio (error antes de empezar): el audio nunca se calla.
            Assert.AreEqual(AdRequestStatus.Started, _rig.Ads.TryRequest(_rig.Fert));
            Assert.AreEqual(GameState.AdShowing, _world.Game.State, "El juego se pausa al pedir.");
            Assert.IsFalse(_audio.ListenerPaused, "Pedido pero sin empezar: el audio sigue.");
            _rig.Ads.OnWebAdResult(_bridge.LastRequestId + "|nofill");
            Assert.AreEqual(GameState.Playing, _world.Game.State);
            Assert.IsFalse(_audio.ListenerPaused);

            // Con video: se calla al empezar y vuelve al terminar.
            Assert.AreEqual(AdRequestStatus.Started, _rig.Ads.TryRequest(_rig.Fert));
            Assert.IsFalse(_audio.ListenerPaused);
            _rig.Ads.OnWebAdResult(_bridge.LastRequestId + "|started");
            Assert.IsTrue(_audio.ListenerPaused, "El video empezó: el juego se calla.");
            Assert.AreEqual(GameState.AdShowing, _world.Game.State, "Empezar no termina el anuncio.");

            _rig.Ads.OnWebAdResult(_bridge.LastRequestId + "|rewarded");
            Assert.AreEqual(GameState.Playing, _world.Game.State);
            Assert.IsFalse(_audio.ListenerPaused, "Terminado, vuelve el audio.");
            Assert.AreEqual(1, _rig.Fertilizer.Stock, "Completo: se otorga.");
            yield break;
        }

        // D-16: el panel de oferta pausa el juego (el botón del video no queda en pleno juego) y ofrece la alternativa en monedas.
        [UnityTest]
        public IEnumerator TheOfferPanel_PausesTheGame_AndOffersVideoCoinsOrNothing()
        {
            long price = _rig.Ads.CoinPrice(_rig.Turbo);
            Assert.AreEqual(100L, price, "Turbo: el precio del fertilizante x 1.");
            Assert.AreEqual(0L, _rig.Ads.CoinPrice(null));

            var opened = 0;
            var closed = 0;
            _rig.Ads.OfferOpened += _ => opened++;
            _rig.Ads.OfferClosed += _ => closed++;

            // Abrir: pausa, y para el panel el video sigue "listo" aunque el juego no esté en Playing.
            Assert.IsTrue(_rig.Ads.TryOpenOffer(_rig.Turbo));
            Assert.AreEqual(GameState.Paused, _world.Game.State);
            Assert.AreSame(_rig.Turbo, _rig.Ads.OpenOffer);
            Assert.AreEqual(AdRequestStatus.Ready, _rig.Ads.Evaluate(_rig.Turbo));
            Assert.AreEqual(AdRequestStatus.NotPlaying, _rig.Ads.Evaluate(_rig.Fert), "Otra recompensa no se puede pedir con el panel abierto.");
            Assert.IsFalse(_rig.Ads.TryOpenOffer(_rig.Fert), "Un panel a la vez.");

            // No, gracias.
            _rig.Ads.DeclineOffer();
            Assert.AreEqual(GameState.Playing, _world.Game.State);
            Assert.IsNull(_rig.Ads.OpenOffer);

            // Comprar con monedas: cobra y otorga, sin anuncio.
            long before = _rig.Economy.Balance;
            Assert.IsTrue(_rig.Ads.TryOpenOffer(_rig.Turbo));
            Assert.IsTrue(_rig.Ads.AcceptOfferCoins());
            Assert.AreEqual(GameState.Playing, _world.Game.State);
            Assert.AreEqual(before - price, _rig.Economy.Balance);
            Assert.IsTrue(_rig.Buffs.IsActive(_rig.Turbo));
            Assert.AreEqual(0, _bridge.Shown);
            Assert.IsFalse(_rig.Ads.CanBuyWithCoins(_rig.Turbo), "Con el Turbo activo no se vende otro.");

            // Ver video: cierra el panel y pide el anuncio (el juego pasa de Paused a AdShowing).
            Assert.IsTrue(_rig.Ads.TryOpenOffer(_rig.Fert));
            Assert.AreEqual(AdRequestStatus.Started, _rig.Ads.AcceptOfferVideo());
            Assert.AreEqual(GameState.AdShowing, _world.Game.State);
            Assert.AreEqual(1, _bridge.Shown);
            _rig.Ads.OnWebAdResult(_bridge.LastRequestId + "|rewarded");
            Assert.AreEqual(1, _rig.Fertilizer.Stock);

            // Sin video (enfriamientos) pero con monedas: se abre igual, por la alternativa. Si otra cosa saca al juego de la pausa, se cierra solo.
            Assert.AreNotEqual(AdRequestStatus.Ready, _rig.Ads.Evaluate(_rig.Fert));
            Assert.IsTrue(_rig.Ads.TryOpenOffer(_rig.Fert), "Alcanza para comprarlo: el panel se abre aunque no haya video.");
            _world.Game.Resume();
            yield return null;
            Assert.IsNull(_rig.Ads.OpenOffer);

            Assert.AreEqual(opened, closed, "Cada panel abierto se cerró.");
        }

        [UnityTest]
        public IEnumerator ThePortalMute_SilencesTheGame_AndIsReadEveryHalfSecond()
        {
            Assert.IsFalse(_audio.ListenerPaused);

            _portalMuted = true;
            _portal.CheckMuteNow();
            Assert.IsTrue(_portal.PortalMuted);
            Assert.IsTrue(_audio.ListenerPaused, "El portal pidió silencio.");

            _portalMuted = false;
            _portal.CheckMuteNow();
            Assert.IsFalse(_audio.ListenerPaused, "El portal sacó el silencio.");

            // Sin llamarlo a mano: el PortalManager lo lee solo cada MuteCheckSeconds.
            _portalMuted = true;
            yield return new WaitForSecondsRealtime(PortalManager.MuteCheckSeconds + 0.3f);
            Assert.IsTrue(_audio.ListenerPaused, "Se enteró solo.");

            // Con el silencio del portal puesto, una pausa y su vuelta no lo levantan.
            _world.Game.Pause();
            _world.Game.Resume();
            Assert.IsTrue(_audio.ListenerPaused, "Sigue el silencio del portal.");
        }
    }
}
