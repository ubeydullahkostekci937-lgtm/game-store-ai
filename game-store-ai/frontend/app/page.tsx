'use client';

import React, { useEffect, useState } from 'react';
import SnakeGame from '../components/SnakeGame';
import Game2048 from '../components/Game2048';

interface Campaign {
  id: string;
  gameId: string;
  title: string;
  discountPercent: number;
}

const API_BASE = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5000';

export default function StoreAndLibraryPage() {
  const [activeGame, setActiveGame] = useState<'snake' | '2048'>('snake');
  const [bestSnake, setBestSnake] = useState(180);
  const [best2048, setBest2048] = useState(2048);
  const [campaigns, setCampaigns] = useState<Campaign[]>([]);
  const [aiTip, setAiTip] = useState<string | null>(null);
  const [loadingAi, setLoadingAi] = useState(false);

  useEffect(() => {
    fetch(`${API_BASE}/api/campaigns`)
      .then((r) => (r.ok ? r.json() : []))
      .then((data) => Array.isArray(data) && setCampaigns(data))
      .catch(() => setCampaigns([]));
  }, []);

  const requestAiRecommendation = async () => {
    setLoadingAi(true);
    try {
      const res = await fetch(`${API_BASE}/api/ai/recommend`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          userId: 'ubeydullah',
          favoriteGenres: ['Arcade', 'Bulmaca'],
          recentSnakeScore: bestSnake,
          recent2048Score: best2048,
        }),
      });
      if (res.ok) {
        const data = await res.json();
        setAiTip(data.recommendation);
      }
    } finally {
      setLoadingAi(false);
    }
  };

  return (
    <main className="min-h-screen bg-slate-950 p-8 text-slate-100">
      <div className="mx-auto max-w-5xl space-y-8">
        <header className="flex flex-wrap items-center justify-between gap-4 border-b border-slate-800 pb-6">
          <div>
            <h1 className="text-3xl font-bold tracking-tight">GameStore AI &amp; Arcade Kütüphanesi</h1>
            <p className="text-slate-400">
              P0006 Oyun Mağazası + P0014 Gömülü HTML5 Canvas Oyunları (Clean Architecture + LM Studio)
            </p>
          </div>
          <div className="flex items-center gap-4">
            <a
              href="/arcade.html"
              className="rounded-lg border border-indigo-500/40 bg-indigo-600/20 px-4 py-2 text-sm font-medium text-indigo-300 hover:bg-indigo-600/30"
            >
              Tam 28 Oyunlu 2D/3D Arcade Salonu →
            </a>
            <div className="text-right text-sm text-slate-300">
              <div>Yılan Rekoru: <span className="font-bold text-emerald-400">{bestSnake}</span></div>
              <div>2048 Rekoru: <span className="font-bold text-blue-400">{best2048}</span></div>
            </div>
          </div>
        </header>

        {campaigns.length > 0 && (
          <section className="rounded-xl border border-amber-500/30 bg-amber-950/20 p-4">
            <h2 className="text-sm font-semibold uppercase tracking-wider text-amber-300">Aktif Mağaza Kampanyaları</h2>
            <div className="mt-2 flex flex-wrap gap-3">
              {campaigns.map((c) => (
                <span key={c.id} className="rounded-full bg-amber-500/20 px-3 py-1 text-xs font-medium text-amber-200">
                  {c.title} ({c.gameId}) — %{c.discountPercent} İndirim
                </span>
              ))}
            </div>
          </section>
        )}

        <section className="grid grid-cols-1 gap-6 md:grid-cols-2">
          <div className="rounded-xl border border-slate-800 bg-slate-900 p-6">
            <h2 className="text-xl font-semibold text-emerald-400">Neon Yılan (Snake Arcade)</h2>
            <p className="mt-2 text-sm text-slate-300">
              Oyun bittiğinde skorunuz otomatik olarak <code>POST /api/scores</code> ucuna iletilir.
            </p>
            <button
              onClick={() => setActiveGame('snake')}
              className="mt-4 rounded-lg bg-emerald-600 px-4 py-2 text-sm font-medium text-white hover:bg-emerald-500"
            >
              Kütüphaneden Oyna
            </button>
          </div>

          <div className="rounded-xl border border-slate-800 bg-slate-900 p-6">
            <h2 className="text-xl font-semibold text-blue-400">2048 Strateji Küpleri</h2>
            <p className="mt-2 text-sm text-slate-300">
              2&apos;nin kuvvetlerini birleştirerek en yüksek skoru liderlik tablosuna kaydedin.
            </p>
            <button
              onClick={() => setActiveGame('2048')}
              className="mt-4 rounded-lg bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-500"
            >
              Kütüphaneden Oyna
            </button>
          </div>
        </section>

        <section className="rounded-xl border border-slate-800 bg-slate-900/70 p-5">
          <div className="flex items-center justify-between gap-4">
            <div>
              <h2 className="text-lg font-semibold text-purple-300">Yerel AI Strateji &amp; Oyun Asistanı (LM Studio)</h2>
              <p className="text-xs text-slate-400">Prompt Injection korumalı ve güvenli fallback destekli öneri motoru</p>
            </div>
            <button
              onClick={requestAiRecommendation}
              disabled={loadingAi}
              className="rounded-lg bg-purple-600 px-4 py-2 text-sm font-medium text-white hover:bg-purple-500 disabled:opacity-50"
            >
              {loadingAi ? 'Analiz ediliyor...' : 'AI Önerisi Al'}
            </button>
          </div>
          {aiTip && <p className="mt-3 rounded-lg bg-slate-950 p-3 text-sm text-slate-200">{aiTip}</p>}
        </section>

        <section className="flex justify-center pt-2">
          {activeGame === 'snake' ? (
            <SnakeGame
              apiEndpoint={`${API_BASE}/api/scores`}
              onScoreSubmitted={(s) => setBestSnake((prev) => Math.max(prev, s))}
            />
          ) : (
            <Game2048
              apiEndpoint={`${API_BASE}/api/scores`}
              onScoreSubmitted={(s) => setBest2048((prev) => Math.max(prev, s))}
            />
          )}
        </section>
      </div>
    </main>
  );
}
