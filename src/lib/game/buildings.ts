// DrolGandor — building definitions.
// Source: 02-land-and-base-building.md
//
// Every building follows: stat(rarity, level) = base(rarity) * growthRate ^ (level - 1)
// and cost(level) = baseCost * costGrowthRate ^ (level - 1), with a second
// resource ("ore") kicking in once `secondResourceFromLevel` is reached.

export type BuildingCategory = "economy" | "military" | "reproduction" | "core" | "cosmetic";

export interface BuildingDef {
  id: string;
  name: string;
  category: BuildingCategory;
  maxLevel: number; // §2.3: 15 for storage/production, 5 for reproduction, 10 for military
  primaryStatName: string; // what the "stat" column means for this building
  baseStatAtLevel1: number; // Common-rarity, level-1 value
  growthRatePerLevel: number; // tuned to ~1.35–1.55 per §2.3
  baseCost: number;
  costGrowthRatePerLevel: number;
  secondResourceFromLevel: number; // level at which "ore" is required alongside "grain"
}

export const BUILDINGS: Record<string, BuildingDef> = {
  landcore: {
    id: "landcore",
    name: "Landcore",
    category: "core",
    maxLevel: 15,
    primaryStatName: "Plot Capacity",
    baseStatAtLevel1: 6,
    growthRatePerLevel: 1.12,
    baseCost: 0, // Landcore upgrades are milestone-gated, not plain-currency, in the full design
    costGrowthRatePerLevel: 1,
    secondResourceFromLevel: 6,
  },
  food_storage: {
    id: "food_storage",
    name: "Food Storage",
    category: "economy",
    maxLevel: 15,
    primaryStatName: "Capacity",
    baseStatAtLevel1: 880,
    growthRatePerLevel: 1.42,
    baseCost: 5,
    costGrowthRatePerLevel: 1.55,
    secondResourceFromLevel: 11,
  },
  farm: {
    id: "farm",
    name: "Farm",
    category: "economy",
    maxLevel: 15,
    primaryStatName: "Grain / hour",
    baseStatAtLevel1: 120,
    growthRatePerLevel: 1.4,
    baseCost: 5,
    costGrowthRatePerLevel: 1.55,
    secondResourceFromLevel: 11,
  },
  hatchery: {
    id: "hatchery",
    name: "Hatchery",
    category: "reproduction",
    maxLevel: 5,
    primaryStatName: "Hatch Time Reduction %",
    baseStatAtLevel1: 5,
    growthRatePerLevel: 1.4,
    baseCost: 40,
    costGrowthRatePerLevel: 1.8,
    secondResourceFromLevel: 3,
  },
  breeding_den: {
    id: "breeding_den",
    name: "Breeding Den",
    category: "reproduction",
    maxLevel: 5,
    primaryStatName: "Breed Time Reduction %",
    baseStatAtLevel1: 5,
    growthRatePerLevel: 1.4,
    baseCost: 40,
    costGrowthRatePerLevel: 1.8,
    secondResourceFromLevel: 3,
  },
  training_ground: {
    id: "training_ground",
    name: "Training Ground",
    category: "military",
    maxLevel: 10,
    primaryStatName: "Max Trainable Rarity",
    baseStatAtLevel1: 1,
    growthRatePerLevel: 1.25,
    baseCost: 25,
    costGrowthRatePerLevel: 1.7,
    secondResourceFromLevel: 5,
  },
  watchtower: {
    id: "watchtower",
    name: "Watchtower",
    category: "military",
    maxLevel: 10,
    primaryStatName: "Bonus DMG %",
    baseStatAtLevel1: 1,
    growthRatePerLevel: 1.3,
    baseCost: 25,
    costGrowthRatePerLevel: 1.7,
    secondResourceFromLevel: 5,
  },
  turret: {
    id: "turret",
    name: "Turret",
    category: "military",
    maxLevel: 10,
    primaryStatName: "Bonus DMG %",
    baseStatAtLevel1: 1,
    growthRatePerLevel: 1.3,
    baseCost: 25,
    costGrowthRatePerLevel: 1.7,
    secondResourceFromLevel: 5,
  },
  military_camp: {
    id: "military_camp",
    name: "Military Camp",
    category: "military",
    maxLevel: 10,
    primaryStatName: "Heal % of missing HP/sec",
    baseStatAtLevel1: 1,
    growthRatePerLevel: 1.2,
    baseCost: 25,
    costGrowthRatePerLevel: 1.7,
    secondResourceFromLevel: 5,
  },
  landmine: {
    id: "landmine",
    name: "Landmine",
    category: "military",
    maxLevel: 10,
    primaryStatName: "Trigger DMG",
    baseStatAtLevel1: 50,
    growthRatePerLevel: 1.35,
    baseCost: 20,
    costGrowthRatePerLevel: 1.7,
    secondResourceFromLevel: 5,
  },
};

/** Landcore level required before a building of the given level can be upgraded further.
 *  §2.3 "leash mechanic": roughly 1:1 early, steeper in the back half. */
export function requiredLandcoreLevel(buildingLevel: number): number {
  if (buildingLevel <= 5) return Math.max(1, buildingLevel - 1);
  if (buildingLevel <= 10) return Math.ceil(buildingLevel * 0.6);
  return Math.ceil(buildingLevel * 0.5) + 2;
}
