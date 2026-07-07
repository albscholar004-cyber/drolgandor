"use client";

import { useState, useTransition } from "react";
import { upgradeBuilding } from "./actions";

export function UpgradeButton({ landplotId }: { landplotId: string }) {
  const [isPending, startTransition] = useTransition();
  const [error, setError] = useState<string | null>(null);

  return (
    <div>
      <button
        disabled={isPending}
        onClick={() =>
          startTransition(async () => {
            setError(null);
            try {
              await upgradeBuilding(landplotId);
            } catch (e) {
              setError(e instanceof Error ? e.message : "Upgrade failed");
            }
          })
        }
        className="text-xs px-3 py-1.5 rounded-md bg-emerald-600 hover:bg-emerald-500 disabled:opacity-50 transition"
      >
        {isPending ? "Upgrading…" : "Upgrade"}
      </button>
      {error && <p className="text-red-400 text-xs mt-1 max-w-[180px]">{error}</p>}
    </div>
  );
}
