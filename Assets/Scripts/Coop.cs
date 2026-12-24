using UnityEngine;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using static Scenery;
using static TownState;

// Direct co-op on a trusted LAN. Shared inventory and cash, one authoritative save on the host.
public partial class Harbor {
    [Serializable] class Packet {
        public string kind,op,text,look;            // look: sixteen-letter appearance code
        public int id,rot,seat,rider,tool,act;
        public int[] crew;
        public float velocity;
        public float[] traffic,mob;
        public float angle,hour;
        public Vector3 actor,point;
        public string town;                          // nested JSON, so that small packets stay small
    }
    class Link {
        public TcpClient socket;
        public List<byte> buffer=new List<byte>();
        public Transform model;
        public bool ready;
        public int id;
        public Vector3 player=Spawn;
        public float yaw;
        public string look="",name="";
        public int act,tool;
        public bool down;
        public Vector3 aim;
        public float began=Time.unscaledTime;
        public Link(TcpClient c){socket=c;c.NoDelay=true;c.SendTimeout=100;socket.SendBufferSize=131072;}
        public bool Send(Packet p){
            try{
                byte[] bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(p)+"\n");
                socket.GetStream().Write(bytes,0,bytes.Length);
                return true;
            }catch{socket.Close();return false;}
        }
        public void Close(){socket.Close();if(model)Destroy(model.gameObject);}
    }
    TcpListener server;
    Link host;
    List<Link> peers=new List<Link>();
    Dictionary<int,Transform> guests=new Dictionary<int,Transform>();
    bool client=>host!=null;
    bool Online=>client||server!=null;
    string address="127.0.0.1",code="",status="";
    int peerId,ownId;
    float nextUpdate;
    const int Port=28163;
    static bool Local(IPAddress a){
        if(a.AddressFamily!=AddressFamily.InterNetwork)return false;
        var b=a.GetAddressBytes();
        return b[0]==127||b[0]==10||(b[0]==192&&b[1]==168)||(b[0]==172&&b[1]>=16&&b[1]<=31);
    }
    void HostGame(bool test=false){
        try{
            var bind=test?IPAddress.Loopback:Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault(ip=>Local(ip)&&!IPAddress.IsLoopback(ip));
            if(bind==null){status="Connect to a local network first.";return;}
            server=new TcpListener(bind,Port);server.Start(3);
            address=bind.ToString();code=test?"123456":UnityEngine.Random.Range(100000,1000000).ToString();
            StartGame();Toast("LAN host    "+address+"    PIN "+code);
        }catch(Exception e){StopNet();status="Could not host. "+e.Message;}
    }
    void JoinGame(){
        if(!IPAddress.TryParse(address.Trim(),out var ip)||!Local(ip)){status="Enter the host's local IPv4 address.";return;}
        var c=new TcpClient();
        try{
            var r=c.BeginConnect(ip,Port,null,null);
            if(!r.AsyncWaitHandle.WaitOne(1300))throw new TimeoutException();
            c.EndConnect(r);host=new Link(c);
            host.Send(new Packet{kind="hello",text="0110-"+code});
            status="Joining Pinebay...";
        }catch{c.Close();host=null;status="Could not reach that host.";}
    }
    void StopNet(){
        host?.Close();host=null;server?.Stop();server=null;
        foreach(var p in peers)p.Close();peers.Clear();
        foreach(var g in guests.Values)if(g)Destroy(g.gameObject);guests.Clear();
        ownId=0;status="";
    }
    void SendRequest(string op,int id,Vector3 at){
        host.Send(new Packet{kind="action",op=op,id=id,point=at,rot=rotation});
    }
    void BroadcastTown(){
        if(!peers.Any(p=>p.ready))return;
        string json=JsonUtility.ToJson(state);
        foreach(var p in peers)if(p.ready)p.Send(new Packet{kind="sync",town=json});
    }
    bool Read(Link l){
        try{
            if(!l.ready&&Time.unscaledTime-l.began>7)return false;
            if(l.socket.Client.Poll(0,SelectMode.SelectRead)&&l.socket.Available==0)return false;
            int n=Math.Min(l.socket.Available,65536);
            if(n<=0)return true;
            var bytes=new byte[n];n=l.socket.GetStream().Read(bytes,0,n);
            for(int i=0;i<n;i++){
                if(bytes[i]==10){
                    var packet=JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(l.buffer.ToArray()));
                    l.buffer.Clear();
                    if(packet==null||!Receive(l,packet))return false;
                }else if(l.buffer.Count<(client?900000:6000))l.buffer.Add(bytes[i]);
                else return false;
            }
            return true;
        }catch(Exception e){Debug.LogWarning(e.Message);return false;}
    }
    bool Receive(Link l,Packet m){
        if(client){
            if(m.kind=="welcome"&&!l.ready){l.ready=true;ownId=m.id;StartGame(JsonUtility.FromJson<TownState>(m.town));SendName();return true;}
            if(!l.ready)return false;
            if(m.kind=="sync"){
                var town=JsonUtility.FromJson<TownState>(m.town);
                if(state.spinId!=town.spinId)spinUntil=Time.unscaledTime+.68f;
                state=town;SyncProps();
            }
            if(m.kind=="flight"){
                var item=state.finds.Find(o=>o.id==m.id&&o.airborne);
                if(item!=null){item.pos=m.point;item.motion=m.actor;}
            }
            if(m.kind=="car"){
                trafficTarget=m.traffic;
                state.truck=m.point;state.heading=m.angle;speed=m.velocity;RideIn(m);
            }
            if(m.kind=="ev")Happen(m);
            if(m.kind=="mob"&&m.mob!=null)ReadMob(m);
            if(m.kind=="note")Toast(m.text);
            if(m.kind=="gone"&&guests.TryGetValue(m.id,out var g)){Destroy(g.gameObject);guests.Remove(m.id);}
            if(m.kind=="pose"&&m.id!=ownId){
                state.hour=m.hour;
                if(!guests.ContainsKey(m.id))guests[m.id]=city.Cast(m.actor,m.angle,global::Look.Parse(m.look)).transform;
                Pose(guests[m.id],m,m.actor);
            }
            return true;
        }
        if(!l.ready){
            if(m.kind!="hello"||m.text!="0110-"+code)return false;
            l.ready=true;l.id=++peerId;
            l.model=city.Cast(Spawn,0,global::Look.Crew(l.id)).transform;
            Toast("A friend joined your crew");
            bool sent=l.Send(new Packet{kind="welcome",town=JsonUtility.ToJson(state),id=l.id});
            TellParked(l);SendName();foreach(var p in peers)if(p.ready&&p!=l)l.Send(new Packet{kind="ev",op="name",id=p.id,text=p.name});
            return sent;
        }
        if(m.kind=="seat")l.Send(new Packet{kind="note",text=Seat(l.id,l.player,m.op=="wheel")});
        if(m.kind=="input"&&driver==l.id&&m.point.sqrMagnitude<4){controls=m.point;remoteAt=Time.time;remoteTow=m.op=="tow";}
        if(m.kind=="pose"&&m.actor.sqrMagnitude<2000000&&Region.Inside(m.actor,0)&&Mathf.Abs(m.angle)<100000){
            l.player=m.actor;l.yaw=m.angle;l.act=m.act;l.tool=m.tool;l.down=m.rider==1;l.aim=m.point;
            if(m.look!=null&&m.look.Length==16)l.look=m.look;
            Pose(l.model,m,m.actor);
        }
        if(m.kind=="action"&&m.point.sqrMagnitude<2000000&&m.op!=null){
            string msg=ApplyAction(m.op,m.id,l.player,m.point,m.rot,l.id);
            l.Send(new Packet{kind="note",text=msg});Changed();
        }
        if(m.kind=="ev"&&m.op!=null&&m.point.sqrMagnitude<2000000&&(m.text==null||m.text.Length<1500)){
            m.id=l.id;if(m.op=="name")l.name=m.text;
            Happen(m);Emit(m,l);
        }
        return true;
    }
    void Pose(Transform t,Packet m,Vector3 v){
        var r=t.GetComponent<Resident>();
        if(m.look!=null&&m.look.Length==16)r.Wear(global::Look.Parse(m.look));
        guestActs[m.id]=m.act;
        if(Seated(m.id))return;                      // the cab places its own people
        if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
        r.Stand();
        if(r.Down){r.Settle(v+Vector3.up*.2f);return;}
        var step=(v-t.position)/.06f;
        r.remoteUntil=Time.time+.33f;
        r.Follow(v,r.Heading(m.angle,step,m.tool>0||m.act>0));
        Animate(r,step,v.y-Region.Ground(v.x,v.z)>.62f&&Mathf.Abs(step.y)>1,m.act,m.point.sqrMagnitude>.5f?m.point:t.forward,m.tool);
    }
    void SendName()=>Share(new Packet{op="name",text=myName});
    void UpdateNet(){
        if(!Online)return;
        if(server!=null){
            if(server.Pending()){
                var socket=server.AcceptTcpClient();
                if(peers.Count<3)peers.Add(new Link(socket));else socket.Close();
            }
            foreach(var p in peers.ToArray())if(!Read(p)){
                if(p.ready&&state.HeldBy(p.id)!=null){HeavyAction("letgo",0,p.player,default,p.id);Changed();}
                peers.Remove(p);p.Close();if(p.id==driver&&p.ready){speed=0;Driver(-1);}else if(p.ready)LeaveSeatFor(p.id);
                if(p.ready)foreach(var other in peers)if(other.ready)other.Send(new Packet{kind="gone",id=p.id});
            }
        }
        if(client&&!Read(host)){
            ExitTown();ScreenPage("lan");status="Disconnected. Check the PIN and host.";return;
        }
        if(!inGame||Time.unscaledTime<nextUpdate)return;
        nextUpdate=Time.unscaledTime+.06f;
        var packet=new Packet{kind="pose",id=ownId,actor=pos,angle=yaw,hour=state.hour,look=myLook.Code,act=Hauling!=null?6:act,tool=ShownTool,rider=selfDown?1:0,point=cam.transform.forward};
        if(client){host.Send(packet);if(Driving&&!Riding)host.Send(new Packet{kind="input",point=controls,op=RecoveryKey?"tow":null});}
        foreach(var peer in peers)if(peer.ready){
            peer.Send(packet);
            foreach(var item in state.finds)if(item.airborne)
                peer.Send(new Packet{kind="flight",id=item.id,point=item.pos,actor=item.motion});
            peer.Send(new Packet{kind="car",point=state.truck,angle=state.heading,seat=driver,rider=passenger,velocity=speed,traffic=trafficOut,crew=aboard,mob=RideOut()});
            foreach(var other in peers)if(other.ready&&other!=peer)
                peer.Send(new Packet{kind="pose",actor=other.player,id=other.id,angle=other.yaw,hour=state.hour,look=other.look,act=other.act,tool=other.tool,rider=other.down?1:0,point=other.aim});
            if(mobPacket!=null)peer.Send(mobPacket);
        }
    }
}
