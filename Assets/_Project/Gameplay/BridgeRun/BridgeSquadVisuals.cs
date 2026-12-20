using System.Collections.Generic;
using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>
    /// Shows a capped, pooled formation of supporting units behind the lead hero.
    /// The squad count remains authoritative in BridgeRunSession; these are presentation-only followers.
    /// </summary>
    public sealed class BridgeSquadVisuals : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private GameObject unitPrefab;
        [SerializeField, Range(1, 40)] private int visibleUnitCap = 18;
        [SerializeField, Min(0.1f)] private float horizontalSpacing = 0.75f;
        [SerializeField, Min(0.1f)] private float rowSpacing = 0.85f;
        [SerializeField, Min(0f)] private float followDistance = 1.5f;
        [SerializeField] private float verticalOffset = -0.81f;

        private readonly List<Transform> units = new List<Transform>();
        private int activeCount;

        private void Awake()
        {
            if (unitPrefab == null)
            {
                Debug.LogWarning("BridgeSquadVisuals has no unit prefab assigned.", this);
                return;
            }

            for (int i = 0; i < visibleUnitCap; i++)
            {
                GameObject unit = Instantiate(unitPrefab, transform);
                unit.name = $"SquadUnit_{i + 1:00}";
                unit.transform.localScale = Vector3.one * 0.42f;
                unit.SetActive(false);
                units.Add(unit.transform);
            }
        }

        private void OnEnable()
        {
            if (session == null)
                return;

            session.SquadCountChanged.AddListener(UpdateSquadCount);
            UpdateSquadCount(session.SquadCount);
        }

        private void OnDisable()
        {
            if (session != null)
                session.SquadCountChanged.RemoveListener(UpdateSquadCount);
        }

        private void LateUpdate()
        {
            const int columns = 3;
            for (int i = 0; i < activeCount; i++)
            {
                int row = i / columns;
                int column = i % columns;
                float x = (column - (columns - 1) * 0.5f) * horizontalSpacing;
                float z = -followDistance - row * rowSpacing;
                units[i].localPosition = new Vector3(x, verticalOffset, z);
            }
        }

        private void UpdateSquadCount(int count)
        {
            activeCount = Mathf.Min(Mathf.Max(0, count), units.Count);
            for (int i = 0; i < units.Count; i++)
                units[i].gameObject.SetActive(i < activeCount);
        }

        private void OnValidate()
        {
            visibleUnitCap = Mathf.Clamp(visibleUnitCap, 1, 40);
            horizontalSpacing = Mathf.Max(0.1f, horizontalSpacing);
            rowSpacing = Mathf.Max(0.1f, rowSpacing);
            followDistance = Mathf.Max(0f, followDistance);
        }
    }
}