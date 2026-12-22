using UnityEngine;
using static UnityEngine.Mathf;

// One person = sixteen small numbers. The street generator, the character creator, the clothing
// store and the network all speak this format, so any combination can be built, worn and shared.
public enum Part{Build,Height,Skin,Face,Hair,HairColor,Eyewear,Beard,Hat,HatColor,Top,TopColor,Legs,LegColor,Shoes,Extra}
public sealed class Look {
    public static readonly int[] Count={6,5,10,12,11,10,3,5,8,16,9,16,3,10,3,6};
    public static readonly string[] Labels={"Build","Height","Skin","Head","Hair","Hair color","Glasses","Beard","Hat","Hat color","Top","Top color","Bottoms","Bottoms color","Shoes","Extra"};
    static readonly string[][] options={
        new[]{"Skinny","Slim","Average","Stocky","Beer belly","Huge"},new[]{"Very short","Short","Average","Tall","Very tall"},null,
        new[]{"Pear","Egg","Brick","Tall jaw","Light bulb","Bean","Plank","Cube","Gumdrop","Turnip","Grandpa","Peach"},
        new[]{"Bald","Short","Side part","Curls","Bun","Flat-top","Side tufts","Long","Mohawk","Mullet","Bowl cut"},null,
        new[]{"None","Glasses","Shades"},new[]{"Clean shave","Moustache","Full beard","Goatee","Long beard"},
        new[]{"None","Cap","Beanie","Bucket hat","Wide brim","Hard hat","Headband","Officer cap"},null,
        new[]{"T-shirt","Hoodie","Apron","Work vest","Suit","Open flannel","Tank top","Track jacket","Holiday shirt"},null,
        new[]{"Trousers","Shorts","Baggy"},null,new[]{"Sneakers","Work boots","Slides and socks"},
        new[]{"Nothing","Backpack","Gold chain","Scarf","Headphones","Badge"}};
    public static readonly string[] Skins={"d18a60","f1b77d","955641","e8a57b","7d4630","bc7459","f0c090","a9684e","5d3424","ffd29b"};
    public static readonly string[] Hairs={"33262a","7a3d2b","1f1a22","b98a4a","5e4030","8f8b86","d5cfc2","a5432b","2c3a55","8a3560"};
    // Worn cotton rather than candy: every colour here has been through a hundred washes.
    public static readonly string[] Cloths={"a33f30","2c5a4c","35587d","c47a2c","7d2f55","b98a35","2f6a66","2d4358","74404b","4a5d72","5f6a3e","5a4636","8d8a80","d3c8b0","23252e","6b5a80"};
    public static readonly string[] Denims={"343c55","45628a","3a4148","6b5a45","22252f","56604a","715040","7d7a72","48425c","8d4837"};
    readonly int[] v=new int[16];
    public int this[Part p]{get=>v[(int)p];set=>v[(int)p]=(value%Count[(int)p]+Count[(int)p])%Count[(int)p];}
    public Look(params int[] a){for(int i=0;i<16&&i<a.Length;i++)v[i]=Clamp(a[i],0,Count[i]-1);}
    public Look Copy()=>new Look(v);
    public string Code{get{
        var c=new char[16];
        for(int i=0;i<16;i++)c[i]=(char)(v[i]<10?'0'+v[i]:'a'+v[i]-10);
        return new string(c);
    }}
    public static Look Parse(string code){
        var a=new int[16];
        if(code==null||code.Length!=16)return Crew(0);
        for(int i=0;i<16;i++){char c=code[i];a[i]=c>='0'&&c<='9'?c-'0':c>='a'&&c<='z'?c-'a'+10:0;}
        return new Look(a);
    }
    public float Scale=>.9f+.05f*v[1];
    public string OptionName(Part p){var o=options[(int)p];return o==null?(this[p]+1).ToString():o[this[p]];}
    public string Swatch(Part p)=>p switch{Part.Skin=>Skins[v[2]],Part.HairColor=>Hairs[v[5]],Part.HatColor=>Cloths[v[9]],Part.TopColor=>Cloths[v[11]],Part.LegColor=>Denims[v[13]],_=>null};
    // The twelve residents drawn by hand for 0.8. Named people start from these.
    static readonly int[][] classic={
        //    build hgt skin face hair hcol eye beard hat hatc top topc legs legc shoe extra
        new[]{4,2,0,0,1,0,0,1,1,0,2,0,0,0,0,0},new[]{1,2,1,1,4,1,0,0,0,0,2,1,0,1,0,0},
        new[]{5,3,2,2,1,2,0,2,2,2,3,2,0,2,1,0},new[]{1,3,3,3,1,4,0,0,1,3,3,3,0,3,1,0},
        new[]{0,2,4,4,5,2,1,0,0,0,1,4,0,4,0,0},new[]{1,1,5,5,3,8,0,0,0,0,0,5,0,1,0,1},
        new[]{0,4,6,6,1,7,0,0,1,5,0,6,0,6,0,1},new[]{3,2,7,7,2,2,1,0,0,0,4,7,0,4,1,0},
        new[]{4,1,3,8,4,3,0,0,0,0,0,8,0,8,0,0},new[]{2,3,8,9,1,2,0,0,2,9,1,9,0,3,0,0},
        new[]{1,2,0,10,6,6,1,1,0,0,0,10,0,1,0,0},new[]{0,1,9,11,3,7,0,0,0,0,1,0,0,9,0,0}};
    public static Look Classic(int style)=>new Look(classic[style%12]);
    public static Look Crew(int slot)=>new Look(new[]{
        new[]{1,2,3,4,8,7,0,0,0,0,1,3,0,1,0,0},new[]{4,1,0,0,9,1,2,1,0,0,8,6,1,3,2,2},
        new[]{0,4,4,6,3,2,0,3,0,0,7,0,2,2,0,4},new[]{5,3,1,2,0,4,0,4,2,5,5,10,0,0,1,0}}[slot%4]);
    // People off the street. The temperament picks the wardrobe, so you can guess who will talk about fish,
    // and every wardrobe has its own few colours. No one looks assembled by dice.
    public static string Theme(int seed){
        var r=new System.Random(seed*3301+7);
        string One(params string[] a)=>a[r.Next(a.Length)];
        return People.TraitName(seed) switch{
            "drunk"=>One("worn","worn","farmer"),"stoner"=>One("beach","lounge","lounge"),"boss"=>"office","nut"=>One("layers","layers","worn"),
            "bored"=>One("delivery","worker","casual"),"fisher"=>"dock","busker"=>One("punk","punk","layers"),"honest"=>One("office","nurse","casual"),
            "gossip"=>One("casual","nurse","casual"),"gym"=>"jogger","granny"=>"elder","excop"=>"watch","romantic"=>One("date","date","casual"),
            "dog"=>One("casual","jogger","farmer"),"gambler"=>"lucky","tourist"=>"tourist","night"=>"dark",
            _=>One("worker","office","nurse","delivery","farmer","jogger","casual","casual","casual")};
    }
    public static Look Street(int seed){
        var r=new System.Random(seed*7919+13);
        int R(int n)=>r.Next(n);
        int Pick(params int[] a)=>a[r.Next(a.Length)];
        var k=new Look();
        void Dress(int[] hat,int[] top,int[] cloth,int[] legs,int[] denim,int[] shoes,int[] extra){
            k[Part.Hat]=Pick(hat);k[Part.Top]=Pick(top);k[Part.TopColor]=Pick(cloth);k[Part.HatColor]=Pick(cloth);
            k[Part.Legs]=Pick(legs);k[Part.LegColor]=Pick(denim);k[Part.Shoes]=Pick(shoes);k[Part.Extra]=Pick(extra);
        }
        int[] A(params int[] a)=>a;
        k[Part.Build]=Pick(0,1,1,2,2,2,3,3,4,5);k[Part.Height]=Pick(0,1,1,2,2,2,3,3,4);k[Part.Skin]=R(10);k[Part.Face]=Pick(0,1,2,3,4,5,6,7,8,9,11);
        k[Part.HairColor]=Pick(0,1,2,2,3,4,4,0,1,7,5);k[Part.Hair]=Pick(1,1,2,2,3,4,5,7,7,10,0,6);
        k[Part.Eyewear]=Pick(0,0,0,0,1);k[Part.Beard]=Pick(0,0,0,0,1,2,3);
        string theme=Theme(seed);
        switch(theme){
            case "worker":Dress(A(5,5,1),A(3),A(3,0,10,2),A(0),A(0,2,3),A(1),A(0));break;
            case "office":Dress(A(0),A(4),A(7,14,9,12),A(0),A(4,0,2),A(1),A(0));k[Part.Hair]=Pick(1,2,2,4,7,6);k[Part.Eyewear]=Pick(0,1);break;
            case "nurse":Dress(A(0),A(0),A(6,2,1),A(2),A(1,5,2),A(0),A(5));k[Part.Hair]=Pick(1,2,4,4,7);k[Part.Beard]=Pick(0,0,0,1);break;
            case "delivery":Dress(A(1),A(0,1),A(0,3,2,4),A(0,1),A(2,4),A(0),A(1));k[Part.HatColor]=k[Part.TopColor];break;
            case "farmer":Dress(A(4,4,1,0),A(5),A(0,10,2,11),A(2,0),A(1,3,6),A(1),A(0));break;
            case "beach":Dress(A(3,4,0,0),A(8,6),A(6,3,4,5,2),A(1),A(1,3,7,9),A(2),A(0));k[Part.Eyewear]=Pick(0,2,2);k[Part.Hair]=Pick(7,9,3,7);k[Part.HairColor]=Pick(3,1,4);break;
            case "jogger":Dress(A(6,6,0),A(6,7,0),A(0,2,3,6,14),A(1,1,2),A(4,2,0),A(0),A(0,0,4));k[Part.Build]=Pick(2,3,3,5);break;
            case "punk":Dress(A(0),A(7,5,6,1),A(14,4,0,15),A(2,0),A(4,8,9),A(1),A(2,0));k[Part.Hair]=Pick(8,8,9,5);k[Part.HairColor]=Pick(8,9,7,2);break;
            case "tourist":Dress(A(3,4,1),A(8,8,0),A(3,5,6,0,2),A(1),A(3,7,5),A(2,2,0),A(1));k[Part.Eyewear]=Pick(2,1,0);break;
            case "worn":Dress(A(2,0,0),A(5,1,6),A(11,12,8,10),A(2,0),A(3,7,5),A(1,0,2),A(0,3));k[Part.Beard]=Pick(1,2,4,2);k[Part.Hair]=Pick(6,7,3,0,9);break;
            case "lounge":Dress(A(2,0,3),A(1,0),A(10,15,1,8),A(2),A(5,8,7),A(2,0),A(0,4));k[Part.Hair]=Pick(7,3,9,7);k[Part.Eyewear]=Pick(0,0,2);break;
            case "layers":Dress(A(3,2,6),A(5,1,3),A(10,5,4,12),A(1,2),A(6,8,3),A(1,2),A(3,4,1));k[Part.Hair]=Pick(3,6,7,9);k[Part.Eyewear]=Pick(1,1,0);k[Part.Beard]=Pick(4,2,3,0);break;
            case "dock":Dress(A(2,2,1),A(1,5),A(7,2,13,9),A(0,2),A(0,2,3),A(1),A(3,0));k[Part.Face]=Pick(10,9,3,0);k[Part.HairColor]=Pick(5,6);k[Part.Hair]=Pick(6,1,0);k[Part.Beard]=Pick(2,4,2,1);k[Part.Eyewear]=0;break;
            case "elder":Dress(A(0,0,3),A(5,1,7),A(4,15,8,6),A(0),A(8,7,2),A(1,0),A(3,3,0));k[Part.Face]=Pick(10,11,1);k[Part.Hair]=Pick(4,4,3);k[Part.HairColor]=Pick(6,5,6);k[Part.Eyewear]=Pick(1,1,0);k[Part.Beard]=0;k[Part.Height]=Pick(0,0,1);break;
            case "watch":Dress(A(0,1),A(7,4),A(14,7,11,12),A(0),A(4,0,2),A(1),A(5,0));k[Part.Face]=Pick(2,3,7,10);k[Part.Hair]=Pick(1,5,6);k[Part.HairColor]=Pick(5,0,6);k[Part.Beard]=Pick(1,1,0);k[Part.Eyewear]=Pick(2,0);break;
            case "date":Dress(A(0),A(5,4),A(0,4,8,7),A(0),A(4,0),A(1),A(3,0));k[Part.Hair]=Pick(2,3,7);break;
            case "lucky":Dress(A(4,0,4),A(8,4,7),A(4,5,1,0),A(0),A(4,3,0),A(1),A(2));k[Part.Eyewear]=Pick(2,0);k[Part.Beard]=Pick(1,3,0);break;
            case "dark":Dress(A(2,0,0),A(1,7),A(14,7,15),A(0,2),A(4,0,8),A(0,1),A(4,0));k[Part.HairColor]=Pick(2,2,8,9,0);k[Part.Eyewear]=Pick(0,0,2);break;
            default:Dress(A(0,0,0,1,2),A(0,1,5,7,0),r.Next(3) switch{0=>A(0,3,5,11),1=>A(2,7,9,13),_=>A(1,10,6,12)},A(0,0,2,1),A(0,1,1,3,2),A(0,0,1),A(0,0,0,1,3));break;
        }
        // Things that never go together on one person.
        if(k[Part.Hat] is not(0 or 6)&&k[Part.Hair] is 4 or 5 or 8)k[Part.Hair]=Pick(1,7,9);
        if(k[Part.Hat]!=0&&k[Part.Extra]==4&&k[Part.Hat]!=2)k[Part.Extra]=0;
        if(k[Part.Extra]==3&&(k[Part.Top] is 6 or 8||k[Part.Legs]==1&&theme!="layers"))k[Part.Extra]=0;
        if(k[Part.Shoes]==2&&k[Part.Legs]==0)k[Part.Shoes]=0;
        if(k[Part.Face]==10&&k[Part.HairColor] is not(5 or 6))k[Part.HairColor]=5;
        // A shirt the colour of the trousers reads as pyjamas, a shirt the colour of skin as something worse.
        if(theme!="nurse"&&Near(Cloths[k[Part.TopColor]],Denims[k[Part.LegColor]]))k[Part.LegColor]=k[Part.LegColor] is 1?4:1;
        if(k[Part.Top]!=4&&Near(Cloths[k[Part.TopColor]],Skins[k[Part.Skin]]))k[Part.TopColor]=2;
        return k;
    }
    static bool Near(string a,string b){
        int d=0;for(int i=0;i<6;i+=2)d+=System.Math.Abs(System.Convert.ToInt32(a.Substring(i,2),16)-System.Convert.ToInt32(b.Substring(i,2),16));
        return d<58;
    }
}
