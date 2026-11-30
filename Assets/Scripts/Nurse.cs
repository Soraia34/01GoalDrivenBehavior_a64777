using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Nurse : GAgent
{
    void Start() {

        base.Start();
        SubGoal s1 = new SubGoal("treatPatient", 1, false);
        goals.Add(s1, 3);
    }
}
