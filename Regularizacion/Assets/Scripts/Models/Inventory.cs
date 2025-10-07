using UnityEngine;
using System.Collections.Generic;

public class Inventory
{
    private string _nombre_I;
    private List<Collection> _objectList;
    
    public string nombre_I
    {
        get
        {
            return _nombre_I;
        }
    }

    public List<Collection> ObjectList
    {
        get
        {
            return _objectList;
        }
    }

    public Inventory(string name_I, List<Collection> colectable)
    {
        _nombre_I = name_I;
        _objectList = colectable;
    }
}
