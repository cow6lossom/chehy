using System;
using System.Collections.Generic;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss
{
    public class PatternCoolTimeChecker
    {
        public Dictionary<AttackEnum, PatternCoolTimer> dict;
        public Dictionary<AttackEnum, bool> lockedDict;

        public PatternCoolTimeChecker()
        {
            dict = new();
            lockedDict = new();
        }
        
        
        public void AddCoolTimer(AttackEnum type, AttackSettingSO data)
        {
            PatternCoolTimer timer = new(data);
            dict.Add(type, timer);
            lockedDict.Add(type, false);
        }
        public bool CheckCoolTime(AttackEnum type)
        {
            try
            {
                return !lockedDict[type] && dict[type].CheckCoolTime();
            }
            catch (KeyNotFoundException)
            {
                Debug.Log(type);
                throw;
            }
        }
        
        public void ResetLastAtk(AttackEnum type) => dict[type].SetLastAtk();
        public void ChangeLockState(AttackEnum key, bool state) =>  lockedDict[key] = state;
        
    }

    public class PatternCoolTimer
    {
        private float _lastAtkTime;
        private float _coolTime;
        
        public PatternCoolTimer(AttackSettingSO setting)
        {
            _lastAtkTime = 0f;
            _coolTime = setting.CoolTime;
        }
        
        public bool CheckCoolTime()
        {
            return _lastAtkTime + _coolTime < Time.time;
        }
        
        public void SetLastAtk()
        {
            _lastAtkTime = Time.time;
        }
        
        
        
    }
}