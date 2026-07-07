"use client";

import { useState, useTransition } from "react";
import { bootstrapPlayer } from "./actions";
import { useRouter } from "next/navigation";

export function BootstrapForm() {
  const [username, setUsername] = useState("");
  const [isPending, startTransition] = useTransition();
  const [error, setError] = useState<string | null>(null);
  const router = useRouter();

  return (
    <div className="w-full max-w-sm p-8 rounded-xl bg-slate-900 border border-slate-800">
      <h1 className="text-xl font-bold mb-1">Welcome to DrolGandor</h1>
      <p className="text-slate-400 text-sm mb-6">Pick a name for your first island.</p>
      <form
        onSubmit={(e) => {
          e.preventDefault();
          setError(null);
          startTransition(async () => {
            try {
              await bootstrapPlayer(username);
              router.refresh();
            } catch (e) {
              setError(e instanceof Error ? e.message : "Something went wrong");
            }
          });
        }}
        className="space-y-3"
      >
        <input
          required
          minLength={3}
          placeholder="Username"
          value={username}
          onChange={(e) => setUsername(e.target.value)}
          className="w-full rounded-md bg-slate-800 border border-slate-700 px-3 py-2 text-sm"
        />
        <button
          disabled={isPending}
          className="w-full rounded-md bg-emerald-600 hover:bg-emerald-500 disabled:opacity-50 transition py-2 text-sm font-medium"
        >
          {isPending ? "Creating…" : "Start Playing"}
        </button>
        {error && <p className="text-red-400 text-xs">{error}</p>}
      </form>
    </div>
  );
}
