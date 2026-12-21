using System;
using UnityEngine;

namespace Puzventure.Rana
{
    [Serializable]
    public class Wave
    {
        public string name = "Wave 1";
        public int enemyCount = 2;
        public float spawnInterval = 2f;
        public float enemySpeed = 3f;
    }
}