using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Goods;
using Random=UnityEngine.Random;

// Rules for the jobs added in 0.10: breakdowns and storage lots.
// Same contract as Hustle.cs and Life.cs: no scene access, safe zero defaults, the host decides.
public partial class TownState {
    string TradeAct(string op,int id,Vector3 a,Vector3 at)=>op switch{
        "lot-take"=>TakeLot(id,Mathf.RoundToInt(at.x),a),
        "call-fix"=>CallCar!=null&&Near(a,CallCar.pos,5)?FixCall(id,Mathf.RoundToInt(at.x)):"Walk up to the car",
        _=>null};
}
