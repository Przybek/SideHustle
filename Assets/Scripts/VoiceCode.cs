using System;

// Four bits per sample (IMA ADPCM). A packet carries its own starting state, so each one stands alone.
public static class VoiceCode {
    public const int Rate=8000,Frame=640;           // 80 ms
    static readonly int[] turn={-1,-1,-1,-1,2,4,6,8};
    static readonly int[] steps=Steps();
    static int[] Steps(){
        // The standard table: every step about a tenth larger than the one before.
        return new[]{7,8,9,10,11,12,13,14,16,17,19,21,23,25,28,31,34,37,41,45,50,55,60,66,73,80,88,97,107,118,130,143,157,173,190,209,230,253,279,307,337,371,408,449,494,544,598,658,724,796,876,963,1060,1166,1282,1411,
            1552,1707,1878,2066,2272,2499,2749,3024,3327,3660,4026,4428,4871,5358,5894,6484,7132,7845,8630,9493,10442,11487,12635,13899,15289,16818,18500,20350,22385,24623,27086,29794,32767};
    }
    static int Clamp(int v,int a,int b)=>v<a?a:v>b?b:v;
    static void Move(int code,ref int value,ref int index){
        int step=steps[index],diff=step>>3;
        if((code&4)!=0)diff+=step;if((code&2)!=0)diff+=step>>1;if((code&1)!=0)diff+=step>>2;
        value=Clamp((code&8)!=0?value-diff:value+diff,-32768,32767);
        index=Clamp(index+turn[code&7],0,88);
    }
    public static string Pack(float[] wave,int from,int count,ref int value,ref int index){
        count&=~1;
        var data=new byte[4+count/2];
        data[0]=(byte)(value&255);data[1]=(byte)(value>>8&255);data[2]=(byte)index;data[3]=0;
        for(int i=0;i<count;i++){
            int want=Clamp((int)(wave[from+i]*32000),-32768,32767),gap=want-value,step=steps[index],code=0;
            if(gap<0){code=8;gap=-gap;}
            if(gap>=step){code|=4;gap-=step;}
            if(gap>=step>>1){code|=2;gap-=step>>1;}
            if(gap>=step>>2)code|=1;
            Move(code,ref value,ref index);
            data[4+i/2]|=(byte)(i%2==0?code:code<<4);
        }
        return Convert.ToBase64String(data);
    }
    // Null when the text is not a voice packet.
    public static float[] Unpack(string text){
        if(string.IsNullOrEmpty(text)||text.Length>1400||text.Length%4!=0)return null;
        byte[] data;
        try{data=Convert.FromBase64String(text);}catch(FormatException){return null;}
        if(data.Length<6)return null;
        int value=(short)(data[0]|data[1]<<8),index=Clamp(data[2],0,88);
        var wave=new float[(data.Length-4)*2];
        for(int i=0;i<wave.Length;i++){
            Move(i%2==0?data[4+i/2]&15:data[4+i/2]>>4,ref value,ref index);
            wave[i]=value/32000f;
        }
        return wave;
    }
}
