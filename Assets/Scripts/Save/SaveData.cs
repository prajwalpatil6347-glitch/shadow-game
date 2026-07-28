using System.Collections.Generic;
using UnityEngine;

namespace ShadowEscape.Save
{
    [System.Serializable]
    public class SaveData
    {
        [Header("Player Data")]
        public float[] playerPosition = new float[3];
        public float currentHealth;
        public int currentCredits;

        [Header("Inventory Data")]
        // Simplified for JSON. In a real game, save item IDs and amounts.
        public List<string> inventoryItemIDs = new List<string>();
        public List<int> inventoryItemAmounts = new List<int>();

        [Header("World Data")]
        // e.g. "Level_1_Door_01" -> true (open)
        public List<string> booleanKeys = new List<string>();
        public List<bool> booleanValues = new List<bool>();

        public void SetPlayerPosition(Vector3 pos)
        {
            playerPosition[0] = pos.x;
            playerPosition[1] = pos.y;
            playerPosition[2] = pos.z;
        }

        public Vector3 GetPlayerPosition()
        {
            return new Vector3(playerPosition[0], playerPosition[1], playerPosition[2]);
        }
    }
}
