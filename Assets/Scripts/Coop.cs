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
        public string kind,op,text;
        public int id,rot,seat,rider;
        public float velocity;
        public float[] traffic;
        public float angle,hour;
        public Vector3 actor,point;
        public TownState town;
    }
    class Link {
        public TcpClient socket;
        public List<byte> buffer=new List<byte>();
        public Transform model;
        public bool ready;
        public int id;
        public Vector3 player=Spawn;
        public float yaw;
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
            host.Send(new Packet{kind="hello",text="072-"+code});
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
        foreach(var p in peers)if(p.ready)p.Send(new Packet{kind="sync",town=state});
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
                }else if(l.buffer.Count<(client?500000:2048))l.buffer.Add(bytes[i]);
                else return false;
            }
            return true;
        }catch(Exception e){Debug.LogWarning(e.Message);return false;}
    }
    bool Receive(Link l,Packet m){
        if(client){
            if(m.kind=="welcome"&&!l.ready){l.ready=true;ownId=m.id;StartGame(m.town);return true;}
            if(!l.ready)return false;
            if(m.kind=="sync"){
                if(state.spinId!=m.town.spinId)spinUntil=Time.unscaledTime+.68f;
                state=m.town;SyncProps();
            }
            if(m.kind=="flight"){
                var item=state.finds.Find(o=>o.id==m.id&&o.airborne);
                if(item!=null){item.pos=m.point;item.motion=m.actor;}
            }
            if(m.kind=="car"){
                trafficTarget=m.traffic;
                state.truck=m.point;state.heading=m.angle;speed=m.velocity;Driver(m.seat,m.rider);
            }
            if(m.kind=="note")Toast(m.text);
            if(m.kind=="gone"&&guests.TryGetValue(m.id,out var g)){Destroy(g.gameObject);guests.Remove(m.id);}
            if(m.kind=="pose"&&m.id!=ownId){
                state.hour=m.hour;
                if(!guests.ContainsKey(m.id))guests[m.id]=city.Person(m.actor,m.angle,aqua,true);
                guests[m.id].gameObject.SetActive(m.id!=driver&&m.id!=passenger);Pose(guests[m.id],m.actor,m.angle);
            }
            return true;
        }
        if(!l.ready){
            if(m.kind!="hello"||m.text!="072-"+code)return false;
            l.ready=true;l.id=++peerId;
            l.model=city.Person(Spawn,0,aqua,true);
            Toast("A friend joined your crew");
            return l.Send(new Packet{kind="welcome",town=state,id=l.id});
        }
        if(m.kind=="seat")l.Send(new Packet{kind="note",text=Seat(l.id,l.player)});
        if(m.kind=="input"&&driver==l.id&&m.point.sqrMagnitude<4){controls=m.point;remoteAt=Time.time;remoteTow=m.op=="tow";}
        if(m.kind=="pose"&&m.actor.sqrMagnitude<2000000&&Region.Inside(m.actor,0)&&Mathf.Abs(m.angle)<100000){
            l.player=m.actor;l.yaw=m.angle;Pose(l.model,m.actor,m.angle);
        }
        if(m.kind=="action"&&m.point.sqrMagnitude<2000000&&m.op!=null){
            string msg=ApplyAction(m.op,m.id,l.player,m.point,m.rot,l.id);
            l.Send(new Packet{kind="note",text=msg});Changed();
        }
        return true;
    }
    void Pose(Transform t,Vector3 v,float y){
        var resident=t.GetComponent<Resident>();
        float step=Vector3.Distance(t.position,v);
        resident.Play(v.y>.42f?Motion.Jump:step>.33f?Motion.Run:step>.08f?Motion.Jog:step>.009f?Motion.Walk:Motion.Idle);
        resident.remoteUntil=Time.time+.33f;
        t.SetPositionAndRotation(v,Quaternion.Euler(0,y,0));
    }
    void UpdateNet(){
        if(!Online)return;
        if(server!=null){
            if(server.Pending()){
                var socket=server.AcceptTcpClient();
                if(peers.Count<3)peers.Add(new Link(socket));else socket.Close();
            }
            foreach(var p in peers.ToArray())if(!Read(p)){
                peers.Remove(p);p.Close();if(p.id==driver&&p.ready){speed=0;Driver(-1);}else if(p.ready&&p.id==passenger)Driver(driver);
                if(p.ready)foreach(var other in peers)if(other.ready)other.Send(new Packet{kind="gone",id=p.id});
            }
        }
        if(client&&!Read(host)){
            ExitTown();ScreenPage("lan");status="Disconnected. Check the PIN and host.";return;
        }
        if(!inGame||Time.unscaledTime<nextUpdate)return;
        nextUpdate=Time.unscaledTime+.06f;
        var packet=new Packet{kind="pose",actor=pos,angle=yaw,hour=state.hour};
        if(client){host.Send(packet);if(Driving&&!Riding)host.Send(new Packet{kind="input",point=controls,op=RecoveryKey?"tow":null});}
        foreach(var peer in peers)if(peer.ready){
            peer.Send(packet);
            foreach(var item in state.finds)if(item.airborne)
                peer.Send(new Packet{kind="flight",id=item.id,point=item.pos,actor=item.motion});
            peer.Send(new Packet{kind="car",point=state.truck,angle=state.heading,seat=driver,rider=passenger,velocity=speed,traffic=trafficX});
            foreach(var other in peers)if(other.ready&&other!=peer)
                peer.Send(new Packet{kind="pose",actor=other.player,id=other.id,angle=other.yaw,hour=state.hour});
        }
    }
}
