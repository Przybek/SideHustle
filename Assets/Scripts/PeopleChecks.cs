using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Scenery;
using static TownState;
using static UnityEngine.Mathf;

// PEOPLE owner. Playtest for everybody who talks: lines, decks, looks, bargaining, shops, creator and phone.
public partial class Harbor {
    static readonly string[] RealBrands={"coca","pepsi","toyota","google","netflix","uber","marlboro","nike","adidas","starbucks","mcdonald","amazon","tesla","honda","bmw","chevy","winston","colt","glock","remington","winchester","facebook","instagram","youtube","spotify","walmart","ikea","disney","ferrari","porsche","budweiser","heineken","ebay","craigslist","tiktok","iphone"};
    void PeopleRules(){
        // ---------- lines ----------
        var owner=new Dictionary<string,string>();var bad=new List<string>();
        foreach(var p in People.All){
            var all=p.lines.SelectMany(l=>l.Value).Concat(p.scenes.SelectMany(q=>q.answers.SelectMany(a=>new[]{a.say,a.reply}).Append(q.ask)));
            foreach(string l in all){
                if(l.IndexOf('\u2014')>=0||l.IndexOf('\u2013')>=0)bad.Add(p.key+" dash: "+l);
                var words=l.ToLowerInvariant().Split(new[]{' ','.',',','!','?','\'',':',';'},StringSplitOptions.RemoveEmptyEntries);
                foreach(string b in RealBrands)if(words.Contains(b))bad.Add(p.key+" brand "+b);
                if(l.Trim()=="")bad.Add(p.key+" empty line");
            }
            foreach(string topic in new[]{"hi","talk"})foreach(string l in p.On(topic)){
                if(owner.TryGetValue(l,out var other)&&other!=p.key)bad.Add(p.key+" shares a line with "+other+": "+l);
                owner[l]=p.key;
            }
            if(p.On("hi").Count<3||p.On("talk").Count<4)bad.Add(p.key+" has too little to say");
            foreach(var q in p.scenes)if(q.answers.Count is <2 or >4)bad.Add(p.key+" question with "+q.answers.Count+" answers");
        }
        foreach(string b in bad.Take(6))Debug.LogWarning(b);
        Must(bad.Count==0,"people / lines are unique, plain and free of brands");
        Must(People.All.Count(p=>p.id<100)>=33&&People.All.Count(p=>p.id>=100)>=14,"people / "+People.All.Count+" characters loaded");
        foreach(string k in People.Clerks.Concat(People.Neighbors).Concat(People.Regulars).Concat(People.Sellers).Concat(new[]{"silas","ranger","boyd","tran","abe"}))if(People.Of(k).key!=k)Must(false,"people / missing "+k);
        // ---------- decks ----------
        var keep=(who,whoCode);bool clean=true;
        foreach(var p in People.All){
            who=p;whoCode=1000;var seen=new HashSet<string>();int n=p.On("talk").Count;
            deck.Remove("pb.deck."+p.key+".talk");
            for(int i=0;i<n;i++)if(!seen.Add(Next("talk"))){clean=false;Debug.LogWarning(p.key+" repeats after "+i+" of "+n);break;}
        }
        (who,whoCode)=keep;Must(clean,"people / small talk runs out before it repeats");
        Must(People.TraitName(7)==People.TraitName(7)&&Enumerable.Range(0,60).Select(People.TraitName).Distinct().Count()>=14,"people / a street of different temperaments");
        // ---------- looks ----------
        bool same=true;for(int i=0;i<400;i++){var l=global::Look.Street(i);if(global::Look.Parse(l.Code).Code!=l.Code||global::Look.Street(i).Code!=l.Code)same=false;}
        Must(same,"people / appearance codes survive a round trip");
        Must(global::Look.Parse("zzzzzzzzzzzzzzzz").Code.Length==16&&global::Look.Parse(null).Code==global::Look.Crew(0).Code,"people / broken appearance codes fall back safely");
        Must(Enumerable.Range(0,60).Select(i=>global::Look.Street(i).Code).Distinct().Count()==60,"people / sixty walkers, sixty looks");
        // ---------- memory ----------
        var s=Fresh();s.Act("meet",7,Vector3.zero,Vector3.zero);s.Feel(7,9);s.Feel(12,-9);
        Must(s.Met(7)&&!s.Met(8)&&s.Mood(7)==3&&s.Mood(12)==-3&&s.Mood(8)==0,"people / moods stay between minus and plus three");
        var copy=JsonUtility.FromJson<TownState>(JsonUtility.ToJson(s));Must(copy.Mood(7)==3&&copy.Met(7),"people / moods are saved");
        string json=JsonUtility.ToJson(Fresh());
        foreach(string field in new[]{"regards","deals"}){
            int a=json.IndexOf("\""+field+"\":[");if(a<0)continue;int b=json.IndexOf(']',a);json=json.Remove(a,b-a+(json[b+1]==','?2:1));
        }
        var old=JsonUtility.FromJson<TownState>(json);old.EnsureStreet();
        Must(!json.Contains("regards")&&!old.Met(7)&&old.Mood(7)==0&&old.DealOn(0,1)==null&&old.Act("meet",7,Vector3.zero,Vector3.zero)!=null&&old.Met(7),"people / older towns load without the new fields");
        // ---------- bargaining ----------
        int won=0,lost=0;string leak="";
        for(int g=0;g<240;g++){
            var t=Fresh();t.wallet=9000;t.day=1+g%9;int kind=g%3==2?3:g%3==1?2:0,id;Vector3 at;
            if(g%2==1)t.Feel(People.Of(kind==0?"abe":"lou").id,g%7-3);
            if(kind==0){var o=t.finds.First(q=>!q.Watch);o.source=0;o.bag=true;id=o.id;at=Pawn;}
            else{var w=t.wrecks[g%t.wrecks.Count];id=w.id;at=Desks[11];if(kind==3){w.state=1;w.pos=Desks[11];}}
            int cash=t.wallet;t.Act("haggle",-1,at,V(1000000,kind,id));var d=t.DealOn(kind,id);
            if(d==null){leak="no deal for kind "+kind;break;}
            int ask=d.ask;var r=new System.Random(g);
            for(int turn=0;turn<12&&d.state==0;turn++){
                int offer=RoundToInt(ask*(d.Selling?1+(float)r.NextDouble()*.6f:1-(float)r.NextDouble()*.6f));
                t.Act("haggle",r.Next(5)==4?4:r.Next(3),at,V((1+turn%2)*1000000+offer,kind,id));
                if(d.Selling?d.stand<ask||d.stand>ask*Bound(kind)+1:d.stand>ask||d.stand<ask*Bound(kind)-1){leak="kind "+kind+" standing "+d.stand+" on "+ask;break;}
            }
            if(d.state!=1)t.Act("haggle",3,at,V(1000000,kind,id));
            int moved=Abs(t.wallet-cash);
            if(d.state!=1||moved!=d.stand)leak="kind "+kind+" paid "+moved+" instead of "+d.stand;
            if(d.stand!=ask)won++;else lost++;
            int after=t.wallet;t.Act("haggle",3,at,V(1000000,kind,id));if(t.wallet!=after)leak="paid twice";
        }
        if(leak!="")Debug.LogWarning(leak);
        Must(leak=="","people / bargaining stays inside its bounds and pays once");
        Must(won>60&&lost>10,"people / bargaining can go well ("+won+") or nowhere ("+lost+")");
        // ---------- wardrobe ----------
        var c=Fresh();c.wallet=100;
        Must(c.Act("outfit",1<<(int)Part.Hair,Desks[10],Vector3.zero).StartsWith("Looking sharp")&&c.wallet==82,"people / a haircut costs $18");
        c.Act("outfit",1<<(int)Part.Top|1<<16,Desks[10],Vector3.zero);Must(c.wallet==82,"people / no suit without the money");
        c.Act("outfit",1<<(int)Part.Hat,Vector3.zero,Vector3.zero);Must(c.wallet==82,"people / no shopping from across town");
    }
    IEnumerator PeopleChecks(){
        PeopleRules();
        var old=state;var back=(pos,yaw,pitch,page,markerName,marker,myLook,myName,held,holstered);
        state=Fresh();state.wallet=5000;SyncProps(false);notice="";
        int errors=0;string first="";
        void Watch(string text,string trace,LogType type){if(type==LogType.Exception||type==LogType.Error&&!text.StartsWith("FAIL")){errors++;if(first=="")first=text+" "+trace;}}
        Application.logMessageReceived+=Watch;
        void Stand(Vector3 at,Vector3 look){Teleport(at);Face(look);Physics.SyncTransforms();}
        void Tick(){PeopleTick();TalkCamera(.25f);}
        // Face above the text box and clear of the cards, turned towards the player.
        void Framed(string name){
            for(int i=0;i<12;i++){city.Crowd(pos,(state.hour+state.day*24)*32,page=="chat"?focusedLocal:-1);PeopleTick();TalkCamera(.25f);}
            if(!talker){Must(false,"people / "+name+" has nobody to look at");return;}
            var v=cam.WorldToViewportPoint(talker.Crown+Vector3.up*.14f);
            Must(v.z>0&&v.x>.12f&&v.x<.56f&&v.y>.5f&&v.y<.9f,"people / "+name+" is on screen at "+v.ToString("F2"));
        }
        IEnumerator Open(string name,int sel=-1){
            if(sel>=0)selected=sel;ScreenPage(name);
            for(int i=0;i<3;i++){Tick();yield return null;}
        }
        // ---------- counters ----------
        for(int k=0;k<Desks.Length;k++){
            errors=0;first="";Stand(Desks[k],Desks[k]+(Desks[k]-pos)*.1f+Vector3.forward);
            var clerk=city.clerks[k];if(clerk)Face(clerk.transform.position+Vector3.up*1.5f);
            yield return Open("store",k);
            Must(errors==0&&page=="store"&&quote!="","people / counter "+StoreNames[k]+(first==""?"":"  "+first));
            Framed(StoreNames[k]);yield return Shot("shop"+k);ScreenPage("");
        }
        // ---------- buying ----------
        Stand(Desks[7],Desks[7]+Vector3.forward);int cash=state.wallet;Request("stock",0);Must(state.wallet<cash&&state.smokes>0,"people / cigarettes over the counter");
        Stand(Desks[10],Desks[10]+Vector3.forward);yield return Open("store",10);OpenFitting("hair");
        worn=global::Look.Crew(1);myLook=worn.Copy();draft=worn.Copy();draft[Part.Hair]=1;cash=state.wallet;
        for(int i=0;i<6;i++){Tick();yield return null;}yield return Shot("fitting");
        CloseCreator(true);Must(state.wallet==cash-18&&myLook[Part.Hair]==1,"people / paid haircut is worn");
        ScreenPage("");OpenCreator(true);string start=draft.Code;Must(CreatorOpen,"people / creator opens");
        for(room=0;room<Rooms.Length;room++){boothZoom=room==1||room==2?.82f:room==4?.5f:0;for(int i=0;i<4;i++){Tick();yield return null;}yield return Shot("creator"+room);}
        room=0;Shuffle();Must(draft.Code!=start&&!exclusive.Keys.Any(p=>!Mine(p,draft[p])),"people / surprise outfits stay free");
        draftName="  A very long name indeed ";CloseCreator(true);Must(myName.Length<=14&&!CreatorOpen&&page=="","people / creator closes with a short name");
        // ---------- street talk ----------
        errors=0;first="";
        int code=1000+Enumerable.Range(0,city.people.Count).FirstOrDefault(i=>city.people[i].gameObject.activeSelf);
        var someone=Someone(code);if(someone)Stand(someone.transform.position+someone.transform.forward*1.6f,someone.transform.position+Vector3.up*1.5f);
        TalkTo(code);for(int i=0;i<4;i++){Tick();yield return null;}
        Must(page=="chat"&&quote!=""&&state.Met(MemoryOf(who,code)),"people / talking to a stranger");Framed("a walker");yield return Shot("chat");
        sceneAt=0;Speak(Filled(who.scenes[0].ask));yield return Shot("chat-question");
        ScreenPage("");Bark(code,Next("bark.horn"));for(int i=0;i<3;i++){Tick();yield return null;}yield return Shot("bubble");
        foreach(string kind in new[]{"shot","carry","down","couch","horn"})CrowdReact(kind,pos);
        yield return null;Must(errors==0,"people / the street reacts"+(first==""?"":"  "+first));
        // ---------- Marge ----------
        state.heavy.Clear();Stand(FishStall+V(1.7f,.1f,.2f),FishStall+V(-.95f,1.5f,.2f));TalkTo(492);yield return null;yield return null;Framed("Marge");yield return Shot("marge");
        ScreenPage("");yield return null;state.SpawnHeavy(Pike,FishStall+V(2.6f,0,1),0);TalkTo(492);yield return null;yield return null;Framed("Marge with a pike");
        Must(People.Of("marge").On("fish.pike").Contains(quote),"people / Marge has seen the pike");yield return Shot("marge-pike");
        cash=state.wallet;Request("fishsell");yield return null;Must(state.wallet>cash&&People.Of("marge").On("sold.fish").Contains(quote),"people / Marge pays and closes the case");ScreenPage("");
        // ---------- names and pictures ----------
        string stale=string.Join(", ",UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include,FindObjectsSortMode.None).Select(m=>m.text).Where(q=>q.Contains("SALVAGE")||q.Contains("LOT 07")||q.Contains("GLASS")||q.Contains("WAVE")).Distinct());
        Must(stale=="","people / signs use the current names "+stale);
        city.Photograph();Must(Enumerable.Range(0,Runs.Length).All(i=>city.Thumb(JobKey(i,0))&&city.Thumb(JobKey(i,2)))&&Enumerable.Range(0,Pallet+1).All(i=>city.Thumb("heavy"+i)),"people / every job has a picture of its load");
        // ---------- bargaining ----------
        var find=state.finds.First(o=>!o.Watch);find.source=0;find.bag=true;SyncProps(false);
        Stand(Pawn,Pawn+Vector3.forward);OpenHaggle(0,find.id);yield return null;yield return Shot("haggle");
        var deal=state.DealOn(0,find.id);Must(deal!=null&&deal.state==0,"people / Abe listens");
        hagOffer=RoundToInt(deal.ask*1.1f);Say(1);yield return null;yield return null;cash=state.wallet;if(deal.state==0)Say(3);
        yield return null;Must(deal.state==1&&!state.finds.Contains(find),"people / shaken on it");yield return Shot("haggle-done");ScreenPage("");
        // ---------- phone ----------
        foreach(int id in new[]{1,3,7,21,31,41,45})state.Act("meet",id,Vector3.zero,Vector3.zero);
        foreach(string app in AppPages)if(app!="map"){
            errors=0;first="";yield return Open(app);Must(errors==0&&page==app,"people / phone "+app+(first==""?"":"  "+first));
            for(int i=0;i<12;i++)Tick();
            yield return Shot("phone-"+app);
            if(app=="jobs"){workTab=1;yield return null;yield return Shot("phone-jobs2");workTab=0;}
            if(app=="land"){landTab=1;yield return null;yield return Shot("phone-land2");landTab=0;}
        }
        // ---------- contacts and the daily runs ----------
        int june=People.Of("june").id,ray=People.Of("ray").id;state.regards.RemoveAll(r=>r.who==june);state.Act("meet",ray,Vector3.zero,Vector3.zero);
        Must(ContactRows().All(r=>r.who!=june),"people / contacts leave out people nobody met");
        errors=0;first="";yield return Open("contacts");listScroll=ContactRows().FindIndex(r=>r.who==ray);notice="";for(int i=0;i<12;i++){Tick();yield return null;}yield return Shot("phone-contacts-offer");listScroll=0;
        state.activeRun=1;state.runLeg=1;state.tipUntil=state.day*24f+state.hour+2;
        var rows=ContactRows();
        Must(rows[0].who==june&&rows.Count(r=>r.who==june)==1&&!state.Met(june),"people / whoever waits for a delivery tops the contacts");
        for(int i=0;i<12;i++){Tick();yield return null;}yield return Shot("phone-contacts-run");
        Must(errors==0&&page=="contacts","people / contacts during a run"+(first==""?"":"  "+first));
        Application.logMessageReceived-=Watch;
        ScreenPage("");state=old;(_,yaw,pitch,_,markerName,marker,myLook,myName,held,holstered)=back;
        Teleport(back.pos-Vector3.up*.12f);SyncProps(false);notice="";Look();
    }
}
