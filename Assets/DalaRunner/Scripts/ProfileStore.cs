using System;
using System.Collections.Generic;
using UnityEngine;

namespace DalaRunner
{
    [Serializable] public class RunRecord { public int Score, Coins, Metres; public string Date; }
    [Serializable] public class Profile {
        public int Wallet, MagnetLevel, ShieldLevel, CoinLevel, Revives;
        public string Equipped = "Erzhan";
        public List<string> Owned = new List<string> { "Erzhan" };
        public List<RunRecord> Records = new List<RunRecord>();
        public bool Sound = true, Vibration = true;
    }
    public struct HeroInfo {
        public string Id, Name, Title; public int Price;
        public HeroInfo(string id, string name, string title, int price){ Id=id; Name=name; Title=title; Price=price; }
    }
    public enum Upgrade { Magnet, Shield, Coins, Revive }
    public static class Catalog {
        public static readonly HeroInfo[] Heroes = {
            new HeroInfo("Erzhan","Ержан","Дала кезбесі",0),
            new HeroInfo("Aiganym","Айғаным","Жел жүйрігі",350),
            new HeroInfo("Batyr","Батыр","Дала батыры",800),new HeroInfo("Altyn","Алтын","Үкілі ару",550),new HeroInfo("Arlan","Арлан","Дала мергені",1100)
        };
        public const int MaxLevel=3;
        public static int Cost(Upgrade u, int level) {
            if(u==Upgrade.Revive) return 120;
            if(level>=MaxLevel) return 0;
            int baseCost=u==Upgrade.Coins?220:u==Upgrade.Shield?180:150;
            return baseCost*(level+1);
        }
        public static string UpgradeName(Upgrade u) {
            switch(u){case Upgrade.Magnet:return "Магнит";case Upgrade.Shield:return "Тұмар";case Upgrade.Coins:return "Теңге табысы";default:return "Қайта тірілу жетоны";}
        }
        public static string UpgradeDescription(Upgrade u,int level) {
            switch(u){case Upgrade.Magnet:return (8+level*3)+" секунд теңге тартады";
                case Upgrade.Shield:return (10+level*4)+" секунд ішінде бір соққыдан қорғайды";
                case Upgrade.Coins:return (1+level)+" теңге әр монета үшін";
                default:return "Бір жүгіруде бір рет жалғастыру";}
        }
    }
    // Pure economy operations: can be tested with a new Profile without modifying a real save.
    public static class EconomyRules {
        public static int Level(Profile data,Upgrade u){
            switch(u){case Upgrade.Magnet:return data.MagnetLevel;case Upgrade.Shield:return data.ShieldLevel;
                case Upgrade.Coins:return data.CoinLevel;default:return data.Revives;}
        }
        public static bool BuyHero(Profile data,string id,out string message){
            var hero=Array.Find(Catalog.Heroes,h=>h.Id==id);
            if(string.IsNullOrEmpty(hero.Id)){message="Кейіпкер табылмады";return false;}
            if(data.Owned.Contains(id)){data.Equipped=id;message="Кейіпкер таңдалды";return true;}
            if(data.Wallet<hero.Price){message="Теңге жеткіліксіз";return false;}
            data.Wallet-=hero.Price;data.Owned.Add(id);data.Equipped=id;message="Сатып алынды!";return true;
        }
        public static bool BuyUpgrade(Profile data,Upgrade u,out string message){
            int level=Level(data,u);
            if((u!=Upgrade.Revive&&level>=Catalog.MaxLevel)||(u==Upgrade.Revive&&level>=99)){message="Ең жоғары деңгей";return false;}
            int cost=Catalog.Cost(u,level);
            if(data.Wallet<cost){message="Теңге жеткіліксіз";return false;}
            data.Wallet-=cost;
            switch(u){case Upgrade.Magnet:data.MagnetLevel++;break;case Upgrade.Shield:data.ShieldLevel++;break;
                case Upgrade.Coins:data.CoinLevel++;break;case Upgrade.Revive:data.Revives++;break;}
            message="Сатып алынды!";return true;
        }
        public static bool ConsumeRevive(Profile data){if(data.Revives<=0)return false;data.Revives--;return true;}
        public static void Record(Profile data,int score,int coins,int metres){
            data.Records.Add(new RunRecord{Score=Mathf.Max(0,score),Coins=Mathf.Max(0,coins),Metres=Mathf.Max(0,metres),Date=DateTime.Now.ToString("yyyy-MM-dd")});
            data.Records.Sort((a,b)=>b.Score.CompareTo(a.Score));if(data.Records.Count>10)data.Records.RemoveRange(10,data.Records.Count-10);
        }
    }
    public static class ProfileStore {
        const string Key="DalaRunner.Unity.Profile.v1";
        static Profile data;
        public static Profile Data { get { if(data==null) Load(); return data; } }
        public static event Action Changed;
        public static void Load(){
            try { data=JsonUtility.FromJson<Profile>(PlayerPrefs.GetString(Key,"")); } catch { data=null; }
            if(data==null) data=new Profile();
            if(data.Owned==null) data.Owned=new List<string>();
            if(!data.Owned.Contains("Erzhan")) data.Owned.Add("Erzhan");
            if(!data.Owned.Contains(data.Equipped))data.Equipped="Erzhan";
            if(data.Records==null)data.Records=new List<RunRecord>();
            data.Records.RemoveAll(r=>r==null||r.Score<0);
            data.Records.Sort((a,b)=>b.Score.CompareTo(a.Score));
            if(data.Records.Count>10)data.Records.RemoveRange(10,data.Records.Count-10);
            data.Wallet=Mathf.Max(0,data.Wallet);data.Revives=Mathf.Clamp(data.Revives,0,99);
            data.MagnetLevel=Mathf.Clamp(data.MagnetLevel,0,Catalog.MaxLevel);
            data.ShieldLevel=Mathf.Clamp(data.ShieldLevel,0,Catalog.MaxLevel);
            data.CoinLevel=Mathf.Clamp(data.CoinLevel,0,Catalog.MaxLevel);
        }
        public static void Save(){ PlayerPrefs.SetString(Key,JsonUtility.ToJson(Data));PlayerPrefs.Save(); }
        static void Notify(bool save=true){ if(save)Save(); Changed?.Invoke(); }
        public static int Level(Upgrade u) { switch(u){case Upgrade.Magnet:return Data.MagnetLevel;case Upgrade.Shield:return Data.ShieldLevel;case Upgrade.Coins:return Data.CoinLevel;default:return Data.Revives;} }
        public static float MagnetSeconds=>8+Data.MagnetLevel*3;
        public static float ShieldSeconds=>10+Data.ShieldLevel*4;
        public static int CoinValue=>1+Data.CoinLevel;
        public static void Credit(int amount){ if(amount<=0)return;Data.Wallet=(int)Math.Min(int.MaxValue,(long)Data.Wallet+amount);Notify(); }
        public static bool PurchaseHero(string id,out string message){
            bool success=EconomyRules.BuyHero(Data,id,out message);if(success)Notify();return success;
        }
        public static bool PurchaseUpgrade(Upgrade u,out string message){
            bool success=EconomyRules.BuyUpgrade(Data,u,out message);if(success)Notify();return success;
        }
        public static bool UseRevive(){if(!EconomyRules.ConsumeRevive(Data))return false;Notify();return true;}
        public static void AddRecord(int score,int coins,int metres){
            EconomyRules.Record(Data,score,coins,metres);Notify();
        }
        public static int Best=>Data.Records.Count==0?0:Data.Records[0].Score;
        public static void SetSound(bool value){Data.Sound=value;Notify();}
        public static void SetVibration(bool value){Data.Vibration=value;Notify();}
    }
}
