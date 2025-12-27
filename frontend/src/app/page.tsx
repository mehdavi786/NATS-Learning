'use client';

import { useState } from 'react';
import OrderForm from './components/OrderForm';
import EventsList from './components/EventsList';
import { useNatsEvents } from '@/hooks/useNatsEvents';

export default function Home() {
  const { events, isConnected } = useNatsEvents();
  const [stats, setStats] = useState({
    totalOrders: 0,
    successful: 0,
    failed: 0,
  });

  // Update stats based on events
  const updateStats = (eventType: string) => {
    if (eventType === 'orders.created') {
      setStats(prev => ({ ...prev, totalOrders: prev.totalOrders + 1 }));
    } else if (eventType === 'orders.paid') {
      setStats(prev => ({ ...prev, successful: prev.successful + 1 }));
    } else if (eventType === 'orders.failed') {
      setStats(prev => ({ ...prev, failed: prev.failed + 1 }));
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900">
      {/* Header */}
      <header className="bg-slate-900/50 backdrop-blur-sm border-b border-slate-700 sticky top-0 z-10">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4">
          <div className="flex items-center justify-between">
            <div>
              <h1 className="text-3xl font-bold text-white">Order Processing System</h1>
              <p className="text-slate-400 mt-1">Real-time NATS Event Visualization</p>
            </div>
            <div className="flex items-center gap-2">
              <div
                className={`h-3 w-3 rounded-full ${
                  isConnected ? 'bg-green-500 animate-pulse' : 'bg-red-500'
                }`}
              />
              <span className="text-sm text-slate-300">
                {isConnected ? 'Connected' : 'Disconnected'}
              </span>
            </div>
          </div>
        </div>
      </header>

      {/* Stats Bar */}
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div className="bg-slate-800/50 backdrop-blur-sm rounded-lg p-6 border border-slate-700">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-slate-400 text-sm">Total Orders</p>
                <p className="text-3xl font-bold text-white mt-1">{stats.totalOrders}</p>
              </div>
              <div className="h-12 w-12 bg-blue-500/20 rounded-lg flex items-center justify-center">
                <span className="text-2xl">📦</span>
              </div>
            </div>
          </div>

          <div className="bg-slate-800/50 backdrop-blur-sm rounded-lg p-6 border border-slate-700">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-slate-400 text-sm">Successful</p>
                <p className="text-3xl font-bold text-green-400 mt-1">{stats.successful}</p>
              </div>
              <div className="h-12 w-12 bg-green-500/20 rounded-lg flex items-center justify-center">
                <span className="text-2xl">✅</span>
              </div>
            </div>
          </div>

          <div className="bg-slate-800/50 backdrop-blur-sm rounded-lg p-6 border border-slate-700">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-slate-400 text-sm">Failed</p>
                <p className="text-3xl font-bold text-red-400 mt-1">{stats.failed}</p>
              </div>
              <div className="h-12 w-12 bg-red-500/20 rounded-lg flex items-center justify-center">
                <span className="text-2xl">❌</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Main Content */}
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Order Form */}
          <div className="lg:col-span-1">
            <OrderForm />
          </div>

          {/* Events List */}
          <div className="lg:col-span-2">
            <EventsList events={events} onEventReceived={updateStats} />
          </div>
        </div>
      </div>
    </div>
  );
}