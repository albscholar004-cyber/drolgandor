import { BUILDINGS } from "./buildings";
import { RARITY_BASE_MULTIPLIER, type Rarity } from "./rarity";

/** Current value of a building's primary stat at a given rarity + level. */
export function getBuildingStat(buildingId: string, rarity: Rarity, level: number): number {
  const def = BUILDINGS[buildingId];
  if (!def) throw new Error(`Unknown building: ${buildingId}`);
  const base = def.baseStatAtLevel1 * RARITY_BASE_MULTIPLIER[rarity];
  return Math.round(base * Math.pow(def.growthRatePerLevel, level - 1));
}

export interface UpgradeCost {
  grain: number;
  ore: number;
  toLevel: number;
}

/** Cost to go from `currentLevel` to `currentLevel + 1`. Returns null if already at max level. */
export function getUpgradeCost(buildingId: string, currentLevel: number): UpgradeCost | null {
  const def = BUILDINGS[buildingId];
  if (!def) throw new Error(`Unknown building: ${buildingId}`);
  if (currentLevel >= def.maxLevel) return null;

  const nextLevel = currentLevel + 1;
  const rawCost = Math.round(def.baseCost * Math.pow(def.costGrowthRatePerLevel, currentLevel));

  if (nextLevel >= def.secondResourceFromLevel) {
    // Past the gate: split the cost between grain and the scarcer "ore" resource.
    return {
      grain: Math.round(rawCost * 0.6),
      ore: Math.round(rawCost * 0.15) + 1,
      toLevel: nextLevel,
    };
  }
  return { grain: rawCost, ore: 0, toLevel: nextLevel };
}
