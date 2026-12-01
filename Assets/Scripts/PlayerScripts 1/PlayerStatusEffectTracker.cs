using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Lumin;

public class PlayerStatusEffectTracker : MonoBehaviour
{
    private PlayerStatusEffects statusEffects;
    public static event Action<float> onSwarmStatusValueChanged;
    public static event Action<float> onPoisonStatusValueChanged;
    public static event Action<float> onShockStatusValueChanged;
    public static event Action<float> onTrappedStatusValueChanged;
    public static event Action<float> onCaffeinatedValueChanged;

    public static event Action<StatusEffect> onPlayerStatusChanged;


    #region Swarmed Status
    private static float _swarmStatus = 0.0f;
    private float _swarmStatusLimit = 100.0f;
    private float _swarmDecreaseVal = 1f;
    private float _swarmedDecreaseRate = 1f;
    public bool swarmed = false;
    private Coroutine _swarmDecreaseCoroutine;
    public float swarmStatus
    {
        get {return _swarmStatus;}
        set
        {
            _swarmStatus = Mathf.Clamp(value, 0, _swarmStatusLimit + 20); //+20 as a buffer incase the swarm overcaps
            onSwarmStatusValueChanged?.Invoke(_swarmStatus); //Subscribe to delegate in UI script to update UI
            if (_swarmStatus > 0 && _swarmDecreaseCoroutine == null)
            {
                _swarmDecreaseCoroutine = StartCoroutine(DecreaseSwarmStatus());
            }
        }
    }
    #endregion

    #region Poison Status
    private static float _poisonStatus = 0.0f;
    private float _poisonStatusLimit = 100.0f;
    private float _poisonDecreaseVal = 1f; //Optimize later into a combined var with swarm
    private float _poisonedDecreaseRate = 1f;
    public bool poisoned;
    private Coroutine _poisonDecreaseCoroutine;
    public float poisonStatus
    {
        get {return _poisonStatus;}
        set
        {
            _poisonStatus = Mathf.Clamp(value, 0, _poisonStatusLimit + 10);
            onPoisonStatusValueChanged?.Invoke(_poisonStatus); //Subscribe to delegate in UI script to update UI
            if(_poisonStatus > 0 && _poisonDecreaseCoroutine == null)
            {
                //TODO: Setup poison status
                _poisonDecreaseCoroutine = StartCoroutine(DecreasePoisonStatus());
            }
        }
    }
    #endregion

    #region Shocked Status
    private static float _shockedStatus = 0.0f;
    private float _shockStatusLimit = 100f;
    private float _shockDecreaseVal = 20f;
    private float _shockedDecreaseRate = 1f;
    public bool shocked;
    private Coroutine _shockDecreaseCoroutine;
    public float shockedStatus
    {
        get { return _shockedStatus; }
        set
        {
            _shockedStatus = Mathf.Clamp(value, 0, _shockStatusLimit);
            onShockStatusValueChanged?.Invoke(_shockedStatus);
            if(_shockedStatus > 0 && _shockDecreaseCoroutine == null)
            {
                _shockDecreaseCoroutine = StartCoroutine(DecreaseShockStatus());
            }
        }
    }
    #endregion
    
    #region Trapped Status
    private static float _trappedStatus = 0.0f;
    private float _trappedStatusLimit = 100.0f;
    private float _trappedDecreaseVal = 17f;
    private float _trappededDecreaseRate = 1f;
    public bool trapped = false;
    private Coroutine _trappedDecreaseCoroutine;
    public float trappedStatus
    {
        get {return _trappedStatus;}
        set
        {
            _trappedStatus = Mathf.Clamp(value, 0, _trappedStatusLimit);
            onTrappedStatusValueChanged?.Invoke(_trappedStatus); //Subscribe to delegate in UI script to update UI
            if (_trappedStatus > 0 && _trappedDecreaseCoroutine == null)
            {
                _trappedDecreaseCoroutine = StartCoroutine(DecreaseTrappedStatus());
            }
        }
    }
    #endregion

    #region Caffeinated Status

    private static float _caffeinatedStatus = 0.0f;
    private float _caffeinatedStatusLimited = 100f;
    private float _caffeinatedDecreaseVal = 20f;
    private float _caffeinatedDecreaseRate = 1f;
    public bool caffeinated = false;
    private Coroutine _caffeinatedDecreaseCoroutine;

    public float caffeinatedStatus
    {
        get {return _caffeinatedStatus;}
        set
        {
            _caffeinatedStatus = Mathf.Clamp(value, 0, _caffeinatedStatusLimited);
            onCaffeinatedValueChanged?.Invoke(_caffeinatedStatus);
            if(_caffeinatedStatus > 0 && _caffeinatedDecreaseCoroutine == null)
            {
                _caffeinatedDecreaseCoroutine = StartCoroutine(DecreaseCaffeinatedStatus());
            }
        }
    }
    #endregion

    public enum StatusEffect {SWARMED, POISONED, SHOCKED, TRAPPED, CAFFEINATED};

    private void Awake()
    {
        statusEffects = gameObject.GetComponent<PlayerStatusEffects>();
    }
    public void AddToStatus(StatusEffect status, float value)//Call in other scripts to add to status
    {
        switch(status)
        {
            case StatusEffect.SWARMED:
                if(swarmStatus < _swarmStatusLimit && !swarmed)
                {
                    swarmStatus += value;
                }
                else
                {
                    if(!swarmed)
                    {
                        GameController.instance.DecreaseViewerRetention(0.5f); //Viewer Retention when swarmed is triggered
                        onPlayerStatusChanged?.Invoke(status);
                    }
                    swarmed = true;
                }
                break;
            case StatusEffect.POISONED:
                if(!poisoned && _poisonStatus < _poisonStatusLimit)
                {
                    poisonStatus += value;
                }
                else
                {
                    if (!poisoned)
                    {
                        statusEffects.OnPoison();
                        GameController.instance.DecreaseViewerRetention(0.5f);
                        onPlayerStatusChanged?.Invoke(status);
                    }
                    poisoned = true;

                }
                break;
            case StatusEffect.SHOCKED:
                if(!shocked)
                {
                    shockedStatus = 100f;
                    GameController.instance.DecreaseViewerRetention(0.5f);
                    onPlayerStatusChanged?.Invoke(status);
                    shocked = true;
                }
                break;
            case StatusEffect.TRAPPED:
                if (trappedStatus < _trappedStatusLimit && !trapped)
                {
                    trappedStatus += value;
                }
                else
                {
                    if (!trapped)
                    {
                        GameController.instance.DecreaseViewerRetention(0.5f);
                        onPlayerStatusChanged?.Invoke(status);
                        statusEffects.OnTrapped();
                    }
                    trapped = true;
                }
                break;
            case StatusEffect.CAFFEINATED:
                if(!caffeinated)
                {
                    caffeinatedStatus = 100f;
                    GameController.instance.IncreaseViewerRetention(GameController.ViewerRetentionCategories.SHMOVEMENT, 0.20f);
                    onPlayerStatusChanged?.Invoke(status);
                    statusEffects.OnCaffeinated();
                    caffeinated = true;
                }
                break;
            default:
                Debug.Log("Invalid Status");
                break;
                
        }
    }

    private IEnumerator DecreaseSwarmStatus()
    {
        yield return new WaitForSeconds(1f);
        while (swarmStatus > 0)
        {
            
            //Decrease rate when swarmed status has not been activated
            if(!swarmed)
            {
                swarmStatus -= _swarmDecreaseVal;    
                yield return new WaitForSeconds(_swarmedDecreaseRate);
            }
            else
            {
                //Can change the rate the effect decreases after it has been triggered
                swarmStatus -= _swarmDecreaseVal * 10; //Empties Status quicker

                if(_swarmStatus <= 0)
                {
                    swarmed = false;
                }
                yield return new WaitForSeconds(_swarmedDecreaseRate / 2f);//TODO: Change the decrease rate when you are affected with the effect
            }
            
        }
        _swarmDecreaseCoroutine = null;
    }
    private IEnumerator DecreasePoisonStatus()
    {
        yield return new WaitForSeconds(1f);
        while (poisonStatus > 0)
        {

            //Decrease rate when swarmed status has not been activated
            if (!poisoned)
            {
                poisonStatus -= _poisonDecreaseVal;
                yield return new WaitForSeconds(_poisonedDecreaseRate);
            }
            else
            {
                //Can change the rate the effect decreases after it has been triggered
                poisonStatus -= _poisonDecreaseVal * 20; //Empties Status quicker
                GameController.instance.DecreaseViewerRetention(0.1f);//Decrease viewer retention by 10% every time it ticks down

                yield return new WaitForSeconds(_poisonedDecreaseRate);//TODO: Change the decrease rate when you are affected with the effect

                if (_poisonStatus <= 0)
                {
                    statusEffects.OnRemovePoison();
                    poisoned = false;
                }
                
            }

        }
        _swarmDecreaseCoroutine = null;
    }
    private IEnumerator DecreaseShockStatus()
    {
        yield return new WaitForSeconds(1f);
        while(shockedStatus > 0)
        {
            //Cant think of a way to track this to perfectly with current setup 
            //So just used some math instead, if slow lasts for 5 seconds then I decrease the shock status by 20 every 1 second
            shockedStatus -= _shockDecreaseVal;
            GameController.instance.DecreaseViewerRetention(0.1f);
            yield return new WaitForSeconds(_shockedDecreaseRate);
            if(shockedStatus <= 0)
            {
                shocked = false;
            }
            
        }
        _shockDecreaseCoroutine = null;
    }
    //private IEnumerator DecreaseTrappedStatus()
    //{
    //    //Trap player for 3 seconds
    //    yield return new WaitForSeconds(1f);
    //    while(trappedStatus > 0)
    //    {
    //        trappedStatus -= _trappedDecreaseVal;
    //        yield return new WaitForSeconds(_trappededDecreaseRate);
    //        if(trappedStatus <= 0)
    //        {
    //            trapped = false;
    //        }
    //    }
    //    _trappedDecreaseCoroutine = null;
    //}
    private IEnumerator DecreaseTrappedStatus(){ 
        yield return new WaitForSeconds(1f);
        while (trappedStatus > 0)
        {

            //Decrease rate when swarmed status has not been activated
            if (!trapped)
            {
                trappedStatus -= _trappedDecreaseVal;
                yield return new WaitForSeconds(_trappededDecreaseRate);
            }
            else
            {
                //Can change the rate the effect decreases after it has been triggered
                trappedStatus -= _trappedDecreaseVal * 2; //Empties Status quicker

                if (trappedStatus <= 0)
                {
                    trapped = false;
                    statusEffects.OnRemoveTrapped();
                }
                yield return new WaitForSeconds(_trappededDecreaseRate);//TODO: Change the decrease rate when you are affected with the effect
            }

        }
        _swarmDecreaseCoroutine = null;
    }
    private IEnumerator DecreaseCaffeinatedStatus()
    {
        yield return new WaitForSeconds(1f);
        while(caffeinatedStatus > 0)
        {
            caffeinatedStatus -= _caffeinatedDecreaseVal;
            if(caffeinatedStatus <= 0)
            {
                statusEffects.OnRemoveCaffeinated();
                caffeinated = false;
            }
            yield return new WaitForSeconds(_caffeinatedDecreaseRate);
        }
        _caffeinatedDecreaseCoroutine = null;
    }
}
