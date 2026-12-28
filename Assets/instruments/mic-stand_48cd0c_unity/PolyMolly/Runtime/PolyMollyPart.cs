// PolyMollyPart.cs — Poly Molly moving part (a door, lid, drawer, hatch, wheel …), added by PolyMollyPostprocessor.cs to
// the part's own child of the prefab. That child's origin is the hinge / axle and the file has it at rest (closed).
//   GetComponentInChildren<PolyMolly.PolyMollyPart>() or transform.Find("door").GetComponent<PolyMolly.PolyMollyPart>()
//   part.SetOpen(1f);                  // 0 = rest (closed), 1 = open: a hinge turns, a slide moves
//   part.SetAmount(-45f);              // degrees (a hinge) or metres (a slide) from rest, kept inside min..max
//   wheel.Spin(360f * Time.deltaTime); // turns a wheel / rotor about its axle (degrees, adds up)
// A part may hang under another (pm.json "parent": a front wheel under its steering pivot, an empty transform): its
// transform is a child of that one, so steer.SetOpen(1f) carries the wheel along and wheel.Spin turns it in its own,
// steered frame.
using UnityEngine;

namespace PolyMolly
{
    [DisallowMultipleComponent]
    public class PolyMollyPart : MonoBehaviour
    {
        [Tooltip("rotate (a hinge), slide or spin (a wheel / rotor)")] public string kind = "rotate";
        [Tooltip("local axis of the turn / slide")] public Vector3 axis = Vector3.up;
        [Tooltip("degrees (rotate) or metres (slide) from the rest pose")] public float min, max;
        [Tooltip("the amount that is fully open (degrees or metres)")] public float open;
        [Tooltip("a wheel's radius in metres (0 otherwise)")] public float radius;
        [Tooltip("the recipe part and the setting it is linked to")] public string part, param;

        bool hasRest; Vector3 restPosition; Quaternion restRotation;
        public float Amount { get; private set; }

        void Awake() => CaptureRest();
        void CaptureRest() { if (hasRest) return; restPosition = transform.localPosition; restRotation = transform.localRotation; hasRest = true; }

        /// <summary>0 = rest (closed, as in the file), 1 = fully open.</summary>
        public void SetOpen(float t) => SetAmount(Mathf.Clamp01(t) * open);

        /// <summary>Degrees (rotate) or metres (slide) from the rest pose, clamped to min..max.</summary>
        public void SetAmount(float amount)
        {
            CaptureRest();
            if (max > min) amount = Mathf.Clamp(amount, min, max);
            Amount = amount;
            if (kind == "slide") transform.localPosition = restPosition + restRotation * (axis.normalized * amount);
            else transform.localRotation = restRotation * Quaternion.AngleAxis(amount, axis);
        }

        /// <summary>Turns a wheel / rotor about its axle by degrees (adds up).</summary>
        public void Spin(float degrees) { CaptureRest(); transform.localRotation *= Quaternion.AngleAxis(degrees, axis); }
    }
}
