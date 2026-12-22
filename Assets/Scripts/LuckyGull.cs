using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class TownState {
    public static readonly Vector3 Table=new Vector3(120,0,144), Slots=new Vector3(124,0,144);
    public List<int> hand=new List<int>(), dealer=new List<int>(), deck=new List<int>();
    public string result="Beat the dealer without going over 21.";
    public string slotResult="Match any two for 2x, all three for 8x.";
    public int wager,spinId;
    public int[] reels={0,1,2};
    public static int Total(List<int> cards){
        int sum=cards.Sum(c=>Mathf.Min(c%13+1,10));
        return sum<=11&&cards.Any(c=>c%13==0)?sum+10:sum;
    }
    int Draw(){
        int k=Random.Range(0,deck.Count),card=deck[k];deck.RemoveAt(k);return card;
    }
    string Resolve(int multiplier,string reason){
        int payout=wager*multiplier;
        wallet+=payout;
        result=reason+(payout>0?"   •   $"+payout+" returned":"");
        if(payout>0)Log("Blackjack return",payout);
        wager=0;return result;
    }
    string Casino(string op,int stake,Vector3 actor){
        if(Vector3.Distance(actor,Table)>4.95f || actor.z<Table.z-4.4f)return "Step inside "+Names.Casino;
        if(op=="spin"||op=="deal"){
            if(stake!=10&&stake!=25&&stake!=50)return "Invalid bet";
            if(stake>wallet)return "Insufficient cash";
            if(op=="deal" && wager>0)return "Finish the current hand";
            wallet-=stake;
            Log(op=="spin"?"Slots":"Blackjack",-stake);
        }
        if(op=="spin"){
            spinId++;
            for(int j=0;j<3;j++)reels[j]=Random.Range(0,7);
            int pairs=reels.Distinct().Count();
            int win=pairs==1?stake*8:pairs==2?stake*2:0;
            wallet+=win;
            if(win>0)Log("Slot return",win);
            slotResult=win>0?"Matched!   $"+win+" returned":"No match this spin.";
            return "";
        }
        if(op=="deal"){
            deck=Enumerable.Range(0,52).ToList();
            wager=stake;hand.Clear();dealer.Clear();
            for(int i=0;i<2;i++){hand.Add(Draw());dealer.Add(Draw());}
            result="Hit or stand?";
            if(Total(hand)==21||Total(dealer)==21)
                return Total(hand)==Total(dealer)?Resolve(1,"Push"):(Total(hand)==21?Resolve(2,"Blackjack!"):Resolve(0,"Dealer blackjack"));
            return "";
        }
        if(wager==0)return "Place your bet";
        if(op=="hit"){
            hand.Add(Draw());
            if(Total(hand)>21)return Resolve(0,"Bust!");
            if(Total(hand)<21)return "";
        }
        while(Total(dealer)<17)dealer.Add(Draw());
        int mine=Total(hand),house=Total(dealer);
        return house>21||mine>house?Resolve(2,"You win"):mine==house?Resolve(1,"Push"):Resolve(0,"Dealer wins");
    }
}
