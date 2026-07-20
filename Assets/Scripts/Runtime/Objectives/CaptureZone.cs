using System.Collections.Generic;
using UnityEngine;


namespace Objectives
{
    public class CaptureZone : MonoBehaviour
    {
        private int owningTeam = 0;
        private HashSet<IUnit> unitsInZone;

        private void OnTriggerEnter(Collider col)
        {
            if (col.TryGetComponent(out IUnit unit))
            {
                if (unitsInZone.Contains(unit))
                {
                    return;
                }
                unitsInZone.Add(unit);
                List<int> teamsInZone = new();
                foreach (IUnit currentUnit in unitsInZone)
                {
                    int currentTeam = currentUnit.GetTeam();
                    if (!teamsInZone.Contains(currentTeam))
                    {
                        teamsInZone.Add(currentTeam);
                    }
                }
                if (teamsInZone.Count == 1)
                {
                    owningTeam = teamsInZone[0];
                }
            }
        }

        private void OnTriggerExit(Collider col)
        {
            if (col.TryGetComponent(out IUnit unit))
            {
                unitsInZone.Remove(unit);
            }
        }
    }
}

