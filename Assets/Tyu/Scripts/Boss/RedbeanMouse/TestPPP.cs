using System;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class TestPPP : RedbeanController
    {
        [SerializeField] private Transform player;

        private void Start()
        {
            Initialize(player);
        }
    }
}