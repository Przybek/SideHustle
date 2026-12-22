using UnityEngine;

// Every fixed address added in 0.8. Rules, dialogue, maps and world builders all read this one table.
// Positions were measured against the finished colliders: WorldChecks fails if one of them ends up blocked or on a road.
public partial class TownState {
    // kind 0 coffee, 1 energy drinks. The front of a machine faces its yaw.
    public static readonly (int kind,Vector3 at,float yaw)[] Vendors={
        (0,new Vector3(51.5f,.11f,-11.5f),0),(1,new Vector3(-20.5f,.11f,11.5f),180),(0,new Vector3(103.5f,.11f,75.5f),180),
        (1,new Vector3(-99.6f,.11f,-75.6f),0),(0,new Vector3(-262,.11f,-17f),0),(1,new Vector3(260.4f,.11f,-20.3f),0)};
    public static readonly Vector3[] Pumps={new Vector3(-264,.11f,50),new Vector3(255,.11f,-14)};
    // Buyable buildings. Everyone walks in from +Z.
    public static readonly Vector3 House=new Vector3(254,0,-150),Warehouse=new Vector3(-339,0,-17.4f);
    public static readonly Vector3 HouseBed=House+new Vector3(-3.4f,0,-2.6f),WarehouseShelf=Warehouse+new Vector3(0,0,-3.4f);
    // Two rows of four along the back wall of the bungalow.
    public static Vector3 HousePot(int i)=>House+new Vector3(.3f+i%4*1.25f,.13f,-3.45f+i/4*1.3f);
    public static readonly (string name,string supply,int price,float hourly,Vector3 at)[] Ventures={
        ("Vending route","snacks and cans",1200,6,new Vector3(-268,.11f,11.4f)),
        ("Harlow Coin Laundry","detergent",2800,14,new Vector3(127.2f,.11f,9.6f)),
        ("Freight Street Car Wash","soap and wax",5200,25,new Vector3(-265,.11f,-138.2f)),
        ("Pier Food Cart","buns and sausages",900,8,new Vector3(-410.4f,.07f,66))};
    // Where movers pick up and drop off. Each one is the pavement in front of a real door.
    public static readonly (string name,Vector3 at)[] Addresses={
        ("18 Oak Street",new Vector3(336.1f,4.82f,58.2f)),("4 Pine Street",new Vector3(-24,.11f,-9.5f)),("77 Harlow Street",new Vector3(144.8f,.11f,9.5f)),
        ("210 Cedar Street",new Vector3(-184,.11f,-54.6f)),("9 Freight Street",new Vector3(-32.8f,.11f,-118.6f)),("31 Bayview Avenue",new Vector3(-112.8f,.11f,54.6f)),
        ("5 Dock Road",new Vector3(-223.8f,.11f,9.3f)),("60 Summit Lane",new Vector3(341.9f,.02f,-9.9f))};
    public static readonly Vector3 Poacher=new Vector3(-159,0,-304);
    public static readonly Vector3[] Dens={new Vector3(-164,0,-339),new Vector3(-54,0,-349),new Vector3(-204,0,-301),new Vector3(162,0,-295),new Vector3(19,0,-334),new Vector3(351,0,-359),new Vector3(-330,0,-380)};
}
