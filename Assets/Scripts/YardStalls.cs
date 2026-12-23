using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// An authored bay on each existing plot. The table and masonry are
// permanent, independent of the sale's opening hours.
public partial class Scenery {
    public sealed class Stall {
        public Transform root,door,display,flyer;
        public Resident owner,buyer;
        public TextMesh headline,hours;
        public readonly Transform[] goods=new Transform[3];
        public readonly TextMesh[] tags=new TextMesh[3];
        public readonly int[] kinds={-1,-1,-1};
        public readonly int[] lastPrice={-1,-1,-1};
        public int day=-1;
        public bool open;
        public float response;
    }
    public readonly Stall[] sales=new Stall[YardSites.Length];
    public static readonly Vector3[] Flyers={V(25.15f,.11f,-19.35f),V(287.4f,.11f,-16.3f),V(733,.11f,-49.3f)};

    TextMesh YardText(Transform t,string words,Vector3 at,float size,string colour){
        Sign(t,words,at.x,at.y,at.z,size,colour);
        return t.GetChild(t.childCount-1).GetComponent<TextMesh>();
    }
    void Carton(Transform t,Vector3 p,float w,float angle){
        var box=Group("Moving box",p,angle,t);
        Box(box,0,w*.38f,0,w,w*.76f,w*.83f,"b47c47");
        Box(box,0,w*.765f,0,w*.22f,.01f,w*.84f,"e9b875");
        Box(box,0,w*.67f,-w*.419f,w*.22f,w*.2f,.01f,"e9b875");
        Box(box,-w*.18f,w*.37f,-w*.423f,w*.36f,w*.21f,.01f,"fff5df");
        for(int i=0;i<4;i++)Box(box,-w*.29f+i*w*.039f,w*.37f,-w*.433f,w*.018f,w*.12f,.008f,ink);
    }
    void BuildYard(int site){
        bool first=site==0,night=site==2;
        var s=sales[site]=new Stall();
        string trim=night?"553875":first?"177e7b":"b55032",stripe=night?"e3ac3a":first?"ee6339":"368794",wall=first?"ac5644":"d4aa73";
        var root=s.root=Group(YardNames[site],YardSites[site],YardFacing(site).eulerAngles.y);
        root.gameObject.AddComponent<YardFixture>();
        // Recessed roll-up door, frame, shallow roof, wall and rain gutter.
        Box(root,0,1.66f,2.93f,5.64f,3.32f,.22f,wall,true);
        Box(root,0,3.39f,1.54f,5.94f,.19f,3.38f,iron,true);
        Box(root,0,3.27f,-.15f,5.96f,.13f,.14f,ivory);
        Box(root,0,3.04f,1.35f,.2f,.09f,1.52f,"fff4bb");
        Box(root,0,1.45f,2.8f,4.87f,2.9f,.09f,"343043");
        for(int j=-1;j<=1;j+=2){
            Box(root,j*2.7f,1.62f,1.38f,.19f,3.24f,3,wall,true);
            Box(root,j*2.65f,1.62f,-.17f,.36f,3.24f,.2f,trim);
            Box(root,j*2.43f,1.42f,2.52f,.18f,2.84f,.25f,steel);
            for(int k=0;k<8;k++)Box(root,j*2.65f,.2f+.39f*k,-.28f,.22f,.046f,.06f,ivory);
        }
        // Keep the shutter behind the counter, out of the walking lane.
        s.door=Group("Rolling door",V(0,2.93f,2.69f),0,root);
        Box(s.door,0,-1.45f,0,4.73f,2.9f,.11f,"6a8796");
        for(int k=0;k<12;k++)Box(s.door,0,-.22f-k*.24f,-.07f,4.74f,.042f,.054f,"4e6679");
        Box(s.door,0,-2.86f,-.1f,4.8f,.1f,.14f,iron);
        Box(s.door,0,-2.52f,-.12f,.5f,.08f,.1f,ivory);
        var display=s.display=Group("Saturday stock",Vector3.zero,0,root);
        for(int j=-1;j<=1;j+=2){
            var shelf=Group("Stockroom",V(j*1.52f,0,2.18f),0,display);
            for(int k=-1;k<=1;k+=2)Box(shelf,k*.64f,1,0,.06f,2,.56f,steel);
            for(int level=0;level<3;level++){
                float h=.18f+level*.76f;
                Box(shelf,0,h,0,1.42f,.07f,.63f,wood);
                Carton(shelf,V(-.31f,h+.04f,0),.55f,j*3);
                if(level==1)Merchandise(shelf,V(.31f,h+.04f,0),first?4:6);
                else Carton(shelf,V(.32f,h+.04f,0),.52f,-j*7);
            }
        }
        // One bare bulb over the table, so there is a face behind the counter and not a shadow.
        Beam(display,V(0,2.98f,.12f),V(0,2.5f,.12f),.018f,iron);Oval(display,V(0,2.4f,.12f),V(.085f,.11f,.085f),"fff1c4");
        // Canvas awning with a scalloped edge, distinct fabrics per address.
        for(int k=-6;k<=6;k++){
            string cloth=k%2==0?stripe:ivory;
            var panel=Box(root,k*.424f,2.99f,-.75f,.425f,.08f,1.57f,cloth);
            panel.localEulerAngles=V(-14,0,0);
            Box(root,k*.424f,2.69f,-1.49f,.425f,.233f,.065f,cloth);
            Oval(root,V(k*.424f,2.574f,-1.49f),V(.212f,.098f,.033f),cloth);
        }
        Box(root,0,2.84f,-1.59f,3.06f,.61f,.1f,ink);
        Box(root,0,2.84f,-1.658f,2.98f,.54f,.05f,trim);
        YardText(root,night?"EASTFIELD  MARKET":first?"ROSA'S  YARD  SALE":"CAL'S  GARAGE  SALE",V(0,2.86f,-1.7f),.297f,ivory);
        // Folding table, linen and brass price clips, all in world space.
        Box(root,0,.86f,0,3.68f,.12f,.95f,wood,true);
        Box(root,0,.926f,0,3.71f,.018f,.97f,"f2d89e");
        Box(root,0,.72f,-.486f,3.71f,.42f,.037f,trim);
        Box(root,0,.563f,-.512f,3.72f,.046f,.023f,ivory);
        for(int j=-1;j<=1;j+=2){
            Beam(root,V(j*1.02f,.02f,-.26f),V(j*1.67f,.81f,-.26f),.075f,steel);
            Beam(root,V(j*1.67f,.02f,-.26f),V(j*1.02f,.81f,-.26f),.075f,steel);
            Box(root,j*1.34f,.415f,0,.84f,.83f,.62f,steel,true).GetComponent<Renderer>().enabled=false;
        }
        // Stops walking through the vendor or backing a pickup into the stockroom.
        var barrier=root.gameObject.AddComponent<BoxCollider>();
        barrier.size=V(5.15f,2.35f,2.4f);barrier.center=V(0,1.175f,1.68f);
        for(int i=0;i<3;i++){
            float x=(i-1)*1.17f;
            Box(display,x,.8f,-.525f,.63f,.28f,.034f,"ffda68");
            Box(display,x,.948f,-.55f,.071f,.072f,.033f,ink);
            s.tags[i]=YardText(display,"$99",V(x,.804f,-.55f),.215f,ink);
        }
        // A battered chalkboard and a crate keep the edge of the stall readable.
        var board=Group("Last call",V(-2.16f,0,-.574f),12,root);
        Box(board,0,.64f,0,.8f,1.05f,.093f,wood,true);
        Box(board,0,.64f,-.054f,.715f,.97f,.032f,"263c46");
        for(int j=-1;j<=1;j+=2)Box(board,j*.32f,.16f,0,.064f,.32f,.065f,wood);
        s.headline=YardText(board,"OPEN",V(0,.92f,-.08f),.183f,gold);
        s.hours=YardText(board,night?"3 - 10PM":first?"8AM - 3PM":"12 - 7PM",V(0,.7f,-.08f),.126f,ivory);
        YardText(board,"LAST HOUR",V(0,.49f,-.08f),.107f,ivory);
        YardText(board,"30% OFF",V(0,.33f,-.08f),.135f,"ffbc62");
        Carton(root,V(2.2f,0,-.14f),.61f,-7);
        Box(root,2.2f,.23f,-.14f,.6f,.46f,.49f,wood,true).GetComponent<Renderer>().enabled=false;
        Model("Chair_1",V(1.71f,.004f,1.08f),-32,.77f,display);
        var seller=s.owner=Cast(YardSpot(site,V(-.15f,0,1.16f)),first?270:180,night?3:first?5:10,trim);
        seller.Wear(People.Of(People.Sellers[site]).look);seller.transform.SetParent(display,true);seller.Play(Motion.Idle,1,true);
        s.buyer=Cast(root.position,0,first?11:7,first?"d99437":"2461a3");
        s.buyer.transform.SetParent(display,true);s.buyer.gameObject.SetActive(false);
        var flyer=s.flyer=Group("Sale directions",Flyers[site],first?36:64);
        flyer.gameObject.AddComponent<YardFixture>();
        Box(flyer,0,.57f,0,.083f,1.14f,.08f,wood,true);
        Box(flyer,0,1.09f,0,1.12f,.74f,.074f,trim,true);
        Box(flyer,0,1.09f,-.044f,1.076f,.69f,.026f,ivory);
        YardText(flyer,night?"MARKET":first?"YARD SALE":"GARAGE",V(0,1.277f,-.07f),.178f,ink);
        YardText(flyer,night?"3PM - 10PM":first?"8AM - 3PM":"12PM - 7PM",V(0,1.101f,-.07f),.131f,ink);
        Box(flyer,0,.92f,-.069f,.62f,.052f,.015f,stripe);
        for(int j=-1;j<=1;j+=2)Beam(flyer,V(.18f,.92f+j*.106f,-.07f),V(.34f,.92f,-.07f),.052f,stripe);
    }

    public void RefreshSales(TownState town,Vector3 viewer,int viewed,bool snap=false){
        for(int site=0;site<sales.Length;site++){
            if(sales[site]==null)BuildYard(site);
            var s=sales[site];
            bool open=town.hour>=YardOpen(site)&&town.hour<YardClose(site);
            bool dayChange=s.day!=town.day;
            bool nearby=(viewer-s.root.position).sqrMagnitude<45*45;
            if(open!=s.open||dayChange){
                s.day=town.day;s.open=open;
                s.headline.text=open?"OPEN":"CLOSED";
                s.display.gameObject.SetActive(open);
                stallSpots.Clear();
                foreach(var q in sales)if(q!=null&&q.open)stallSpots.Add(q.root.TransformPoint(V(0,2.3f,.12f)));
            }
            float target=open?.16f:1;
            var shutter=s.door.localScale;
            shutter.y=snap||!nearby?target:MoveTowards(shutter.y,target,Time.deltaTime*.8f);
            s.door.localScale=shutter;
            if(!open)continue;
            bool visitor=false;
            for(int i=0;i<3;i++){
                var offer=town.yardOffers[site*3+i];
                bool available=offer.Available(town.hour);
                if(s.kinds[i]!=offer.kind){
                    if(s.goods[i]){s.goods[i].gameObject.SetActive(false);Object.Destroy(s.goods[i].gameObject);}
                    var lot=new Find{kind=offer.kind};
                    var model=s.goods[i]=ObjectModel(lot);
                    model.SetParent(s.display,false);
                    Bounds b=Silhouette(lot);
                    model.localScale=Vector3.one*Min(.98f,Min(.88f/b.size.x,1.08f/b.size.y));
                    s.kinds[i]=offer.kind;
                    s.lastPrice[i]=-1;
                }
                int price=available?offer.Price(town.hour):0;
                var item=s.goods[i];
                if(s.lastPrice[i]!=price||dayChange){
                    if(s.lastPrice[i]>0&&!available&&!dayChange)s.response=Time.time+1.15f;
                    s.lastPrice[i]=price;
                    s.tags[i].text=available?Goods.Cash(price):"SOLD";
                    s.tags[i].color=C(!available?"934235":price<offer.ask?"106245":ink);
                    item.gameObject.SetActive(available);
                    var b=Silhouette(new Find{kind=offer.kind});
                    item.localPosition=V((i-1)*1.17f,.938f-b.min.y*item.localScale.y,-.05f);
                    item.localRotation=Quaternion.identity;
                }
                if(!nearby)continue;
                bool examine=available&&viewed==offer.ticket;
                var pose=examine?Quaternion.Euler(0,Sin(Time.time*1.52f)*39,0):Quaternion.identity;
                item.localRotation=Quaternion.Slerp(item.localRotation,pose,1-Exp(-Time.deltaTime*9));
                float until=(offer.rivalAt-town.hour)*TownState.HourLength;
                if(!offer.sold&&until<6&&until> -2){
                    Vector3 from=YardSpot(site,V(1.63f,0,-3.3f));
                    Vector3 there=YardSpot(site,V((i-1)*1.17f+.31f,0,-1.06f));
                    float progress=Clamp01(Min((6-until)/2,(until+2)/2));
                    var at=Vector3.Lerp(from,there,progress);
                    visitor=(at-viewer).sqrMagnitude>.68f;
                    if(visitor){
                        s.buyer.transform.SetPositionAndRotation(at,YardFacing(site)*Quaternion.Euler(0,until<0?166:-15,0));
                        s.buyer.Play(until<0?Motion.Carry:until<1.6f?Motion.Pick:until<4?Motion.Fold:Motion.Walk);
                    }
                }
            }
            if(s.buyer.gameObject.activeSelf!=visitor)s.buyer.gameObject.SetActive(visitor);
            if(!nearby)continue;
            var face=YardFacing(site)*Quaternion.Euler(0,180,0);
            Vector3 gaze=viewer-s.owner.transform.position;gaze.y=0;
            bool talking=gaze.sqrMagnitude<14&&Vector3.Dot(face*Vector3.forward,gaze)>.1f;
            if(talking)face=Quaternion.RotateTowards(face,Quaternion.LookRotation(gaze),42);
            s.owner.transform.rotation=Quaternion.RotateTowards(s.owner.transform.rotation,face,Time.deltaTime*140);
            s.owner.Play(Time.time<s.response?Motion.Nod:talking?Motion.Talk:Repeat(Time.time+site,9)<3?Motion.Fold:Motion.Idle);
        }
    }
}
