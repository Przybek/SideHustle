using UnityEngine;

// Every key in the game on one sheet, grouped by what the hands are busy with.
public partial class Harbor {
    static readonly (string title,string fill,string[] rows)[] KeySheet={
        ("ON FOOT","ffc93c",new[]{"WASD","Move","Shift","Sprint","Space","Jump","E","Use, talk, pick up","V","See yourself","Z","Fall over on purpose","F","Get in the truck","Ctrl","Sit down","P","Camera"}),
        ("HANDS","9adf8f",new[]{"1 - 8","Tools you own","LMB","Use the tool, hold to throw","RMB","Turn the item you hold","R","Reload, or next radio station","G","Put down, carry the radio","Q","Next pocket or item","X","Drop","H","Hands free"}),
        ("CREW","7cc4ef",new[]{"N","Talk to people nearby","Shift N","Walkie-talkie, whole crew","T","Wave","E","High five, or slap a friend awake","C","Dance","K","Hold for antics","G","Carry a friend","Space","Wriggle free when carried"}),
        ("TRUCK","f59a6f",new[]{"W  S","Gas and reverse","A  D","Steer","Space","Handbrake, or duck in the back","H","Horn","C","Look behind","W","Slide over to the wheel","R","Straps at the tailgate","Backspace","Hold when stuck"})};
    void KeysPage(){
        Backdrop(.6f);
        float e=EaseIn,y0=34+18*(1-e);
        DOut(420,y0,600,64,"Keys",52,cSun,1,4);
        for(int k=0;k<4;k++){
            var card=KeySheet[k];float x=172+k%2*556,y=y0+92+k/2*318,w=540;
            float h=300;
            TabCard(x,y,w,h,card.title,card.fill);
            int half=(card.rows.Length/2+1)/2;
            for(int i=0;i<card.rows.Length;i+=2){
                float ry=y+32+i/2*31;
                float cap=KeyTagWidth(card.rows[i]);
                KeyTag(x+118-cap,ry,card.rows[i],26,cSun);
                B(x+134,ry,w-150,27,card.rows[i+1],17,cLine);
            }
        }
        string[] row={"Tab","Phone","I","Stuff","M","Map","J","Work","L","Goals","U","New idea","B","Build","F8","Mute","F11","Fullscreen","Esc","Back"};
        KeyBar(720-KeyBarWidth(row)/2,744,row);
    }
}
