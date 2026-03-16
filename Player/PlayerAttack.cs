using NUnit.Framework.Internal;
using System;
using System.Collections;
//using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public int damage; //the base damage tied to the sword
    //private float force; //the extra damage based on the charge

    private float chargeStart; //when you started holding the attack button
    public float chargeProgress; // how long youve held the charge
    public float chargePoint1 = 1;
    public float chargePoint2 = 1.9f;
    public float chargeCap = 0.9f; // the clamp point of charge progress

    private int direction; // 1=up 2=right 3=down 4=left. this is all place holder stuff
    private int newDirection; //holds new direction. also place holder

    public Transform attackPoint;//where the script will check for enemies
    public Transform swordAim; // rotates the sword around the player

    public float attackDuration = 0.22f; // how long the hitbox is out

    public GameObject hitBox;
    public SwordHitboxScript swordScript;

    public GameObject projectile;
    //public LayerMask EffectedBySword;

    public AudioSource sfx; //later I will probably add a few more clips or another audio source for the projectile
    public GameObject tempVisual;

    public InputAction AttackAction;

    private bool isAttacking;
    private bool isCharging;
    private bool isWalking;

    private bool attackingAllowed = false;

    public int possibleChargeLevels;

    public bool hasSword;

    private PlayerMove moveScript;

    public float slowDown;

    // Reference to HUD for force bar related stuff
    [SerializeField]
    private HUDManager hudManager;

    public GameObject ChargeUi1;
    public GameObject ChargeUi2;
    private PlayerStats pStats;

    public void Start()
    {
        pStats = GetComponent<PlayerStats>();
        AttackAction = InputSystem.actions.FindAction("Attack");
        moveScript = gameObject.GetComponent<PlayerMove>();
       LoadSavedSwordLevel(GameData.Get(GameInt.swordUpgrade));       
    }

    void Update()
    {
        if (hasSword)
        {
            if (isCharging) //&& !isWalking
            {
                chargeProgress = Mathf.Clamp(Time.time - chargeStart, 0, chargeCap);
            }

            DirectionCheck();

            AttackAction.started += ctx => BeginCharge();

            AttackAction.canceled += ctx => ChargeCheck();

            if (Input.GetKeyDown(KeyCode.Alpha9))
            {
                DemiCheatCode();
            }

            if (Input.GetKeyDown(KeyCode.Alpha0))
            {
                CheatCode();
            }
        }
    }


    public void DirectionCheck()// under construction
    {
        float newH = Input.GetAxis("Horizontal");
        float newV = Input.GetAxis("Vertical");

        Vector2 moveDirection = moveScript.GetPlayerDirection();

        /*
        if (newH !=0 || newV != 0)
        {
            isWalking = true;
        }

        else
        {
            isWalking = false;
            //if 
        }
        */

        if (moveDirection.x == 1)
        {
            newDirection = 2; // east
        }
        else if (moveDirection.x == -1)
        {
            newDirection = 4; // west
        }

        if (moveDirection.y == 1)
        {
            newDirection = 1; // north
        }
        else if (moveDirection.y == -1)
        {
            newDirection = 3; // south
        }


        if (newDirection != direction && !isAttacking)
        {
            direction = newDirection;
            switch (direction)
            {
                case 1:
                    swordAim.right = new Vector2(0, 1);
                    break;
                case 2:
                    swordAim.up = new Vector2(0, 0);
                    break;
                case 3:
                    swordAim.right = new Vector2(0, -1);
                    break;
                case 4:
                    swordAim.right = new Vector2(-10, 0.1f); // 0,1  up that is broken so we have to live with this
                    break;
            }
        }
    }


    public void BeginCharge()
    {
        if (attackingAllowed)
        {
            isCharging = true;
            chargeStart = Time.time;
            
            // Start update for force bar
            hudManager.constantHUDUpdate = true;
        }
    }

    public void SlashAction()
    {
        isAttacking = true;
        sfx.Play();
        GameEvents.onSoundPlay?.Invoke(GameSFX.playerAttack, transform.position, false);
        hitBox.SetActive(true);

        chargeProgress = 0;

        tempVisual.SetActive(true); // dont need this
        moveScript.AdjustMoveSpeed(slowDown);

        StartCoroutine(AttackClock());

        // Reset HUD force bar and stop constant update
        hudManager.ResetForceBar();
        
    }
    public IEnumerator AttackClock() // dose stuff after attack should end
    {      

        yield return new WaitForSeconds(attackDuration);

        tempVisual.SetActive(false);
        isAttacking = false;
        hitBox.SetActive(false);
        chargeProgress = 0.001f;
        isCharging = false;
        moveScript.SetToTerrainSpeed();
    }

    public void ChargeCheck()
    {
        if (!hasSword)
        {
            return;
        }

        if (attackingAllowed)
        {
            if (possibleChargeLevels > 0)
            {
                if (chargePoint2 == chargeProgress)
                {
                    GameEvents.onSoundPlay?.Invoke(GameSFX.playerBlast, transform.position, false);
                    ChargedEffect2();
                    Debug.Log("2");
                }
                    
                else if ( chargeProgress > chargePoint1 -0.001f  && chargeProgress < chargePoint2) // checking if youve charged long enough to shoot the projectile
                {
                    GameEvents.onSoundPlay?.Invoke(GameSFX.playerBlast, transform.position, false);
                    ChargedEffect1();    
                    Debug.Log("1");
                }
            }
            

            if (!isAttacking)
            {
                SlashAction();
            }
        }        
    }


    public void DealDamage(GameObject other)
    {
        EnemyController2D Enemy = other.GetComponent<EnemyController2D>();// place holder names
        if (Enemy != null)
        {
            Enemy.Damage(damage, transform.position);   //placeholder names -- added parameter for knockback mechanic
        }

        var E = other.GetComponent<IHasHealth>();
        if (E != null)
        {
            E.TakeDamage(damage);
        }
    }

    public void ChargedEffect1()
    {
        Instantiate(projectile, attackPoint.position, swordAim.rotation);
    }

    public void ChargedEffect2()
    {
        Instantiate(projectile, attackPoint.position, swordAim.rotation);
    }

    

    public void AllowAtttacking()
    {
        attackingAllowed = true;
    }

    public void PreventAttacking()
    {
        attackingAllowed = false;
    }

    public bool GetIsAttacking()
    {
        return isAttacking;
    }

    public bool GetAttackingAllowed()
    {
        return attackingAllowed;
    }

    public int GetChargeLevel()
    {
        if (chargePoint2 == chargeProgress)
        {
            return 2;
        }

        else if (chargeProgress >= chargePoint1 && chargeProgress < chargePoint2) // checking if youve charged long enough to shoot the projectile
        {
            return 1;
        }

        else
        {
            return 0;
        }
    }

    public bool isChargedAttack()
    {
        if (GetChargeLevel() > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void DemiCheatCode() // unlock level 1 of sword
    {
        possibleChargeLevels = 1;
        chargeCap = chargePoint1;
        ChargeUi1.SetActive(true);
        Debug.Log("appear");
        GameData.Set(GameInt.swordUpgrade, 1);
    }

    public void CheatCode() //unlock level 1 and 2 of sword
    {
        possibleChargeLevels = 2;
        chargeCap = chargePoint2;        
        Debug.Log("appear2");
        ChargeUi1.SetActive(true);
        ChargeUi2.SetActive(true);
        GameData.Set(GameInt.swordUpgrade, 2);
    }

    public void LoadSavedSwordLevel(int lvl)
    {
        switch (lvl)
        {
            case 1:
                DemiCheatCode(); break;

            case 2:
                CheatCode(); break;

            case 0:
                break;
        }
    }
}
