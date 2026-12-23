using System.Collections.Generic;
using System.Linq;

// Who is who. A persona is a name, a temperament, a face and a pile of handwritten lines.
// The text lives in CastShops.cs, CastTown.cs and CastStreet.cs in a small format of its own:
//   @key id | Name | Role | temperament | look
//   topic: one line. Several lines may share a topic, the speaker works through all of them.
//   ? a question the speaker asks       - an answer > their reaction > effect
public sealed class Exchange {
    public string ask;
    public readonly List<(string say,string reply,string effect)> answers=new();
}
public sealed class Persona {
    public int id;                                  // key of the saved memory, never renumber
    public string key,name,role,trait;
    public Look look;
    public readonly Dictionary<string,List<string>> lines=new();
    public readonly List<Exchange> scenes=new();
    static readonly List<string> silent=new();
    public List<string> On(string topic)=>lines.TryGetValue(topic,out var l)?l:silent;
}
public static partial class People {
    static Dictionary<string,Persona> cast;
    static List<Persona> order;
    public static readonly string[] Traits={"drunk","stoner","boss","nut","bored","fisher","busker","honest","gossip","gym","granny","excop","romantic","dog","gambler","tourist","normal","night"};
    static void Load(){
        cast=new();order=new();
        foreach(var text in new[]{Shops,Town,Street,Replies}){
            Persona p=null;Exchange e=null;
            foreach(var raw in text.Split('\n')){
                var l=raw.Trim();
                if(l.Length==0)continue;
                if(l[0]=='@'){
                    var f=l.Substring(1).Split('|').Select(q=>q.Trim()).ToArray();
                    if(f.Length==1){p=cast[f[0]];e=null;continue;}            // more lines for somebody already known
                    var head=f[0].Split(' ');
                    p=new Persona{key=head[0],id=int.Parse(head[1]),name=f[1],role=f[2],trait=f[3],
                        look=f[4].StartsWith("~")?Look.Classic(int.Parse(f[4].Substring(1))):f[4]=="0"?null:Look.Parse(f[4])};
                    cast[p.key]=p;order.Add(p);e=null;continue;
                }
                if(l[0]=='?'){e=new Exchange{ask=l.Substring(1).Trim()};p.scenes.Add(e);continue;}
                if(l[0]=='-'){
                    var a=l.Substring(1).Split('>').Select(q=>q.Trim()).ToArray();
                    e.answers.Add((a[0],a[1],a.Length>2?a[2]:""));continue;
                }
                int cut=l.IndexOf(':');string topic=l.Substring(0,cut);
                if(!p.lines.TryGetValue(topic,out var list))p.lines[topic]=list=new();
                list.Add(l.Substring(cut+1).Trim());
            }
        }
    }
    public static IReadOnlyList<Persona> All{get{if(order==null)Load();return order;}}
    public static Persona Of(string key){if(cast==null)Load();return cast.TryGetValue(key,out var p)?p:cast["normal"];}
    public static readonly string[] Clerks={"dee","marco","okafor","wendell","vinnie","hank","ines","alma","curtis","fern","odette","lou"};
    public static readonly string[] Neighbors={"ray","june","mo","val","leon","esme"};
    public static readonly string[] Regulars={"dominic","priya","kit","marlon","bea","tomasz","nadia","cole"};
    public static readonly string[] Sellers={"rosa","cal","juno"};
    public static Persona Clerk(int desk)=>Of(Clerks[desk]);

    // ---------- people without a script of their own ----------
    static readonly string[] first={"Robin","Casey","Frankie","Morgan","Drew","Dana","Ash","Ricky","Billie","Toni","Andy","Charlie","Pat","Jamie","Stevie","Rene","Alexis","Sandy","Corey","Kerry","Blair","Devon","Jesse","Kelly","Quinn","Reese","Shannon","Taylor","Whitney","Bobbie","Chris","Gale","Hollis","Jody","Kris","Lindsay","Mel","Nicky","Ollie","Perry","Riley","Sage","Tracy","Vic","Wren","Zee","Ariel","Bailey","Cam","Dale","Ellis","Finley","Gerry","Harper","Lane","Micky","Noel","Paz","Remy","Sol"};
    static readonly string[] dogs={"Biscuit","Colonel","Pickles","Duchess","Meatloaf","Gravy","Senator","Tuesday","Pudding","Kevin"};
    static readonly string[] kin={"cousin","brother-in-law","aunt","roommate","ex","dentist","landlord","old boss","neighbor","stepdad"};
    static readonly string[] food={"clam chowder","cold pizza","egg salad","gas station sushi","pickled eggs","three pancakes","a corn dog","leftover chili"};
    static readonly string[] street={"Harlow Street","Cedar Street","Freight Street","Oak Street","Dock Road","Summit Lane","Bayview Avenue"};
    static readonly string[] pasts={"a roofer","a weather man","a wedding singer","a locksmith","a school bus driver","a magician's assistant","a crab inspector","a mattress salesman"};
    static int Mix(int seed,int salt){unchecked{uint h=(uint)(seed*374761393+salt*668265263);h=(h^h>>13)*1274126177;return (int)((h^h>>16)&0x7fffffff);}}
    public static int Mix(int seed,int salt,int n)=>Mix(seed,salt)%n;
    // One in five is simply normal. The rest are spread evenly, neighbours in the list always differ.
    public static int Trait(int seed)=>seed%5==4?16:Mix(seed/17,3,17)is var turn?((seed%17)*7+turn)%17 is var t&&t==16?17:t:0;
    public static string TraitName(int seed)=>Traits[Trait(seed)];
    public static string Name(int seed)=>first[(seed*7+Mix(seed/60,5,60))%60];
    public static string Fill(string s,int seed,string player){
        if(s.IndexOf('{')<0)return s;
        return s.Replace("{you}",player==""?"friend":player).Replace("{dog}",dogs[Mix(seed,11,dogs.Length)]).Replace("{kin}",kin[Mix(seed,12,kin.Length)])
            .Replace("{food}",food[Mix(seed,13,food.Length)]).Replace("{street}",street[Mix(seed,14,street.Length)]).Replace("{past}",pasts[Mix(seed,15,pasts.Length)])
            .Replace("{n}",(3+Mix(seed,16,37)).ToString());
    }
}
