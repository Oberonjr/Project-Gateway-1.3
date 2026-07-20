using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gamemode
{
    public class Gamemode : MonoBehaviour
    {
        protected bool victoryAchieved;
        private void Start()
        {
            StartCoroutine(VictoryCheckLoop());
        }

        private IEnumerator VictoryCheckLoop()
        {
            while (!victoryAchieved)
            { //Check for victory every 5 seconds for optimization.
                yield return new WaitForSeconds(5);
                CheckForVictory();
            }
        }

        protected virtual void CheckForVictory()
        {

        }
    }
}