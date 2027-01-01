// UKR and RU by Siafu — перевод We Escaped a Twisted Game.
// Текст подменяется только в момент отрисовки: сама игра и сеть по-прежнему видят английские строки,
// поэтому коды, загадки и игра с напарником без мода не меняются.
using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using System.Text;using System.Text.RegularExpressions;
using BepInEx;using BepInEx.Configuration;using BepInEx.Logging;using BepInEx.Unity.IL2CPP;using HarmonyLib;
using Il2CppInterop.Runtime.Injection;using TMPro;using UnityEngine;using UnityEngine.TextCore.LowLevel;
namespace SiafuTranslation{
[BepInPlugin("siafu.twisted.ukr.ru","UKR and RU by Siafu","1.0.0")]
public class Plugin:BasePlugin{
  internal static ManualLogSource L;internal static string Dir;internal static ConfigEntry<string> Lang;
  public override void Load(){
    L=Log;Dir=Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
    Lang=Config.Bind("General","Language","auto","auto, uk, ru, en");
    Tr.Load();Tr.SetLang(Lang.Value);
    new Harmony("siafu.twisted").PatchAll(typeof(Patches));
    ClassInjector.RegisterTypeInIl2Cpp<Runner>();
    var go=new GameObject("SiafuTranslation"){hideFlags=HideFlags.HideAndDontSave};UnityEngine.Object.DontDestroyOnLoad(go);go.AddComponent<Runner>();
#if DEV
    Application.runInBackground=true;
#endif
    L.LogInfo("Loaded "+Tr.Count+" lines, language "+Tr.Cur);
  }
}
static class Tr{
  class Row{public string en,ru,uk;} class Tpl{public Regex r;public Row row;public string[] names;}
  static readonly Dictionary<string,Row> D=new(),Exact=new();static readonly List<Tpl> T=new();static readonly List<Row> P=new(),LongRows=new();
  static readonly Dictionary<string,string> Cache=new();
  public static string Cur="en";public static int Count=>D.Count;public static readonly HashSet<string> Missing=new();
  static string Un(string s)=>s.Replace("\\r","").Replace("\\n","\n").Replace("\\t"," ");
  static string Norm(string s)=>Regex.Replace(Un(s).Replace("\u200b","").Replace('’','\''),@"\s+"," ").Trim().ToLowerInvariant();
  static readonly Regex Ph=new(@"\[KEYBIND\w*\]|\bX\b|\bNUMBER\b|\bPUZZLE\b");
  public static void Load(){
    Letters.Load();D.Clear();Exact.Clear();T.Clear();P.Clear();LongRows.Clear();Cache.Clear();
    foreach(var l in File.ReadAllLines(Path.Combine(Plugin.Dir,"texts.txt"),Encoding.UTF8)){
      if(l.Length==0||l[0]=='#')continue;var a=l.Split(" ⇒ ");if(a.Length!=3||a[1]=="@keep")continue;
      var w=new Row{en=Un(a[0]),ru=Un(a[1]),uk=Un(a[2])};D[Norm(a[0])]=w;Exact[w.en.Trim()]=w;
      if(Ph.IsMatch(a[0])){var ns=Ph.Matches(w.en).Select(m=>m.Value).ToArray();int i=0;var parts=Ph.Split(w.en);
        var sb=new StringBuilder("^\\s*");for(i=0;i<parts.Length;i++){sb.Append(Regex.Replace(Regex.Escape(parts[i]).Replace("\\ "," ").Replace("\\n"," "),@"\s+","\\s+"));if(i<ns.Length)sb.Append("(.+?)");}
        T.Add(new Tpl{r=new Regex(sb+"\\s*$",RegexOptions.IgnoreCase|RegexOptions.Singleline),row=w,names=ns});}
      if(w.en.EndsWith(":"))P.Add(w); if(w.en.Length>=25&&!Ph.IsMatch(w.en))LongRows.Add(w);
    }
  }
  static string Pick(Row r)=>Cur=="ru"?r.ru:r.uk;
  public static void SetLang(string v){
    if(v!="uk"&&v!="ru"&&v!="en"){var c=System.Globalization.CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;v=c=="ru"?"ru":"uk";}
    Cur=v;Cache.Clear();Fit.Clear();
  }
  public static string Get(string s){
    if(Cur=="en"||string.IsNullOrEmpty(s))return null;
    if(Cache.TryGetValue(s,out var r))return r;
    r=Find(s);if(Cache.Count>4000)Cache.Clear();Cache[s]=r;
    if(r==null&&Regex.IsMatch(s,"[A-Za-z]{2}")&&Missing.Count<3000)Missing.Add(s);
    return r;
  }
  static string Case(string src,string t){bool up=src.Any(char.IsLetter)&&src==src.ToUpperInvariant()&&src.Count(char.IsLetter)>1;return up?t.ToUpperInvariant():t;}
  static string Find(string s){
    var n=Norm(s);if(n.Length==0)return null;
    if(Exact.TryGetValue(s.Trim(),out var w)||D.TryGetValue(n,out w)){var t=Pick(w);
      if(t.StartsWith("@+")){var e=w.en.Split('\n');var u=t.Substring(2).Split('/');var b=new StringBuilder("<size=84%>"); // перевод мелко под каждой строкой стиха
        for(int i=0;i<e.Length;i++){b.Append("<line-height=.52em>").Append(e[i]).Append("\n<line-height=.82em><size=44%><alpha=#B8><indent=5.5%>").Append(i<u.Length?u[i].Trim():"").Append("</indent><alpha=#FF><size=84%>");if(i<e.Length-1)b.Append('\n');}return b.ToString();}
      return s.EndsWith(" ")?Case(s,t)+" ":Case(s,t);}
    foreach(var p in T){var m=p.r.Match(s);if(!m.Success)continue;int i=0;
      return Ph.Replace(Pick(p.row),x=>{var k=Array.IndexOf(p.names,x.Value);i++;var v=m.Groups[k+1].Value;return D.TryGetValue(Norm(v),out var q)?Pick(q):v;});}
    var rm=Regex.Match(s,@"^\s*([a-z ]+?)(\s*\d+)\s*$");if(rm.Success&&D.TryGetValue(Norm(rm.Groups[1].Value),out var rw)&&Pick(rw).Contains('('))return Pick(rw)+rm.Groups[2].Value;
    foreach(var p in P)if(s.Length>p.en.Length&&s.StartsWith(p.en,StringComparison.OrdinalIgnoreCase))return Pick(p)+s.Substring(p.en.Length);
    if(n.Length>=4)foreach(var p in LongRows){var e=Norm(p.en);if(n.Length<e.Length&&e.StartsWith(n)){var t=Pick(p);if(t.StartsWith("@+"))return null;return t.Substring(0,Math.Max(1,t.Length*n.Length/e.Length));}}
    return null;
  }
}
// Загадка со стихом: буквы на цветной стене и ответ наверху показываем буквами своего языка. Пары взаимно однозначны, поэтому цвета шаров и проверка в игре остаются прежними
static class Letters{
  static readonly Dictionary<string,Dictionary<char,char>> M=new();static readonly Dictionary<int,string> Set=new();
  public static void Load(){M.Clear();var f=Path.Combine(Plugin.Dir,"letters.txt");if(!File.Exists(f))return;
    foreach(var l in File.ReadAllLines(f,Encoding.UTF8)){var a=l.Split(' ',StringSplitOptions.RemoveEmptyEntries);if(a.Length<3)continue;var d=new Dictionary<char,char>();for(int i=2;i<a.Length;i++)d[a[i][0]]=a[i][1];M[a[0]+a[1]]=d;}}
  public static string Get(TMP_Text t,string s){
    if(Tr.Cur=="en"||s==null||s.Length!=1||t.TryCast<TextMeshPro>()==null)return null;
    int id=t.GetInstanceID();if(!Set.TryGetValue(id,out var k)){k="";var g=t.transform.parent;if(g!=null&&(g.name=="Static Letters"||g.name=="Password Letters")&&g.parent!=null)k=g.parent.name;Set[id]=k;}
    if(k==""||!M.TryGetValue(Tr.Cur+k,out var d)||!d.TryGetValue(char.ToLowerInvariant(s[0]),out var r))return null;
    return (char.IsUpper(s[0])?char.ToUpperInvariant(r):r).ToString();}
}
static class Fonts{
  static readonly Dictionary<string,TMP_FontAsset> Mine=new();static readonly HashSet<int> Done=new();
  public static bool Blood(string n)=>n.StartsWith("Anti-everything")||n is "Red" or "Orange" or "Yellow" or "Green" or "LightBlue" or "Blue" or "Purple" or "Pink";
  static string For(string n){
    if(Blood(n))return "SiafuBlood";if(n.StartsWith("GavinScary"))return "SiafuScratch";
    foreach(var w in new[]{"SemiBold","Bold","Medium"})if(n.StartsWith("Cinzel-"+w))return "SiafuCapitals-"+w;
    return "SiafuCapitals-Regular";}
  // В Anti-everything кириллица заведена пустой, поэтому свои буквы ставим на служебные коды
  static readonly Dictionary<string,string> PC=new();
  public static string Pua(string t){if(PC.TryGetValue(t,out var r))return r;var b=new StringBuilder(t.Length);
    foreach(var c in t)b.Append(c>=0x400&&c<0x500?(char)(0xE000+c-0x400):c is '’' or '–' or '…' or '«' or '»'?(char)(0xE100+(c&0xFF)):c>='A'&&c<='Z'?char.ToLowerInvariant(c):c);return PC[t]=b.ToString();}
  static TMP_FontAsset Make(string n){
    if(Mine.TryGetValue(n,out var f)&&f!=null)return f;
    var font=new Font();Font.Internal_CreateFontFromPath(font,Path.Combine(Plugin.Dir,"fonts",n+".ttf"));font.name=n;font.hideFlags=HideFlags.HideAndDontSave;
    f=TMP_FontAsset.CreateFontAsset(font,90,9,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,true);
    if(f==null){Plugin.L.LogError("Font failed: "+n);return null;}
    f.name=n;f.hideFlags=HideFlags.HideAndDontSave;if(f.material!=null)f.material.hideFlags=HideFlags.HideAndDontSave;
    foreach(var t in f.atlasTextures)if(t!=null)t.hideFlags=HideFlags.HideAndDontSave;
    var ok=f.TryAddCharacters("абвгдеёжзийклмнопрстуфхцчшщъыьэюяіїєґАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯІЇЄҐ",false);
    Plugin.L.LogInfo("Font "+n+" ready "+ok);Mine[n]=f;return f;}
  public static void Ensure(TMP_FontAsset a){
    if(a==null)return;int id=a.GetInstanceID();if(!Done.Add(id))return;
    try{var f=Make(For(a.name));if(f==null)return;var l=a.fallbackFontAssetTable;if(l==null){l=new Il2CppSystem.Collections.Generic.List<TMP_FontAsset>();a.fallbackFontAssetTable=l;}
      l.Insert(0,f);}catch(Exception e){Plugin.L.LogError("Font "+a.name+": "+e);}}
}
// Перевод длиннее оригинала: ужимаем, чтобы он занимал не больше места, чем английский текст или его рамка
static class Fit{
  public static bool Busy;static readonly Dictionary<string,string> C=new();
  public static void Clear()=>C.Clear();
  static readonly Dictionary<int,bool> B1=new();
  public static bool OneLine(TMP_Text t){var id=t.GetInstanceID();if(B1.TryGetValue(id,out var v))return v;var s=t.m_text;
    return B1[id]=(s==null||!s.Contains('\n'))&&t.TryCast<TextMeshProUGUI>()!=null&&(t.GetComponentInParent<Michsky.UI.Heat.ButtonManager>()!=null||t.GetComponentInParent<Michsky.UI.Heat.PanelButton>()!=null);}
  // Склейка: предлоги и союзы держим со следующим словом, «ли/же/бы» — с предыдущим, устойчивые пары не рвём
  static string Glue(string x){
    x=Regex.Replace(x,@"(?<![\p{L}\p{N}\u00A0])(\p{L}{1,2}|\d+) (?=\S)",m=>m.Groups[1].Value.ToLowerInvariant() is "ли" or "же" or "бы" or "б"?m.Value:m.Groups[1].Value+"\u00A0");
    x=Regex.Replace(x," (?=(ли|же|бы|б|–|—|=)(\\s|$))","\u00A0",RegexOptions.IgnoreCase);
    return Regex.Replace(x,"(друг) (друг)|(одне) (одно)",m=>m.Value.Replace(' ','\u00A0'),RegexOptions.IgnoreCase);}
  // Ровная разбивка надписей в мире игры: строки близкой длины, без одинокого слова в конце
  public static string Wrap(TMP_Text t,string en,string raw,bool wall){
    if(!t.enableWordWrapping||t.enableAutoSizing||raw.Contains('<')||t.TryCast<TextMeshProUGUI>()!=null)return null;
    var rc=t.rectTransform.rect;var mg=t.margin;float w=(rc.width-mg.x-mg.z)*.985f,ih=rc.height-mg.y-mg.w;if(w<=0)return null;
    var key="W"+t.GetInstanceID()+"|"+w+"|"+ih+"|"+t.fontSize+"|"+raw;if(C.TryGetValue(key,out var c))return c;
    Busy=true;try{
      Func<string,string> F=x=>wall?Fonts.Pua(x):x;float inf=float.PositiveInfinity;
      var a=t.GetPreferredValues(en,w/.985f,inf);int enLines=Mathf.Max(1,Mathf.RoundToInt(a.y/Mathf.Max(.0001f,t.GetPreferredValues("A",inf,inf).y)));
      float mh=(wall?a.y:Mathf.Max(a.y,ih))*1.03f,mw=wall?Mathf.Min(w,a.x*(enLines>1?1.08f:1.2f)):w;
      if(wall&&Up(t,"LabyrintPainting")){mw=a.x*1.04f;enLines=1;} // на карте лабиринта справа сразу стена
      if(wall&&Up(t,"RoomNames")){mw=t.GetPreferredValues("battlestation 10",inf,inf).x*1.15f;enLines=1;} // над окном пусто: имя комнаты с координатой должно читаться издалека
      var paras=raw.Split('\n').Select(x=>Glue(x.Trim()).Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(y=>y.Replace('\u00A0',' ')).ToArray()).ToArray();
      float sp=t.GetPreferredValues(F("н н"),inf,inf).x-t.GetPreferredValues(F("нн"),inf,inf).x;
      var wd=paras.Select(q=>q.Select(x=>t.GetPreferredValues(F(x),inf,inf).x).ToArray()).ToArray();
      string res=null,first=null;
      if(wall&&raw.StartsWith("[1] ")){ // стих-загадка: строки не рвём, шаг строк и ширина как у английского
        float em=t.fontSize*(t.isOrthographic?1f:.1f),one=t.GetPreferredValues("A",inf,inf).y,lh=(a.y-one)/Mathf.Max(1,enLines-1)/em*.8f,mx=raw.Split('\n').Max(x=>t.GetPreferredValues(F(x),inf,inf).x);
        int k=Mathf.Clamp((int)(100*Mathf.Min(1f,a.x*1.02f/mx)),60,100);return C[key]="<line-height="+lh.ToString("0.###",System.Globalization.CultureInfo.InvariantCulture)+"em><size="+k+"%>"+F(raw);}
      for(int k=100;k>=52;k-=4){float lim=mw*100/k;bool ok=true;var L=new List<string>();
        for(int i=0;i<paras.Length;i++){if(paras[i].Length==0){L.Add("");continue;}var z=Split(paras[i],wd[i],sp,lim);if(z==null){ok=false;break;}L.AddRange(z);}
        if(!ok)continue;var body=F(string.Join("\n",L));res=k==100?body:"<size="+k+"%>"+body;
        if(t.GetPreferredValues(res,inf,inf).y>mh)continue;
        if(wall&&k>60&&L.Count>enLines)continue; // на стене не больше строк, чем в оригинале
        bool lone=L.Count>1&&L[^1].Length>0&&!L[^1].Contains(' ')&&paras[^1].Length>2;
        if(!lone){first=res;break;} first??=res;if(k<=84)break;} // чуть мельче, лишь бы не оставлять одинокое слово
      res=first??res;
      if(C.Count>4000)C.Clear();return C[key]=res;
    }catch(Exception e){Plugin.L.LogError("Wrap: "+e);return null;}finally{Busy=false;}
  }
  static List<string> Split(string[] q,float[] v,float sp,float lim){
    int n=q.Length;if(v.Max()>lim)return null;float Len(int i,int j){float s=0;for(int k=i;k<j;k++)s+=v[k];return s+sp*(j-i-1);}
    int need=1;float cur=v[0];for(int i=1;i<n;i++){if(cur+sp+v[i]<=lim)cur+=sp+v[i];else{need++;cur=v[i];}}
    var best=new float[need+1,n+1];var from=new int[need+1,n+1];for(int l=0;l<=need;l++)for(int j=0;j<=n;j++)best[l,j]=1e30f;best[0,0]=0;
    for(int l=1;l<=need;l++)for(int j=l;j<=n;j++)for(int i=l-1;i<j;i++){float x=Len(i,j);if(x>lim*1.0001f||best[l-1,i]>=1e30f)continue;
      float g=x/lim,cost=best[l-1,i]+(1-g)*(1-g);if(i>0&&".,!?:;".IndexOf(q[i-1][^1])>=0)cost-=.06f;if(j==n&&i==n-1&&n>2)cost+=.35f; // охотнее рвём после знака препинания
      if(cost<best[l,j]){best[l,j]=cost;from[l,j]=i;}}
    var r=new List<string>();for(int l=need,j=n;l>0;l--){int i=from[l,j];r.Insert(0,string.Join(" ",q[i..j]));j=i;}return r;}
  public static bool Up(TMP_Text t,string n){for(var q=t.transform;q!=null;q=q.parent)if(q.name==n)return true;return false;}
  public static string Do(TMP_Text t,string en,string tr){
    if(t.enableAutoSizing||tr.Contains("<size="))return tr;
    var r=t.rectTransform.rect;if(r.width<=0)return tr;
    var key=t.GetInstanceID()+"|"+r.width+"|"+r.height+"|"+t.fontSize+"|"+tr;if(C.TryGetValue(key,out var c))return c;
    var ui=t.TryCast<TextMeshProUGUI>()!=null;
    // кнопки растягиваются под текст сами: не ужимаем, только запрещаем перенос
    if(ui&&OneLine(t)){var tight=tr.Length>en.Length*1.35f&&(Up(t,"JoinGameModal")||Up(t,"CreateGame")); // в окнах с узкой рамкой
      var cell=tr.Length>9&&(Up(t,"BindingPrimary")||Up(t,"BindingSecondary")||Up(t,"WaitingForInput")||Up(t,"WaitinfForInput2")); // ячейка клавиши вмещает около 9 букв
      return C[key]=(cell?"<size="+1000/tr.Length+"%>":tight?"<size=86%>":"")+"<nobr>"+tr+"</nobr>";}
    if(ui&&!t.enableWordWrapping&&(t.GetComponent<UnityEngine.UI.ContentSizeFitter>()!=null||t.transform.parent?.GetComponent<UnityEngine.UI.LayoutGroup>()!=null))return C[key]=tr;
    var wall=t.font!=null&&Fonts.Blood(t.font.name); // на стенах рядом стоят предметы: держимся места английской надписи
    var res=tr;Busy=true;
    try{
      var mg=t.margin;float iw=r.width-mg.x-mg.z,ih=r.height-mg.y-mg.w;float w=t.enableWordWrapping&&iw>0?iw:float.PositiveInfinity;
      var a=t.GetPreferredValues(en,w,float.PositiveInfinity);float mh=Mathf.Max(a.y,ih)*1.02f,mw=Mathf.Max(a.x,iw)*(ui?1.6f:1.01f);
      if(wall||!t.enableWordWrapping||a.y>ih)mh=a.y*1.02f;if(wall)mw=a.x*1.2f;
      foreach(var k in new[]{100,94,88,82,76,70,64,58}){res=k==100?tr:"<size="+k+"%>"+tr;var b=t.GetPreferredValues(res,w*.985f,float.PositiveInfinity);if(b.y<=mh&&(t.enableWordWrapping&&!wall||b.x<=mw))break;}
    }catch(Exception e){Plugin.L.LogError("Fit: "+e);res=tr;}finally{Busy=false;}
    if(C.Count>4000)C.Clear();return C[key]=res;}
}
[HarmonyPatch]
static class Patches{
  [HarmonyPatch(typeof(TMP_Text),nameof(TMP_Text.ParseInputText)),HarmonyPrefix]
  static void Pre(TMP_Text __instance,out string __state){
    __state=null;if(Fit.Busy)return;
    // пункты меню и кнопки всегда в одну строку, даже когда увеличиваются под курсором
    try{if(Tr.Cur!="en"&&__instance.enableWordWrapping&&Fit.OneLine(__instance))__instance.m_enableWordWrapping=false;}catch{}
    try{var s=__instance.m_text;var t=LangRow.Skip.Contains(__instance.GetInstanceID())?null:Tr.Get(s);var one=t==null?Letters.Get(__instance,s):null;
      if(t!=null&&(t.ToLowerInvariant() is "открытая" or "закрытая" or "відкрита" or "закрита")&&Fit.Up(__instance,"ServerBrowser")){bool cap=t==t.ToUpperInvariant();t=t.ToLowerInvariant().EndsWith("ая")?t[..^2]+"ые":t[..^1]+"і";if(cap)t=t.ToUpperInvariant();} // в списке игр фильтры во множественном числе
      t??=one;if(t==null){if(s!=null)foreach(var ch in s)if(ch>=0x400&&ch<0x500){Fonts.Ensure(__instance.font);break;}return;}
      var inp=__instance.GetComponentInParent<TMP_InputField>();if(inp!=null&&inp.textComponent==__instance&&!s.TrimEnd('\u200b',' ').EndsWith("..."))return; // это подсказка игры, а не ввод игрока
      var fo=__instance.font;Fonts.Ensure(fo);__state=s;var blood=fo!=null&&Fonts.Blood(fo.name);if(one!=null){__instance.m_text=Fonts.Pua(one);return;}
      var z=Fit.Wrap(__instance,s,t,blood);__instance.m_text=z??Fit.Do(__instance,s,blood?Fonts.Pua(t):t);}catch(Exception e){Plugin.L.LogError(e.GetType().Name+" ["+__instance?.name+"] text="+__instance?.m_text+" rect="+(__instance?.rectTransform==null)+" font="+(__instance?.font==null)+"\n"+e.StackTrace);}
  }
  [HarmonyPatch(typeof(TMP_Text),nameof(TMP_Text.ParseInputText)),HarmonyPostfix]
  static void Post(TMP_Text __instance,string __state){if(__state!=null)__instance.m_text=__state;}
}
// Картинки с текстом: подменяем содержимое текстуры, оригинал держим в видеопамяти, чтобы вернуть английский
static class Pics{
  static readonly string[] N={"NoneEscaped","OneEscaped","Graffiti_Large_11","Graffiti_Large_14","blueprintImage"};
  static readonly Dictionary<string,(Texture2D t,RenderTexture o)> F=new();static string done="en";
  public static bool All=>F.Count==N.Length;
  public static void Scan(){int had=F.Count;foreach(var o in Resources.FindObjectsOfTypeAll(Il2CppInterop.Runtime.Il2CppType.Of<Texture2D>())){if(Array.IndexOf(N,o.name)<0||F.ContainsKey(o.name))continue;var t=o.Cast<Texture2D>();
      var rt=new RenderTexture(t.width,t.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){hideFlags=HideFlags.HideAndDontSave};Graphics.Blit(t,rt);F[o.name]=(t,rt);}
    if(F.Count!=had){done="";Apply();Plugin.L.LogInfo("Pictures "+F.Count+"/"+N.Length);}}
  public static void Apply(){if(done==Tr.Cur)return;done=Tr.Cur;
    foreach(var k in F){try{if(Tr.Cur=="en"){ // исходные картинки закрыты для чтения, поэтому возвращаем их из сохранённой копии через PNG
        var a=RenderTexture.active;RenderTexture.active=k.Value.o;var c=new Texture2D(k.Value.o.width,k.Value.o.height,TextureFormat.RGBA32,false);c.ReadPixels(new Rect(0,0,c.width,c.height),0,0);c.Apply();RenderTexture.active=a;
        ImageConversion.LoadImage(k.Value.t,ImageConversion.EncodeToPNG(c),false);UnityEngine.Object.Destroy(c);}
      else ImageConversion.LoadImage(k.Value.t,File.ReadAllBytes(Path.Combine(Plugin.Dir,"pics",k.Key+"."+Tr.Cur+".png")),false);}catch(Exception e){Plugin.L.LogError("Picture "+k.Key+": "+e);}}}
}
// Строка «Мова / Language» в настройках: копия родной строки со стрелками, стоит между «Показывать FPS» и «Яркостью»
static class LangRow{
  const string Root="Settings/Panel Manager/Graphics Panel/Scroll View/Viewport/Content/Your Content/GraphicSettings";
  static Michsky.UI.Heat.HorizontalSelector sel;static TMP_Text title;static readonly string[] O={"uk","ru","en"};
  public static readonly HashSet<int> Skip=new(); // названия языков не переводим
  public static bool Ready=>sel!=null;
  public static void Make(){var ui=GameObject.Find("UI");if(ui==null)return;var box=ui.transform.Find(Root);var src=box?.Find("Frame Rate");if(src==null||src.gameObject.activeInHierarchy)return;
    var c=UnityEngine.Object.Instantiate(src.gameObject,box);c.name="SiafuLanguage";c.transform.SetSiblingIndex(box.Find("Brightness").GetSiblingIndex());
    var q=c.GetComponentInChildren<Michsky.UI.Heat.HorizontalSelector>(true);q.onValueChanged=new Michsky.UI.Heat.HorizontalSelector.HorizontalSelectorEvent();
    q.saveSelected=false;q.invokeOnAwake=false;q.useLocalization=false;q.loopSelection=true;q.items.Clear();foreach(var n in new[]{"Українська","Русский","English"})q.CreateNewItem(n);
    q.defaultIndex=q.index=Array.IndexOf(O,Tr.Cur);
    q.onValueChanged.AddListener((UnityEngine.Events.UnityAction<int>)(Action<int>)(i=>{if(i>=0&&i<3&&O[i]!=Tr.Cur){Plugin.Lang.Value=O[i];Set(O[i]);}}));
    title=c.transform.Find("Text").GetComponent<TMP_Text>();foreach(var t in new TMP_Text[]{title,q.label,q.labelHelper})Skip.Add(t.GetInstanceID());
    // в паузе рамки кнопок фиксированной ширины, под длинные слова их надо расширить
    var pm=ui.transform.Find("InGameMenu/MenuPanel");if(pm!=null)foreach(var n in new[]{"Options","Leave game","Bug report"}){var b=pm.Find(n)?.TryCast<RectTransform>();if(b!=null)b.sizeDelta=new Vector2(b.sizeDelta.x*1.36f,b.sizeDelta.y);}
    sel=q;Show();}
  static void Show(){if(title!=null)title.text=Tr.Cur=="uk"?"Мова / Language":Tr.Cur=="ru"?"Язык / Language":"Language / Мова";}
  public static void Set(string v){Tr.SetLang(v);if(sel!=null&&sel.index!=Array.IndexOf(O,v)){sel.index=Array.IndexOf(O,v);if(sel.isActiveAndEnabled)sel.UpdateUI();else sel.label.text=sel.labelHelper.text=sel.items[sel.index].itemTitle;}Pics.Apply();Show();Runner.Refresh();}
}
public class Runner:MonoBehaviour{
  float tick;int tries;
  void Slow(){if(again>0){again--;try{Relayout();}catch(Exception e){Plugin.L.LogError(e);}}if(Time.unscaledTime<tick)return;tick=Time.unscaledTime+1f;
    try{if(!LangRow.Ready)LangRow.Make();if(!Pics.All&&tries++<120)Pics.Scan();}catch(Exception e){Plugin.L.LogError(e);tick=float.MaxValue;}}
  public Runner(IntPtr p):base(p){}
  public static void Refresh(){foreach(var o in Resources.FindObjectsOfTypeAll(Il2CppInterop.Runtime.Il2CppType.Of<TMP_Text>())){var t=o.Cast<TMP_Text>();t.havePropertiesChanged=true;t.SetAllDirty();}again=2;}
  static int again; // после смены языка кнопкам нужно заново разложиться по новой ширине
  static void Relayout(){foreach(var o in Resources.FindObjectsOfTypeAll(Il2CppInterop.Runtime.Il2CppType.Of<UnityEngine.UI.LayoutGroup>())){var g=o.Cast<UnityEngine.UI.LayoutGroup>();if(g.isActiveAndEnabled)UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(g.transform.Cast<RectTransform>());}}
#if !DEV
  void Update(){Slow();}
#endif
#if DEV
  float next;readonly string cmd=Path.Combine(Paths.BepInExRootPath,"siafu-cmd.txt");readonly Queue<string> q=new();
  void LateUpdate(){Dev.Tick();}
  void Update(){
    Slow();
    if(Time.unscaledTime<next)return;next=Time.unscaledTime+.35f;
    if(q.Count==0&&File.Exists(cmd)){try{foreach(var l in File.ReadAllLines(cmd))q.Enqueue(l);}catch{return;}}
    if(q.Count==0)return;var c=q.Dequeue();try{Dev.Run(c);}catch(Exception e){Plugin.L.LogError(c+": "+e);}
    if(q.Count==0)try{File.Delete(cmd);}catch{}
  }
#endif
}
}
