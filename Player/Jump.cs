using NUnit.Framework.Internal;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Jump : MonoBehaviour
{
    public float jumpDuration;
    public float jumpHeight;
    private string status;
    public bool IsJumping => status == "jumping" || status == "falling"; // If jumping or falling then true. Checked for if player dodges.
    public InputAction JumpAction;
    public Transform sprite;
    public GameObject shadow;

    public float jumpSpeedBoost;
    public PlayerMove playerMove;

    public bool jumpAllowed = false;
    

    private void Start()
    {
        JumpAction = InputSystem.actions.FindAction("Jump");
        status = "";
    }

    void Update()
    {
        JumpAction.started += ctx => RequestJump();

        if (status != "")
        {
            if (status == "jumping")
            {
                sprite.position = new Vector3(sprite.position.x, sprite.position.y + jumpHeight * Time.deltaTime, sprite.position.z);
            }

            else if (status == "falling")
            {
                sprite.position = new Vector3(sprite.position.x, sprite.position.y - jumpHeight * Time.deltaTime, sprite.position.z);
            }
        }


    }

    public void RequestJump()
    {
        //Debug.Log("JumpCall");
        if (status == "" && jumpAllowed)
        {
            StartCoroutine(JumpUp());
        }
    }

    public IEnumerator JumpUp()
    {
        playerMove.AdjustMoveSpeed(jumpSpeedBoost);

        shadow.SetActive(true);
        //Physics2D.IgnoreLayerCollision(3, 6, true);
        Physics2D.IgnoreLayerCollision(3, 8, true);
        status = "jumping";

        yield return new WaitForSeconds(jumpDuration / 2);
        status = "falling";

        yield return new WaitForSeconds(jumpDuration / 2);

        //Physics2D.IgnoreLayerCollision(3, 6, false);
        Physics2D.IgnoreLayerCollision(3, 8, false);
        status = "";
        shadow.SetActive(false);
        sprite.position = transform.position;
        playerMove.SetToTerrainSpeed();
        //we still need to make sure alt terain and this play nive together
    }

    public void AllowJumping()
    {
        jumpAllowed = true;
    }

    public void PreventJumping()
    {
        jumpAllowed = false;
    }
}
