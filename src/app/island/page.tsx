import { createClient } from "@/lib/supabase/server";
import { redirect } from "next/navigation";
import { BUILDINGS } from "@/lib/game/buildings";
import { getBuildingStat, getUpgradeCost } from "@/lib/game/formulas";
import type { Rarity } from "@/lib/game/rarity";
import { UpgradeButton } from "./UpgradeButton";
import { BootstrapForm } from "./BootstrapForm";

export default async function IslandPage() {
  const supabase = await createClient();
  const { data: userData } = await supabase.auth.getUser();
  if (!userData.user) redirect("/login");

  const { data: player } = await supabase
    .from("players")
    .select("id, username, profile_level, exp, grain, ore, gem")
    .eq("id", userData.user.id)
    .maybeSingle();

  if (!player) {
    // First sign-in: no player/island row yet.
    return (
      <main className="min-h-screen bg-slate-950 text-slate-100 flex items-center justify-center">
        <BootstrapForm />
      </main>
    );
  }

  const { data: island } = await supabase
    .from("islands")
    .select("id, name")
    .eq("player_id", player.id)
    .single();

  const { data: landplots } = await supabase
    .from("landplots")
    .select("id, building_type, rarity, level")
    .eq("island_id", island!.id)
    .order("building_type");

  return (
    <main className="min-h-screen bg-slate-950 text-slate-100 p-6">
      <div className="max-w-3xl mx-auto">
        <header className="mb-6 flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold">{island?.name}</h1>
            <p className="text-slate-400 text-sm">
              Lv.{player.profile_level} {player.username}
            </p>
          </div>
          <div className="flex gap-4 text-sm">
            <Currency label="Grain" value={player.grain} />
            <Currency label="Ore" value={player.ore} />
            <Currency label="Gem" value={player.gem} />
          </div>
        </header>

        <div className="grid gap-3">
          {landplots?.map((plot) => {
            const def = BUILDINGS[plot.building_type];
            if (!def) return null;
            const rarity = plot.rarity as Rarity;
            const stat = getBuildingStat(plot.building_type, rarity, plot.level);
            const cost = getUpgradeCost(plot.building_type, plot.level);

            return (
              <div
                key={plot.id}
                className="flex items-center justify-between rounded-lg bg-slate-900 border border-slate-800 p-4"
              >
                <div>
                  <p className="font-medium">
                    {def.name}{" "}
                    <span className="text-xs text-slate-500 capitalize">({rarity})</span>
                  </p>
                  <p className="text-sm text-slate-400">
                    Lv.{plot.level}/{def.maxLevel} · {def.primaryStatName}: {stat}
                  </p>
                  {cost && (
                    <p className="text-xs text-slate-600 mt-1">
                      Next: {cost.grain} Grain{cost.ore > 0 ? ` + ${cost.ore} Ore` : ""}
                    </p>
                  )}
                </div>
                {cost ? (
                  <UpgradeButton landplotId={plot.id} />
                ) : (
                  <span className="text-xs text-slate-600">MAX</span>
                )}
              </div>
            );
          })}
        </div>
      </div>
    </main>
  );
}

function Currency({ label, value }: { label: string; value: number }) {
  return (
    <div className="text-right">
      <p className="text-slate-500 text-xs">{label}</p>
      <p className="font-semibold">{value.toLocaleString()}</p>
    </div>
  );
}
