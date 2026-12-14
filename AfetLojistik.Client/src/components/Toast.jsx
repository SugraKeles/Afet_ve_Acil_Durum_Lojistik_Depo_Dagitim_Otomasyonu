import React from 'react';
import { Info, X } from 'lucide-react';

export default function Toast({ toast, onClose }) {
  if (!toast) return null;

  return (
    <div className="fixed bottom-6 right-6 z-50 max-w-md animate-fade-in">
      <div className="flex items-start gap-3 bg-[#1E293B] border border-blue-500/40 shadow-2xl shadow-black/60 rounded-xl px-4 py-3.5 text-slate-100">
        <div className="mt-0.5 p-1.5 rounded-lg bg-blue-500/15 text-blue-400">
          <Info className="w-4 h-4" />
        </div>
        <div className="flex-1 text-sm">
          <p className="font-semibold text-slate-100">{toast.baslik}</p>
          <p className="text-slate-300 text-xs mt-0.5 leading-relaxed">{toast.mesaj}</p>
        </div>
        <button
          type="button"
          onClick={onClose}
          className="text-slate-400 hover:text-slate-200 transition-colors p-0.5"
          aria-label="Bildirimi kapat"
        >
          <X className="w-4 h-4" />
        </button>
      </div>
    </div>
  );
}
