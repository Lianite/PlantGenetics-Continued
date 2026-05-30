using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace PlantGenetics.PottingBench.UI
{
    public class Dialog_InspectGenetics : Window
    {
        private readonly CloneData _clone;
        private readonly List<CloneData> _allClones;
        private Vector2 _scroll;

        public Dialog_InspectGenetics(CloneData clone, List<CloneData> allClones)
        {
            _clone = clone;
            _allClones = allClones;
            closeOnCancel = true;
            forcePause = true;
            doCloseButton = true;
        }

        public override Vector2 InitialSize => new(420f, Mathf.Min(500f, Verse.UI.screenHeight - 80f));

        public override void DoWindowContents(Rect inRect)
        {
            var rect = inRect.ContractedBy(10f);
            rect.height -= CloseButSize.y;

            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;

            Widgets.Label(new Rect(rect.x, rect.y, rect.width, 24f),
                "GeneticsFor".Translate() + ": " + (_clone.newName ?? _clone.PlantDef));
            float y = rect.y + 28f;

            Widgets.Label(new Rect(rect.x, y, rect.width, 22f), "Traits");
            y += 22f;

            Widgets.DrawLineHorizontal(rect.x, y, rect.width);
            y += 6f;

            var sorted = CollectTraits().OrderBy(kv => kv.Key).ToList();

            var listRect = new Rect(rect.x, y, rect.width, rect.yMax - y);
            var viewRect = new Rect(0f, 0f, listRect.width - 16f, Mathf.Max(sorted.Count * 22f, listRect.height));
            Widgets.BeginScrollView(listRect, ref _scroll, viewRect);

            float yy = 0f;
            foreach (var (label, count) in sorted)
            {
                string line = count > 1 ? $"  • {label} x{count}" : $"  • {label}";
                Widgets.Label(new Rect(0f, yy, viewRect.width, 20f), line);
                yy += 22f;
            }

            Widgets.EndScrollView();
            Text.Anchor = TextAnchor.UpperLeft;
        }

        private Dictionary<string, int> CollectTraits()
        {
            var clonesDict = new Dictionary<string, CloneData>();
            foreach (var data in _allClones)
                if (data.defName != null)
                    clonesDict[data.defName] = data;

            var traits = new Dictionary<string, int>();
            var current = _clone;
            while (current != null)
            {
                if (current.Trait != null)
                {
                    var label = current.Trait.LabelCap.ToString();
                    if (!traits.TryAdd(label, 1))
                        traits[label]++;
                }
                if (!clonesDict.TryGetValue(current.PlantDef, out current))
                    break;
            }
            return traits;
        }
    }
}
