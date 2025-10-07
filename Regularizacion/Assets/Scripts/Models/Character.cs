using UnityEngine;
using System.Collections.Generic;

public class Character
{
    private int _health;
    private float _velocityMovement;
    private float _damageHit;
    private float _jumpHeight;
    private float _cooldown;

    public int Health
    {
        get
        {
            return _health;
        }
    }

    public float VelocityMovement
    {
        get
        {
            return _velocityMovement;
        }
    }

    public float DamageHit
    {
        get
        {
            return _damageHit;
        }
    }

    public float JumpHeight
    {
        get
        {
            return _jumpHeight;
        }
        
    }

    public float Cooldown
    {
        get
        {
            return _cooldown;
        }
    }

}
