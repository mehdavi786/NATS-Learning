'use client';

import { useEffect, useRef } from 'react';
import { Activity, CheckCircle, XCircle, Package, CreditCard } from 'lucide-react';

interface NatsEvent {
  id: string;
  type: string;
  data: any;
  timestamp: Date;
}

interface EventsListProps {
  events: NatsEvent[];
  onEventReceived: (eventType: string) => void;
}

export default function EventsList({ events, onEventReceived }: EventsListProps) {
  const processedEventIds = useRef(new Set<string>());

  useEffect(() => {
    if (events.length > 0) {
      const latestEvent = events[0];
      
      // Only process if we haven't seen this event ID before
      if (!processedEventIds.current.has(latestEvent.id)) {
        processedEventIds.current.add(latestEvent.id);
        onEventReceived(latestEvent.type);
        
        // Keep set size manageable (last 100 event IDs)
        if (processedEventIds.current.size > 100) {
          const firstId = Array.from(processedEventIds.current)[0];
          processedEventIds.current.delete(firstId);
        }
      }
    }
  }, [events, onEventReceived]);

  const getEventIcon = (eventType: string) => {
    switch (eventType) {
      case 'orders.created':
        return <Package className="h-5 w-5 text-blue-400" />;
      case 'orders.validated':
        return <CheckCircle className="h-5 w-5 text-green-400" />;
      case 'orders.paid':
        return <CreditCard className="h-5 w-5 text-emerald-400" />;
      case 'orders.failed':
        return <XCircle className="h-5 w-5 text-red-400" />;
      default:
        return <Activity className="h-5 w-5 text-slate-400" />;
    }
  };

  const getEventColor = (eventType: string) => {
    switch (eventType) {
      case 'orders.created':
        return 'border-blue-500/50 bg-blue-500/10';
      case 'orders.validated':
        return 'border-green-500/50 bg-green-500/10';
      case 'orders.paid':
        return 'border-emerald-500/50 bg-emerald-500/10';
      case 'orders.failed':
        return 'border-red-500/50 bg-red-500/10';
      default:
        return 'border-slate-500/50 bg-slate-500/10';
    }
  };

  const getEventTitle = (eventType: string) => {
    switch (eventType) {
      case 'orders.created':
        return 'Order Created';
      case 'orders.validated':
        return 'Inventory Validated';
      case 'orders.paid':
        return 'Payment Successful';
      case 'orders.failed':
        return 'Order Failed';
      default:
        return eventType;
    }
  };

  return (
    <div className="bg-slate-800/50 backdrop-blur-sm rounded-lg p-6 border border-slate-700">
      <div className="flex items-center gap-3 mb-6">
        <div className="h-10 w-10 bg-purple-500/20 rounded-lg flex items-center justify-center">
          <Activity className="h-5 w-5 text-purple-400" />
        </div>
        <div>
          <h2 className="text-xl font-semibold text-white">Live Events</h2>
          <p className="text-sm text-slate-400">{events.length} events received</p>
        </div>
      </div>

      <div className="space-y-3 max-h-[600px] overflow-y-auto pr-2 custom-scrollbar">
        {events.length === 0 ? (
          <div className="text-center py-12">
            <Activity className="h-12 w-12 text-slate-600 mx-auto mb-3" />
            <p className="text-slate-400">No events yet</p>
            <p className="text-sm text-slate-500 mt-1">
              Create an order to see events flow through NATS
            </p>
          </div>
        ) : (
          events.map((event) => (
            <div
              key={event.id}
              className={`border rounded-lg p-4 ${getEventColor(event.type)} transition-all hover:scale-[1.02]`}
            >
              <div className="flex items-start gap-3">
                <div className="mt-1">{getEventIcon(event.type)}</div>
                <div className="flex-1 min-w-0">
                  <div className="flex items-center justify-between mb-2">
                    <h3 className="text-sm font-semibold text-white">
                      {getEventTitle(event.type)}
                    </h3>
                    <span className="text-xs text-slate-400">
                      {event.timestamp.toLocaleTimeString()}
                    </span>
                  </div>
                  <div className="space-y-1">
                    {event.data.orderId && (
                      <p className="text-xs text-slate-300">
                        <span className="text-slate-500">Order ID:</span> {event.data.orderId}
                      </p>
                    )}
                    {event.data.customerName && (
                      <p className="text-xs text-slate-300">
                        <span className="text-slate-500">Customer:</span> {event.data.customerName}
                      </p>
                    )}
                    {event.data.totalAmount && (
                      <p className="text-xs text-slate-300">
                        <span className="text-slate-500">Amount:</span> ${event.data.totalAmount.toFixed(2)}
                      </p>
                    )}
                    {event.data.amountPaid && (
                      <p className="text-xs text-slate-300">
                        <span className="text-slate-500">Paid:</span> ${event.data.amountPaid.toFixed(2)}
                      </p>
                    )}
                    {event.data.paymentMethod && (
                      <p className="text-xs text-slate-300">
                        <span className="text-slate-500">Method:</span> {event.data.paymentMethod}
                      </p>
                    )}
                    {event.data.transactionId && (
                      <p className="text-xs text-slate-300">
                        <span className="text-slate-500">Transaction:</span> {event.data.transactionId}
                      </p>
                    )}
                    {event.data.reason && (
                      <p className="text-xs text-red-300">
                        <span className="text-slate-500">Reason:</span> {event.data.reason}
                      </p>
                    )}
                    {event.data.failedAt && (
                      <p className="text-xs text-red-300">
                        <span className="text-slate-500">Failed At:</span> {event.data.failedAt}
                      </p>
                    )}
                  </div>
                </div>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
}