using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    public class UnitManager
    {
        private static UnitManager instance;

        public static UnitManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new UnitManager();
                }
                return instance;
            }
            private set
            {
                instance = value;
            }
        }

        public List<Unit> availableUnits = new List<Unit>();
    }
}
