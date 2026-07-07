"use client";

import { useState } from "react";
import { createClient } from "@/lib/supabase/client";

export default function LoginPage() {
  const [email, setEmail] = useState("");
  const [sent, setSent] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    const supabase = createClient();
    const { error } = await supabase.auth.signInWithOtp({
      email,
      options: {
        emailRedirectTo: `${window.location.origin}/auth/callback`,
      },
    });
    if (error) setError(error.message);
    else setSent(true);
  }

  return (
    <main className="min-h-screen flex items-center justify-center bg-slate-950 text-slate-100">
      <div className="w-full max-w-sm p-8 rounded-xl bg-slate-900 border border-slate-800">
        <h1 className="text-2xl font-bold mb-1">DrolGandor</h1>
        <p className="text-slate-400 mb-6 text-sm">Sign in with a magic link — no password needed.</p>

        {sent ? (
          <p className="text-emerald-400 text-sm">
            Check your email for a sign-in link.
          </p>
        ) : (
          <form onSubmit={handleSubmit} className="space-y-3">
            <input
              type="email"
              required
              placeholder="you@example.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              className="w-full rounded-md bg-slate-800 border border-slate-700 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-emerald-500"
            />
            <button
              type="submit"
              className="w-full rounded-md bg-emerald-600 hover:bg-emerald-500 transition py-2 text-sm font-medium"
            >
              Send magic link
            </button>
            {error && <p className="text-red-400 text-xs">{error}</p>}
          </form>
        )}
      </div>
    </main>
  );
}
