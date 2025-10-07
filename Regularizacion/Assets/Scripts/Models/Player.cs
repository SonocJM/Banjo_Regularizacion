using UnityEngine;
using System.Collections.Generic;

public enum Ability{dash, run, double_jump, wall_jump}

public class Player : Character
{
    public static Player Instance {get; private set;}

    private List<Ability> _abilities = new List<Ability>();
    private Dictionary<string,Inventory> _inventory = new Dictionary<string,Inventory>();
    private Stats _stadistics;

    public Player()
    {
        
    }

    public void PlayerMovement()
    {

    }

    public List<Ability> Ability
    {
        get
        {
            return _abilities;
        }

    }
    
    public void AddNewAbility(Ability abilityAdded)
    {
        _abilities.Add(abilityAdded);
    }
    
    public Dictionary<string, Inventory> Inventory
    {
        get
        {
            return _inventory;
        }

    }

    public Stats Stadistics
    {
        get
        {
            return _stadistics;
        }
    }

}
