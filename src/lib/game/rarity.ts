// DrolGandor — shared rarity ladder used by every landplot, Drakin, and rune.
// Source: 02-land-and-base-building.md §2.3 ("rarity is worth much more than levels")

export const RARITIES = ["common", "uncommon", "rare", "epic", "legendary"] as const;
export type Rarity = (typeof RARITIES)[number];

// Multiplier applied to a building's BASE stat at level 1 for each rarity tier.
// Roughly doubles per tier, matching the Food Storage reference table in file 2.
export const RARITY_BASE_MULTIPLIER: Record<Rarity, number> = {
  common: 1,
  uncommon: 2,
  rare: 3.9,
  epic: 6,
  legendary: 8.25,
};

// Rarity index, used for comparisons (e.g. "does Landcore rarity meet building rarity").
export function rarityIndex(r: Rarity): number {
  return RARITIES.indexOf(r);
}
