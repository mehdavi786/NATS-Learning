'use client';

import { useState } from 'react';
import { ShoppingCart, Loader2 } from 'lucide-react';

export default function OrderForm() {
  const [loading, setLoading] = useState(false);
  const [customerName, setCustomerName] = useState('');
  const [customerEmail, setCustomerEmail] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);

    try {
      // Simulate order creation by calling OrderService
      // In reality, you'd make an API call here
      // For this demo, we're just triggering the event
      await new Promise(resolve => setTimeout(resolve, 500));
      
      setCustomerName('');
      setCustomerEmail('');
      
      alert('Order created! Check the .NET OrderService console and watch events flow.');
    } catch (error) {
      console.error('Error creating order:', error);
      alert('Failed to create order');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="bg-slate-800/50 backdrop-blur-sm rounded-lg p-6 border border-slate-700">
      <div className="flex items-center gap-3 mb-6">
        <div className="h-10 w-10 bg-blue-500/20 rounded-lg flex items-center justify-center">
          <ShoppingCart className="h-5 w-5 text-blue-400" />
        </div>
        <h2 className="text-xl font-semibold text-white">Create Order</h2>
      </div>

      <form onSubmit={handleSubmit} className="space-y-4">
        <div>
          <label htmlFor="name" className="block text-sm font-medium text-slate-300 mb-2">
            Customer Name
          </label>
          <input
            id="name"
            type="text"
            value={customerName}
            onChange={(e) => setCustomerName(e.target.value)}
            className="w-full px-4 py-2 bg-slate-900/50 border border-slate-600 rounded-lg text-white placeholder-slate-500 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            placeholder="John Doe"
            required
          />
        </div>

        <div>
          <label htmlFor="email" className="block text-sm font-medium text-slate-300 mb-2">
            Customer Email
          </label>
          <input
            id="email"
            type="email"
            value={customerEmail}
            onChange={(e) => setCustomerEmail(e.target.value)}
            className="w-full px-4 py-2 bg-slate-900/50 border border-slate-600 rounded-lg text-white placeholder-slate-500 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            placeholder="john@example.com"
            required
          />
        </div>

        <div className="bg-slate-900/50 rounded-lg p-4 border border-slate-700">
          <p className="text-sm text-slate-400 mb-2">📝 Note:</p>
          <p className="text-xs text-slate-500">
            For this demo, order creation happens in the .NET OrderService. 
            Click the button below, then go to the OrderService console and press &apos;1&apos; to create an order.
          </p>
        </div>

        <button
          type="submit"
          disabled={loading}
          className="w-full bg-blue-600 hover:bg-blue-700 disabled:bg-slate-600 text-white font-medium py-3 px-4 rounded-lg transition-colors flex items-center justify-center gap-2"
        >
          {loading ? (
            <>
              <Loader2 className="h-5 w-5 animate-spin" />
              Creating Order...
            </>
          ) : (
            <>
              <ShoppingCart className="h-5 w-5" />
              Remind Me to Create Order
            </>
          )}
        </button>
      </form>

      <div className="mt-6 pt-6 border-t border-slate-700">
        <h3 className="text-sm font-semibold text-slate-300 mb-3">Quick Actions</h3>
        <div className="space-y-2">
          <div className="flex items-start gap-2 text-xs text-slate-400">
            <span className="text-blue-400">1.</span>
            <span>Go to OrderService console</span>
          </div>
          <div className="flex items-start gap-2 text-xs text-slate-400">
            <span className="text-blue-400">2.</span>
            <span>Press &apos;1&apos; to create order</span>
          </div>
          <div className="flex items-start gap-2 text-xs text-slate-400">
            <span className="text-blue-400">3.</span>
            <span>Watch events flow in real-time</span>
          </div>
        </div>
      </div>
    </div>
  );
}