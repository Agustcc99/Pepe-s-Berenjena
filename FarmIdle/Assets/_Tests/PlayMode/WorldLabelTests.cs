using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace FarmIdle.Tests
{
    // Los carteles de los pads de una misma fila no pueden pisarse, en ninguno de los dos idiomas (V-15: con la fuente nueva se
    // encimaban los de los pedidos). Se mira cada partida recién empezada, que es cuando más pads muestran frases largas.
    public class WorldLabelTests
    {
        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return GameBoot.CleanUp();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Loc.SetLanguage(GameLanguage.Spanish);
            yield return GameBoot.CleanUp();
        }

        [UnityTest]
        public IEnumerator PadLabelsOfTheSameRow_DoNotOverlap_InEitherLanguage()
        {
            yield return GameBoot.BootToReady();
            yield return null;
            Assert.IsTrue(GameManager.Instance.StartPlaying());

            var overlaps = new StringBuilder();
            foreach (GameLanguage language in new[] { GameLanguage.Spanish, GameLanguage.English })
            {
                Loc.SetLanguage(language);
                yield return new WaitForSecondsRealtime(0.6f);   // los pads reescriben su cartel unas 5 veces por segundo

                // Los tres tipos de pad que llevan cartel.
                var labels = new List<TMP_Text>();
                labels.AddRange(Object.FindObjectsByType<PurchasePad>(FindObjectsInactive.Exclude).Select(pad => pad.Label));
                labels.AddRange(Object.FindObjectsByType<DwellPad>(FindObjectsInactive.Exclude).Select(pad => pad.Label));
                labels.AddRange(Object.FindObjectsByType<PerkPad>(FindObjectsInactive.Exclude).Select(pad => pad.Label));
                labels = labels.Where(label => label != null && label.gameObject.activeInHierarchy && !string.IsNullOrEmpty(label.text))
                    .OrderBy(label => label.transform.parent.name).ToList();
                Assert.Greater(labels.Count, 15, "Tiene que haber pads con cartel.");

                for (int i = 0; i < labels.Count; i++)
                {
                    for (int j = i + 1; j < labels.Count; j++)
                    {
                        Vector3 delta = labels[j].transform.parent.position - labels[i].transform.parent.position;
                        if (Mathf.Abs(delta.z) > 0.5f) continue;

                        float room = Mathf.Abs(delta.x) - (Width(labels[i]) + Width(labels[j])) * 0.5f;
                        if (room < 0f)
                        {
                            overlaps.Append('\n').Append(language).Append(' ').Append(labels[i].transform.parent.name).Append(" / ")
                                .Append(labels[j].transform.parent.name).Append(": ").Append((-room).ToString("0.00"));
                        }
                    }
                }
            }

            Assert.IsEmpty(overlaps.ToString(), "Carteles encimados:" + overlaps);
        }

        private static float Width(TMP_Text label)
        {
            label.ForceMeshUpdate();
            return label.textBounds.size.x * label.transform.lossyScale.x;
        }
    }
}
