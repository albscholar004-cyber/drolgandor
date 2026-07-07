"use server";

import { createClient } from "@/lib/supabase/server";
import { getUpgradeCost, getBuildingStat } from "@/lib/game/formulas";
import { requiredLandcoreLevel } from "@/lib/game/buildings";
import { revalidatePath } from "next/cache";

/** Called once, right after a new user's first sign-in, to create their starter island. */
export async function bootstrapPlayer(username: string) {
  const supabase = await createClient();
  const { data: userData } = await supabase.auth.getUser();
  if (!userData.user) throw new Error("Not signed in");

  const { data: existing } = await supabase
    .from("players")
    .select("id")
    .eq("id", userData.user.id)
    .maybeSingle();

  if (existing) return; // already bootstrapped

  const { error } = await supabase.rpc("bootstrap_new_player", { p_username: username });
  if (error) throw error;

  revalidatePath("/island");
}

/**
 * Attempts to upgrade a landplot by one level.
 * All validation (currency, Landcore gate, max level) happens here, server-side —
 * never trust a client-submitted "success". See 06-economy-and-monetization.md §6.3.
 */
export async function upgradeBuilding(landplotId: string) {
  const supabase = await createClient();
  const { data: userData } = await supabase.auth.getUser();
  if (!userData.user) throw new Error("Not signed in");

  const { data: plot, error: plotError } = await supabase
    .from("landplots")
    .select("id, island_id, building_type, rarity, level, islands!inner(player_id)")
    .eq("id", landplotId)
    .single();

  if (plotError || !plot) throw new Error("Landplot not found");
  // @ts-expect-error - Supabase typing for joined table
  if (plot.islands.player_id !== userData.user.id) throw new Error("Not your landplot");

  const cost = getUpgradeCost(plot.building_type, plot.level);
  if (!cost) throw new Error("Already at max level");

  // Check Landcore gate (skip the check if this IS the landcore).
  if (plot.building_type !== "landcore") {
    const { data: landcore } = await supabase
      .from("landplots")
      .select("level")
      .eq("island_id", plot.island_id)
      .eq("building_type", "landcore")
      .single();

    const needed = requiredLandcoreLevel(cost.toLevel);
    if (!landcore || landcore.level < needed) {
      throw new Error(`Landcore must be level ${needed} first (currently ${landcore?.level ?? 0})`);
    }
  }

  const { data: player, error: playerError } = await supabase
    .from("players")
    .select("grain, ore")
    .eq("id", userData.user.id)
    .single();

  if (playerError || !player) throw new Error("Player record not found");
  if (player.grain < cost.grain || player.ore < cost.ore) {
    throw new Error("Not enough resources for this upgrade");
  }

  // Deduct currency and bump the level. In production, wrap this in a
  // Postgres function/transaction to avoid a race between the two writes.
  const { error: deductError } = await supabase
    .from("players")
    .update({ grain: player.grain - cost.grain, ore: player.ore - cost.ore })
    .eq("id", userData.user.id);
  if (deductError) throw deductError;

  const { error: upgradeError } = await supabase
    .from("landplots")
    .update({ level: cost.toLevel, updated_at: new Date().toISOString() })
    .eq("id", landplotId);
  if (upgradeError) throw upgradeError;

  revalidatePath("/island");

  return { newLevel: cost.toLevel, newStat: getBuildingStat(plot.building_type, plot.rarity, cost.toLevel) };
}
