// Isolated SPT integration probe. Never compiled by a normal release build.
using System.Reflection;
using System.Text.Json;
using DaCard.Server;
using DaCard.Server.Storage;
using Microsoft.Extensions.DependencyInjection;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace Tushonka;

[Injectable(TypePriority = OnLoadOrder.PostLoad+100)]
public class Probe(CardIndex index, CardCopies copies, CardLoot native, BoosterPacks boosters, TradersTable traders, IServiceProvider services) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        static void Assert(bool condition,string message)
        {
            if(!condition) throw new InvalidDataException(message);
        }
        var report=new List<string>();
        var cfg=MountCollection.Config.Active;
        var flags=BindingFlags.NonPublic|BindingFlags.Instance;
        var place=(Delegate)typeof(TtcLoot).GetField("_place",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
        var ttc=(CardLoot)place.Target!;
        T Get<T>(CardLoot obj,string name)=>(T)typeof(CardLoot).GetField(name,flags)!.GetValue(obj)!;
        var pool=Get<RarityRoller>(ttc,"_cards");
        Assert(Get<RarityRoller>(native,"_cards").Pools.SelectMany(c=>c).All(id=>index.Cards[id].CollectionId!=Catalog.Id),"Double roll");
        Assert(Get<List<(string,double)>>(native,"_packs").All(p=>!Settings.PackIds.Contains(p.Item1)),"Duplicate pack");
        Assert(Get<double>(ttc,"_cardPercent")==cfg.Loose,"Loose rate");
        var packRates=Get<List<(string Tpl,double Percent)>>(ttc,"_packs").ToDictionary(p=>p.Tpl,p=>p.Percent);
        for(int i=0;i<Settings.PackIds.Length;i++)
            Assert(Math.Abs(packRates.GetValueOrDefault(Settings.PackIds[i])-cfg.Packs[i].Chance)<1e-8,"Pack rate "+i);
        report.Add(JsonSerializer.Serialize(new { cfg.Loose, packRates }));
        Assert(pool.Pools.SelectMany(c=>c).All(id=>index.Cards[id].CollectionId==Catalog.Id),"Mixed pool");
        ActivatorUtilities.CreateInstance<ScavProbe>(services).Run(pool,report);
        var rng=new Random(2612);
        var draws=Enumerable.Range(0,100000).Select(_=>index.Cards[pool.Pick(rng)!].Rarity).GroupBy(x=>x).ToDictionary(g=>g.Key,g=>g.Count());
        for(int i=0;i<7;i++)Assert(Math.Abs(draws.GetValueOrDefault(Settings.Tiers[i])/1000d-cfg.Rarities[i])<0.7,"Incorrect rarity weight");
        report.Add(JsonSerializer.Serialize(draws));
        const string akId="e0c868ea8de03720cdf3e4d2";
        var ak=index.Layers[akId];
        var slots=services.GetRequiredService<CardStore>().LayersOf(akId,Catalog.Id)
            .Where(l=>l.OwnerId==akId).ToDictionary(l=>l.Key,l=>l.Id);
        var picture=ak.Single(l=>l.Id==slots["card:front_23"]);
        Assert(picture.IsGroup && Math.Abs(picture.Chance-cfg.Picture.Sum())<1e-8,"Artwork foil group chance");
        var effects=new[] {"28","24","25"}.Select(slot=>slots["card:front_"+slot]).ToArray();
        var count=new Dictionary<string,int>();
        for(int i=0;i<20000;i++)
        {
            var stamp=copies.Roll(akId);
            Assert(effects.Count(stamp.Layers.Contains)<=1,"Stacked artwork foils");
            foreach(var key in stamp.Layers) count[key]=count.GetValueOrDefault(key)+1;
            foreach(var key in stamp.Foils.Keys) count["foil"+key]=count.GetValueOrDefault("foil"+key)+1;
        }
        foreach(var layer in ak)
        {
            if(layer.Group!=null)
            {
                var parent=ak.Single(p=>p.Id==layer.Group);
                var rate=parent.Chance*layer.Chance/Math.Max(.000001,ak.Where(l=>l.Group==layer.Group).Sum(l=>l.Chance));
                Assert(Math.Abs(count.GetValueOrDefault(layer.Id)/200d-rate)<2.5,"Incorrect variant rate");
            }
        }
        var hitsByEffect=effects.Select(id=>count.GetValueOrDefault("foil"+id)).ToArray();
        for(int i=0;i<effects.Length;i++)
            Assert(Math.Abs(hitsByEffect[i]/200d-cfg.Picture[i])<2.5,"Artwork foil did not match configured chance");
        report.Add($"20000 AK rolls (Detail, Outline, Full subject, plain): {string.Join(", ",hitsByEffect)}, {20000-hitsByEffect.Sum()}");
        var packs=(Dictionary<MongoId,(PackRow Pack,RarityRoller Pool)>)typeof(BoosterPacks).GetField("_packs",flags)!.GetValue(boosters)!;
        var roll=typeof(BoosterPacks).GetMethod("Roll",flags)!;
        var odds=cfg.Rarities[6]/cfg.Rarities.Skip(4).Sum();
        int hits=0;
        var top=packs[new MongoId(Settings.PackIds[4])];
        for(int i=0;i<10000;i++)
        {
            var cards=(List<string>)roll.Invoke(boosters,[top.Pack,top.Pool])!;
            Assert(cards.Count==3&&cards.All(id=>index.Cards[id].RarityRank>=4),"Classified guarantee");
            if(cards.Any(id=>index.Cards[id].RarityRank==6))hits++;
        }
        report.Add($"Classified {hits}/10000 packs include 3D");
        Assert(Math.Abs(hits/10000d-(1-Math.Pow(1-odds,3)))<.03,"Classified odds");
        for(int i=0;i<Settings.Bins.Length;i++)
        {
            var test=Enumerable.Range(0,2000).Select(_=>{
                var root=new MongoId();
                return new SpawnpointTemplate
                {
#if SPT5
                    Id = root.ToString(), IsContainer = true, UseGravity = false, RandomRotation = false,
                    Position = new() { X = 0, Y = 0, Z = 0 }, Rotation = new() { X = 0, Y = 0, Z = 0 },
                    IsAlwaysSpawn = true, IsGroupPosition = false, GroupPositions = [],
#endif
                    Root=root.ToString(),Items=[new SptLootItem{Id=root,Template=new MongoId(Settings.Bins[i])}]
                };
            }).ToList();
            TtcLoot.Postfix("TTC-check",test);
            var results=test.SelectMany(o=>o.Items!.Skip(1)).ToList();
            int loose=results.Count(i=>index.CardsOfTemplate.ContainsKey(i.Template.ToString()));
            report.Add($"{Settings.Bins[i]} {loose} cards / {results.Count-loose} packs in 2000");
            Assert(cfg.Containers[i]?Math.Abs(loose/20d-cfg.Loose)<3:results.Count==0,"Container filtering or placement");
        }
        report.Add($"Geek coefficient {traders[GeekTrader.Id].Base.LoyaltyLevels!.First().BuyPriceCoefficient}");
        File.WriteAllLines("ttc-probe.txt",report);
        return Task.CompletedTask;
    }
}
